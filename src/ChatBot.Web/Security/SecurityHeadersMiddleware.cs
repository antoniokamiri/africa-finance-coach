namespace ChatBot.Web.Security;

/// <summary>
/// Adds HTTP security headers to every response.
/// Each header tells the browser to switch on a protection, see the comments below.
/// </summary>
public sealed class SecurityHeadersMiddleware(RequestDelegate next)
{
    // Content Security Policy: which sources the browser may load scripts, styles, images, etc. from.
    // - Only our own site ('self'): blocks injected scripts from other domains.
    // - style-src needs 'unsafe-inline' because MudBlazor sets inline styles; scripts do NOT get it.
    // - connect-src 'self' covers Blazor Server's WebSocket back to our own site.
    // - frame-ancestors 'none': nobody may put our pages inside an <iframe> (clickjacking).
    internal const string ContentSecurityPolicy =
        "default-src 'self'; " +
        "script-src 'self'; " +
        "style-src 'self' 'unsafe-inline'; " +
        "img-src 'self' data:; " +
        "font-src 'self' data:; " +
        "connect-src 'self'; " +
        "object-src 'none'; " +
        "base-uri 'self'; " +
        "form-action 'self'; " +
        "frame-ancestors 'none'";

    public Task InvokeAsync(HttpContext context)
    {
        context.Response.OnStarting(() =>
        {
            var headers = context.Response.Headers;
            headers.ContentSecurityPolicy = ContentSecurityPolicy;
            headers.XContentTypeOptions = "nosniff";            // don't guess file types
            headers.XFrameOptions = "DENY";                     // older browsers' version of frame-ancestors
            headers["Referrer-Policy"] = "strict-origin-when-cross-origin"; // don't leak full URLs to other sites
            headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=(), payment=()";
            headers["Cross-Origin-Opener-Policy"] = "same-origin";
            return Task.CompletedTask;
        });

        return next(context);
    }
}
