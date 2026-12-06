using ChatBot.Application.Abstractions;
using ChatBot.Application.Profiles;
using ChatBot.Domain.Profiles;
using ChatBot.Tests.TestSupport;

namespace ChatBot.Tests.Application;

/// <summary>Service tests use fakes (no database), so they are fast and test only the service's rules.</summary>
public sealed class UserProfileServiceTests
{
    private readonly InMemoryUserProfileRepository _repository = new();
    private readonly FakeCurrentUser _currentUser = new("alice");

    private UserProfileService CreateService() => new(_repository, _currentUser, TimeProvider.System);

    [Fact]
    public async Task Anonymous_user_is_refused()
    {
        _currentUser.UserId = null;
        var service = CreateService();

        await Assert.ThrowsAsync<NotAuthenticatedException>(() => service.GetMyProfileAsync(TestContext.Current.CancellationToken));
        await Assert.ThrowsAsync<NotAuthenticatedException>(() => service.SetMyExperienceLevelAsync(ExperienceLevel.Starter, TestContext.Current.CancellationToken));
        Assert.Empty(_repository.All);
    }

    [Fact]
    public async Task First_visit_creates_an_empty_profile()
    {
        var profile = await CreateService().GetMyProfileAsync(TestContext.Current.CancellationToken);

        Assert.False(profile.HasChosenLevel);
        Assert.Single(_repository.All);
    }

    [Fact]
    public async Task Chosen_level_is_saved()
    {
        var service = CreateService();

        await service.SetMyExperienceLevelAsync(ExperienceLevel.Intermediate, TestContext.Current.CancellationToken);
        var profile = await service.GetMyProfileAsync(TestContext.Current.CancellationToken);

        Assert.Equal(ExperienceLevel.Intermediate, profile.ExperienceLevel);
    }

    [Fact]
    public async Task Users_only_ever_see_and_change_their_own_profile()
    {
        // Alice chooses Expert.
        await CreateService().SetMyExperienceLevelAsync(ExperienceLevel.Expert, TestContext.Current.CancellationToken);

        // Bob logs in: he gets his own (empty) profile, not Alice's...
        _currentUser.UserId = "bob";
        var bobs = await CreateService().GetMyProfileAsync(TestContext.Current.CancellationToken);
        Assert.Null(bobs.ExperienceLevel);

        // ...and changing his level does not touch Alice's.
        await CreateService().SetMyExperienceLevelAsync(ExperienceLevel.Starter, TestContext.Current.CancellationToken);
        var alice = await _repository.GetByUserIdAsync("alice", TestContext.Current.CancellationToken);
        Assert.Equal(ExperienceLevel.Expert, alice!.ExperienceLevel);
    }
}
