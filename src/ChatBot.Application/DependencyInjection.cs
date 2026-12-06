using ChatBot.Application.Profiles;

using Microsoft.Extensions.DependencyInjection;

namespace ChatBot.Application;

public static class DependencyInjection
{
    /// <summary>Registers the Application layer's services.</summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddScoped<IUserProfileService, UserProfileService>();
        return services;
    }
}
