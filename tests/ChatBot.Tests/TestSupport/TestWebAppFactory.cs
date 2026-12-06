using ChatBot.Infrastructure.Persistence;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace ChatBot.Tests.TestSupport;

/// <summary>
/// Runs the real web app in memory, but swaps SQL Server for an in-memory SQLite database
/// so tests need no database server (works on the Linux CI machine too).
/// </summary>
public class TestWebAppFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    /// <summary>Login/register posts allowed per minute. High by default so tests don't trip it.</summary>
    protected virtual int AuthPermitsPerMinute => 1000;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("RateLimiting:AuthPermitsPerMinute", AuthPermitsPerMinute.ToString(System.Globalization.CultureInfo.InvariantCulture));

        builder.ConfigureTestServices(services =>
        {
            // Remove the SQL Server configuration registered by AddInfrastructure...
            services.RemoveAll<IDbContextOptionsConfiguration<AppDbContext>>();
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll<IDbContextFactory<AppDbContext>>();
            services.RemoveAll<AppDbContext>();

            // ...and use SQLite in memory instead.
            _connection.Open();
            services.AddDbContextFactory<AppDbContext>(options => options.UseSqlite(_connection));
        });
    }

    /// <summary>Client that behaves like a browser on HTTPS: keeps cookies, doesn't auto-follow redirects.</summary>
    public HttpClient CreateBrowserClient()
    {
        EnsureDatabaseCreated();
        return CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false,
            HandleCookies = true,
        });
    }

    private void EnsureDatabaseCreated()
    {
        using var scope = Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreated();
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            _connection.Dispose();
        }
    }
}

/// <summary>Same app with a tiny login rate limit, to test the limiter.</summary>
public sealed class LowRateLimitWebAppFactory : TestWebAppFactory
{
    public const int Limit = 3;

    protected override int AuthPermitsPerMinute => Limit;
}
