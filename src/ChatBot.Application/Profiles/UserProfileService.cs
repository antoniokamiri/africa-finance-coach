using ChatBot.Application.Abstractions;
using ChatBot.Domain.Profiles;

namespace ChatBot.Application.Profiles;

/// <summary>
/// Service layer: business logic + authorisation, between the UI and the repository.
/// Every method works on the CURRENT user only (from <see cref="ICurrentUser"/>).
/// </summary>
public sealed class UserProfileService(
    IUserProfileRepository repository,
    ICurrentUser currentUser,
    TimeProvider timeProvider) : IUserProfileService
{
    public async Task<UserProfileDto> GetMyProfileAsync(CancellationToken cancellationToken = default)
    {
        var profile = await GetOrCreateMyProfileAsync(cancellationToken);
        return ToDto(profile);
    }

    public async Task<UserProfileDto> SetMyExperienceLevelAsync(ExperienceLevel level, CancellationToken cancellationToken = default)
    {
        var profile = await GetOrCreateMyProfileAsync(cancellationToken);
        profile.SetExperienceLevel(level, timeProvider.GetUtcNow());
        await repository.UpdateAsync(profile, cancellationToken);
        return ToDto(profile);
    }

    private async Task<UserProfile> GetOrCreateMyProfileAsync(CancellationToken cancellationToken)
    {
        var userId = await currentUser.GetUserIdAsync(cancellationToken)
            ?? throw new NotAuthenticatedException();

        var profile = await repository.GetByUserIdAsync(userId, cancellationToken);
        if (profile is null)
        {
            profile = new UserProfile(userId, timeProvider.GetUtcNow());
            await repository.AddAsync(profile, cancellationToken);
        }

        return profile;
    }

    private static UserProfileDto ToDto(UserProfile profile) => new(profile.ExperienceLevel);
}
