namespace FoodStuffs.Model.Auth;

/// <summary>
/// The identity an OpenID Connect provider asserted for a sign-in.
/// </summary>
/// <param name="Issuer">The provider that issued the identity.</param>
/// <param name="Subject">The provider's stable identifier for the person. Only unique within the issuer.</param>
/// <param name="Email">The email address the provider reported.</param>
/// <param name="DisplayName">The name the provider reported, if any.</param>
public sealed record ExternalLogin(string Issuer, string Subject, string Email, string? DisplayName);
