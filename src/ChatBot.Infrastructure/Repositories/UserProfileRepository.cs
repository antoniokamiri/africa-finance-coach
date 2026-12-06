using ChatBot.Application.Abstractions;
using ChatBot.Domain.Profiles;
using ChatBot.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace ChatBot.Infrastructure.Repositories;

/// <summary>
/// EF Core implementation of <see cref="IUserProfileRepository"/>.
/// Uses a DbContext FACTORY: in Blazor Server one user's connection (circuit) can live for hours,
/// and a DbContext is not safe to share across that time, so each operation gets a fresh, short-lived one.
/// </summary>
internal sealed class UserProfileRepository(IDbContextFactory<AppDbContext> contextFactory) : IUserProfileRepository
{
    public async Task<UserProfile?> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        // LINQ is translated to a parameterised SQL query (no SQL injection).
        return await db.UserProfiles.AsNoTracking().SingleOrDefaultAsync(p => p.UserId == userId, cancellationToken);
    }

    public async Task AddAsync(UserProfile profile, CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        db.UserProfiles.Add(profile);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(UserProfile profile, CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        db.UserProfiles.Update(profile);
        await db.SaveChangesAsync(cancellationToken);
    }
}
