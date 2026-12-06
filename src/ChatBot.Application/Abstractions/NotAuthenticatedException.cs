namespace ChatBot.Application.Abstractions;

/// <summary>Thrown by a service when an operation needs a logged-in user and there is none.</summary>
public sealed class NotAuthenticatedException() : Exception("You must be logged in to do this.");
