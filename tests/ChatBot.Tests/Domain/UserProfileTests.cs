using ChatBot.Domain.Profiles;

namespace ChatBot.Tests.Domain;

public sealed class UserProfileTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 6, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public void New_profile_has_no_level_yet()
    {
        var profile = new UserProfile("user-1", Now);

        Assert.Null(profile.ExperienceLevel);
        Assert.Equal(Now, profile.CreatedUtc);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Profile_requires_a_user_id(string userId)
    {
        Assert.ThrowsAny<ArgumentException>(() => new UserProfile(userId, Now));
    }

    [Fact]
    public void Setting_a_level_updates_the_timestamp()
    {
        var profile = new UserProfile("user-1", Now);
        var later = Now.AddMinutes(5);

        profile.SetExperienceLevel(ExperienceLevel.Expert, later);

        Assert.Equal(ExperienceLevel.Expert, profile.ExperienceLevel);
        Assert.Equal(later, profile.UpdatedUtc);
    }

    [Fact]
    public void Unknown_level_is_rejected()
    {
        var profile = new UserProfile("user-1", Now);

        Assert.Throws<ArgumentOutOfRangeException>(() => profile.SetExperienceLevel((ExperienceLevel)99, Now));
    }
}
