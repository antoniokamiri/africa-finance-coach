using Microsoft.AspNetCore.Identity;

namespace ChatBot.Infrastructure.Identity;

/// <summary>
/// The account record managed by ASP.NET Core Identity (email, password hash, lockout...).
/// App-specific data about the user lives in <see cref="Domain.Profiles.UserProfile"/>, not here,
/// so the Domain and Application layers never depend on Identity.
/// </summary>
public class ApplicationUser : IdentityUser
{
}
