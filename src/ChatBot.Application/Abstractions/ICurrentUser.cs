namespace ChatBot.Application.Abstractions;

/// <summary>
/// Who is making the request. Implemented by the Web layer (from the login cookie).
/// Services use this instead of trusting a user id passed in from the UI,
/// so a user can never act on someone else's data by changing a parameter.
/// </summary>
public interface ICurrentUser
{
    /// <summary>The logged-in user's id, or null when nobody is logged in.</summary>
    Task<string?> GetUserIdAsync(CancellationToken cancellationToken = default);
}
