using System.Threading.RateLimiting;

using Microsoft.AspNetCore.RateLimiting;

namespace ChatBot.Web.Security;

/// <summary>
/// Rate limiting: caps how many sign-in related form posts one IP address can make per minute.
/// This slows down password guessing and stops scripts from spamming registrations or reset emails.
/// (Chat limits are added in Phase 7.)
/// </summary>
public static class AuthRateLimiting
{
    /// <summary>Default when "RateLimiting:AuthPermitsPerMinute" is not set in configuration.</summary>
    public const int DefaultPermitsPerMinute = 10;

    // POSTs to these pages are limited. Lower-case for comparison.
    private static readonly string[] LimitedPaths =
    [
        "/account/login",
        "/account/loginwith2fa",
        "/account/loginwithrecoverycode",
        "/account/register",
        "/account/forgotpassword",
        "/account/resetpassword",
        "/account/resendemailconfirmation",
        "/account/passkeyrequestoptions",
    ];

    public static IServiceCollection AddAuthRateLimiting(this IServiceCollection services)
    {
        services.AddRateLimiter(_ => { });

        // Configure lazily so the limit can come from configuration (appsettings, tests).
        services.AddOptions<RateLimiterOptions>().Configure<IConfiguration>((options, configuration) =>
        {
            var permitsPerMinute = configuration.GetValue("RateLimiting:AuthPermitsPerMinute", DefaultPermitsPerMinute);
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            // Write our own short message. (An empty 429 would be replaced by the "status code page",
            // which re-runs the request and would hide the real reason.)
            options.OnRejected = async (context, cancellationToken) =>
            {
                context.HttpContext.Response.Headers.RetryAfter = "60";
                context.HttpContext.Response.ContentType = "text/plain; charset=utf-8";
                await context.HttpContext.Response.WriteAsync(
                    "Too many attempts. Please wait a minute and try again.", cancellationToken);
            };
            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
            {
                if (!IsLimited(context.Request))
                {
                    return RateLimitPartition.GetNoLimiter("unlimited");
                }

                // One bucket per client IP address. Behind a proxy this needs forwarded headers (Phase 9).
                var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                return RateLimitPartition.GetFixedWindowLimiter($"auth:{ip}", _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = permitsPerMinute,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0,
                });
            });
        });

        return services;
    }

    private static bool IsLimited(HttpRequest request) =>
        HttpMethods.IsPost(request.Method)
        && LimitedPaths.Contains(request.Path.Value?.TrimEnd('/').ToLowerInvariant());
}
