using ChatBot.Application.Abstractions;

namespace ChatBot.Tests.TestSupport;

/// <summary>A pretend logged-in user. Set <see cref="UserId"/> to null for "not logged in".</summary>
internal sealed class FakeCurrentUser(string? userId) : ICurrentUser
{
    public string? UserId { get; set; } = userId;

    public Task<string?> GetUserIdAsync(CancellationToken cancellationToken = default) => Task.FromResult(UserId);
}
