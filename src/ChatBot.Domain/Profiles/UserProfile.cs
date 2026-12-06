namespace ChatBot.Domain.Profiles;

/// <summary>
/// App-specific information about a user. One profile per user account.
/// The entity protects its own rules: values can only change through its methods.
/// </summary>
public sealed class UserProfile
{
    // Needed by EF Core to load rows from the database.
    private UserProfile()
    {
        UserId = "";
    }

    public UserProfile(string userId, DateTimeOffset nowUtc)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        UserId = userId;
        CreatedUtc = nowUtc;
        UpdatedUtc = nowUtc;
    }

    public int Id { get; private set; }

    /// <summary>The Identity user id (owner of this profile).</summary>
    public string UserId { get; private set; }

    /// <summary>Null until the user has chosen a level (first login shows the choice).</summary>
    public ExperienceLevel? ExperienceLevel { get; private set; }

    public DateTimeOffset CreatedUtc { get; private set; }

    public DateTimeOffset UpdatedUtc { get; private set; }

    public void SetExperienceLevel(ExperienceLevel level, DateTimeOffset nowUtc)
    {
        if (!Enum.IsDefined(level))
        {
            throw new ArgumentOutOfRangeException(nameof(level), level, "Unknown experience level.");
        }

        ExperienceLevel = level;
        UpdatedUtc = nowUtc;
    }
}
