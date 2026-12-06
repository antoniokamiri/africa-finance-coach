using ChatBot.Domain.Profiles;

namespace ChatBot.Application.Profiles;

/// <summary>What the UI is allowed to see about the current user's profile.</summary>
public sealed record UserProfileDto(ExperienceLevel? ExperienceLevel)
{
    public bool HasChosenLevel => ExperienceLevel is not null;
}
