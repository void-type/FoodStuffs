namespace FoodStuffs.Model.Auth;

/// <summary>
/// The identity of a caller that authenticated with an API key.
/// </summary>
/// <param name="Name">The name given to the key when it was created.</param>
/// <param name="Roles">The roles granted by the application.</param>
public sealed record ApiKeyIdentity(string Name, IReadOnlyCollection<string> Roles);
