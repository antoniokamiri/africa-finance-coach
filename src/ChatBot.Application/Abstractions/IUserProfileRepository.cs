using ChatBot.Domain.Profiles;

namespace ChatBot.Application.Abstractions;

/// <summary>
/// Repository: the only way the Application layer reads or saves user profiles.
/// It hides EF Core, so services can be tested with a fake and the database can change.
/// </summary>
public interface IUserProfileRepository
{
    Task<UserProfile?> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default);

    Task AddAsync(UserProfile profile, CancellationToken cancellationToken = default);

    Task UpdateAsync(UserProfile profile, CancellationToken cancellationToken = default);
}
