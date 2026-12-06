using ChatBot.Application.Abstractions;
using ChatBot.Domain.Profiles;

namespace ChatBot.Tests.TestSupport;

/// <summary>A fake repository that keeps profiles in a dictionary, so service tests need no database.</summary>
internal sealed class InMemoryUserProfileRepository : IUserProfileRepository
{
    private readonly Dictionary<string, UserProfile> _profiles = [];

    public IReadOnlyCollection<UserProfile> All => _profiles.Values;

    public Task<UserProfile?> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default) =>
        Task.FromResult(_profiles.GetValueOrDefault(userId));

    public Task AddAsync(UserProfile profile, CancellationToken cancellationToken = default)
    {
        _profiles.Add(profile.UserId, profile);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(UserProfile profile, CancellationToken cancellationToken = default)
    {
        _profiles[profile.UserId] = profile;
        return Task.CompletedTask;
    }
}
