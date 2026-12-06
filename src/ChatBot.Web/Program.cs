using ChatBot.Application;
using ChatBot.Application.Abstractions;
using ChatBot.Infrastructure;
using ChatBot.Infrastructure.Identity;
using ChatBot.Infrastructure.Persistence;
using ChatBot.Web.Components;
using ChatBot.Web.Components.Account;
using ChatBot.Web.Security;

using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;

using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddMudServices();

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<IdentityRedirectManager>();
builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = IdentityConstants.ApplicationScheme;
        options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
    })
    .AddIdentityCookies();

// ---- Layers (dependency injection: register each layer's services once, here) ----
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddApplication();
builder.Services.AddInfrastructure(connectionString);
builder.Services.AddScoped<ICurrentUser, CurrentUser>();
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// ---- ASP.NET Core Identity (accounts) ----
builder.Services.AddIdentityCore<ApplicationUser>(options =>
    {
        PasswordRules.Apply(options);
        options.Stores.SchemaVersion = IdentitySchemaVersions.Version3;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();

// Password reset tokens expire after 1 hour (default is 1 day).
builder.Services.Configure<DataProtectionTokenProviderOptions>(options => options.TokenLifespan = TimeSpan.FromHours(1));

if (builder.Environment.IsDevelopment())
{
    builder.Services.AddSingleton<IEmailSender<ApplicationUser>, DevelopmentEmailSender>();
}
else
{
    builder.Services.AddSingleton<IEmailSender<ApplicationUser>, IdentityNoOpEmailSender>();
}

// ---- Security settings ----
// Login cookie: only sent over HTTPS, not readable by JavaScript, not sent on cross-site requests.
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "__Host-ChatBot.Auth";   // __Host- prefix: HTTPS only, this exact site only
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
});

// Antiforgery cookie (protects forms from being submitted by other websites).
builder.Services.AddAntiforgery(options =>
{
    options.Cookie.Name = "__Host-ChatBot.Antiforgery";
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
});

builder.Services.AddAuthRateLimiting();

// HSTS: tells browsers "only ever use HTTPS for this site" for the next 365 days.
builder.Services.AddHsts(options =>
{
    options.MaxAge = TimeSpan.FromDays(365);
    options.IncludeSubDomains = true;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseMiddleware<SecurityHeadersMiddleware>();
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseRateLimiter();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Add additional endpoints required by the Identity /Account Razor components.
app.MapAdditionalIdentityEndpoints();

app.Run();

// Makes the auto-generated Program class visible to the integration tests.
public partial class Program;
