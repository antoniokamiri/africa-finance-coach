using Microsoft.AspNetCore.Identity;

namespace ChatBot.Web.Security;

/// <summary>
/// Password and lockout rules in one place. Length matters most for strength,
/// so we require 12+ characters with a mix of character types.
/// </summary>
public static class PasswordRules
{
    public const int MinimumLength = 12;

    public static void Apply(IdentityOptions options)
    {
        options.Password.RequiredLength = MinimumLength;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequiredUniqueChars = 5;

        // Lockout: 5 wrong passwords lock the account for 15 minutes (slows down password guessing).
        options.Lockout.AllowedForNewUsers = true;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);

        options.User.RequireUniqueEmail = true;
        options.SignIn.RequireConfirmedAccount = true;
    }
}
