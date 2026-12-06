using ChatBot.Application.Abstractions;
using ChatBot.Infrastructure.Persistence;
using ChatBot.Infrastructure.Repositories;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ChatBot.Infrastructure;

public static class DependencyInjection
{
    /// <summary>Registers the database and repositories.</summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        // Factory for repositories (Blazor Server), plus a scoped context for ASP.NET Core Identity.
        services.AddDbContextFactory<AppDbContext>(options => options.UseSqlServer(connectionString));

        services.AddScoped<IUserProfileRepository, UserProfileRepository>();
        return services;
    }
}
