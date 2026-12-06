using ChatBot.Domain.Profiles;

namespace ChatBot.Application.Profiles;

/// <summary>Use cases for the current user's own profile. There is deliberately no "get by user id".</summary>
public interface IUserProfileService
{
    /// <summary>Returns the current user's profile, creating an empty one on first use.</summary>
    Task<UserProfileDto> GetMyProfileAsync(CancellationToken cancellationToken = default);

    Task<UserProfileDto> SetMyExperienceLevelAsync(ExperienceLevel level, CancellationToken cancellationToken = default);
}
