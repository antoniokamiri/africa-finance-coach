using System.Net;

using ChatBot.Infrastructure.Identity;

using Microsoft.AspNetCore.Identity;

namespace ChatBot.Web.Components.Account;

/// <summary>
/// DEVELOPMENT ONLY. Instead of sending email, writes the link to the console log so you can
/// test registration and password reset without an email account.
/// These links are secrets (anyone with one can confirm the account or reset the password),
/// so this class is registered only when the app runs in the Development environment.
/// </summary>
internal sealed class DevelopmentEmailSender(ILogger<DevelopmentEmailSender> logger) : IEmailSender<ApplicationUser>
{
    public Task SendConfirmationLinkAsync(ApplicationUser user, string email, string confirmationLink)
    {
        // Identity HTML-encodes links for email bodies; decode so the console link can be copied.
        logger.LogWarning("[DEV EMAIL] Confirm account for {Email}: {Link}", email, WebUtility.HtmlDecode(confirmationLink));
        return Task.CompletedTask;
    }

    public Task SendPasswordResetLinkAsync(ApplicationUser user, string email, string resetLink)
    {
        logger.LogWarning("[DEV EMAIL] Password reset for {Email}: {Link}", email, WebUtility.HtmlDecode(resetLink));
        return Task.CompletedTask;
    }

    public Task SendPasswordResetCodeAsync(ApplicationUser user, string email, string resetCode)
    {
        logger.LogWarning("[DEV EMAIL] Password reset code for {Email}: {Code}", email, resetCode);
        return Task.CompletedTask;
    }
}
