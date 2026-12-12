namespace FoodStuffs.Model.Auth;

/// <summary>
/// A person who is allowed to sign in to the application.
/// </summary>
/// <param name="Email">The normalized email address that identifies the user.</param>
/// <param name="DisplayName">The name from the identity provider, if known.</param>
/// <param name="Roles">The roles granted by the application. Authorization policies map to these.</param>
public sealed record AuthUser(string Email, string? DisplayName, IReadOnlyCollection<string> Roles);
