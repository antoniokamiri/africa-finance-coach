using System.Security.Claims;

using ChatBot.Application.Abstractions;

using Microsoft.AspNetCore.Components.Authorization;

namespace ChatBot.Web.Security;

/// <summary>
/// Reads the logged-in user's id from the authentication state (the login cookie's claims).
/// Works both in static pages and in interactive Blazor Server components.
/// </summary>
internal sealed class CurrentUser(AuthenticationStateProvider authenticationStateProvider) : ICurrentUser
{
    public async Task<string?> GetUserIdAsync(CancellationToken cancellationToken = default)
    {
        var state = await authenticationStateProvider.GetAuthenticationStateAsync();
        var user = state.User;
        return user.Identity?.IsAuthenticated == true
            ? user.FindFirstValue(ClaimTypes.NameIdentifier)
            : null;
    }
}
