using ChatBot.Domain.Profiles;
using ChatBot.Infrastructure.Identity;
using ChatBot.Infrastructure.Repositories;
using ChatBot.Tests.TestSupport;

using Microsoft.EntityFrameworkCore;

namespace ChatBot.Tests.Infrastructure;

/// <summary>Repository tests run real EF Core queries against an in-memory SQLite database.</summary>
public sealed class UserProfileRepositoryTests : IDisposable
{
    private static readonly DateTimeOffset Now = new(2026, 12, 6, 10, 0, 0, TimeSpan.Zero);
    private readonly SqliteTestDatabase _database = new();
    private readonly UserProfileRepository _repository;

    public UserProfileRepositoryTests()
    {
        _repository = new UserProfileRepository(_database);
        using var db = _database.CreateDbContext();
        db.Users.AddRange(new ApplicationUser { Id = "alice", UserName = "alice@example.com" },
                          new ApplicationUser { Id = "bob", UserName = "bob@example.com" });
        db.SaveChanges();
    }

    public void Dispose() => _database.Dispose();

    [Fact]
    public async Task Saves_and_loads_a_profile()
    {
        var ct = TestContext.Current.CancellationToken;
        var profile = new UserProfile("alice", Now);
        profile.SetExperienceLevel(ExperienceLevel.Starter, Now);

        await _repository.AddAsync(profile, ct);
        var loaded = await _repository.GetByUserIdAsync("alice", ct);

        Assert.NotNull(loaded);
        Assert.Equal(ExperienceLevel.Starter, loaded.ExperienceLevel);
        Assert.Null(await _repository.GetByUserIdAsync("bob", ct));
    }

    [Fact]
    public async Task Updates_an_existing_profile()
    {
        var ct = TestContext.Current.CancellationToken;
        await _repository.AddAsync(new UserProfile("alice", Now), ct);

        var loaded = (await _repository.GetByUserIdAsync("alice", ct))!;
        loaded.SetExperienceLevel(ExperienceLevel.Expert, Now.AddDays(1));
        await _repository.UpdateAsync(loaded, ct);

        Assert.Equal(ExperienceLevel.Expert, (await _repository.GetByUserIdAsync("alice", ct))!.ExperienceLevel);
    }

    [Fact]
    public async Task Only_one_profile_per_user()
    {
        var ct = TestContext.Current.CancellationToken;
        await _repository.AddAsync(new UserProfile("alice", Now), ct);

        await Assert.ThrowsAsync<DbUpdateException>(() => _repository.AddAsync(new UserProfile("alice", Now), ct));
    }

    [Fact]
    public async Task Profile_must_belong_to_an_existing_account()
    {
        await Assert.ThrowsAsync<DbUpdateException>(
            () => _repository.AddAsync(new UserProfile("no-such-user", Now), TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Deleting_the_account_deletes_the_profile()
    {
        var ct = TestContext.Current.CancellationToken;
        await _repository.AddAsync(new UserProfile("alice", Now), ct);

        await using (var db = _database.CreateDbContext())
        {
            db.Users.Remove(await db.Users.SingleAsync(u => u.Id == "alice", ct));
            await db.SaveChangesAsync(ct);
        }

        Assert.Null(await _repository.GetByUserIdAsync("alice", ct));
    }
}
