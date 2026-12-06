using System.Net;
using System.Text.RegularExpressions;

namespace ChatBot.Tests.TestSupport;

/// <summary>
/// Helps tests fill in the static Identity forms the way a browser does:
/// GET the page (to receive the antiforgery cookie + hidden token), then POST the fields.
/// </summary>
internal static partial class IdentityFormClient
{
    public static async Task<HttpResponseMessage> SubmitFormAsync(
        this HttpClient client, string url, string formName, Dictionary<string, string> fields, CancellationToken ct)
    {
        var page = await client.GetStringAsync(url, ct);
        var token = AntiforgeryToken().Match(page);
        if (!token.Success)
        {
            throw new InvalidOperationException($"No antiforgery token found on {url}.");
        }

        var form = new Dictionary<string, string>(fields)
        {
            ["_handler"] = formName,                                // which form on the page (Blazor's FormName)
            ["__RequestVerificationToken"] = WebUtility.HtmlDecode(token.Groups[1].Value),
        };
        return await client.PostAsync(url, new FormUrlEncodedContent(form), ct);
    }

    public static async Task RegisterAndConfirmAsync(this HttpClient client, string email, string password, CancellationToken ct)
    {
        var register = await client.SubmitFormAsync("/Account/Register", "register", new()
        {
            ["Input.Email"] = email,
            ["Input.Password"] = password,
            ["Input.ConfirmPassword"] = password,
        }, ct);
        if (register.StatusCode != HttpStatusCode.Redirect)
        {
            throw new InvalidOperationException($"Registration failed: {register.StatusCode}");
        }

        // In Development the confirmation page shows the link instead of emailing it.
        var confirmationPage = await client.GetStringAsync(register.Headers.Location, ct);
        var link = ConfirmationLink().Match(confirmationPage);
        if (!link.Success)
        {
            throw new InvalidOperationException("No confirmation link on the page.");
        }

        var confirm = await client.GetStringAsync(WebUtility.HtmlDecode(link.Groups[1].Value), ct);
        if (!confirm.Contains("Thank you for confirming your email", StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Email confirmation failed.");
        }
    }

    public static Task<HttpResponseMessage> LoginAsync(this HttpClient client, string email, string password, CancellationToken ct) =>
        client.SubmitFormAsync("/Account/Login", "login", new()
        {
            ["Input.Email"] = email,
            ["Input.Password"] = password,
        }, ct);

    [GeneratedRegex("name=\"__RequestVerificationToken\" value=\"([^\"]+)\"")]
    private static partial Regex AntiforgeryToken();

    [GeneratedRegex("href=\"([^\"]*Account/ConfirmEmail[^\"]*)\"")]
    private static partial Regex ConfirmationLink();
}
