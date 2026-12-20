namespace FoodStuffs.Web.Auth;

/// <summary>
/// Authentication settings from the "Authentication" configuration section. Works with any OpenID Connect provider that publishes a discovery document.
/// </summary>
public class AuthenticationSettings
{
    private static readonly string[] _defaultScopes = ["openid", "profile", "email"];

    /// <summary>
    /// Turns authentication off and treats every request as <see cref="DisabledUserEmail"/>. Must be set on purpose, so a missing provider
    /// configuration stops the app from starting instead of leaving it open.
    /// </summary>
    public bool Disabled { get; init; }

    /// <summary>
    /// The provider's issuer URL, such as https://accounts.google.com.
    /// </summary>
    public string? Authority { get; init; }

    public string? ClientId { get; init; }

    public string? ClientSecret { get; init; }

    /// <summary>
    /// Scopes to request. Defaults to openid, profile, and email when empty.
    /// </summary>
    public List<string> Scopes { get; init; } = [];

    /// <summary>
    /// The claim that holds the user's email address. Some providers use another claim, like preferred_username.
    /// </summary>
    public string EmailClaim { get; init; } = "email";

    /// <summary>
    /// The claim that holds the user's display name.
    /// </summary>
    public string NameClaim { get; init; } = "name";

    /// <summary>
    /// Require the provider to say the email is verified. Turn off for providers that don't send email_verified.
    /// </summary>
    public bool RequireVerifiedEmail { get; init; } = true;

    /// <summary>
    /// Sent to the provider on every sign-in, such as select_account. Not every provider supports every value.
    /// </summary>
    public string? Prompt { get; init; }

    /// <summary>
    /// How long a sign-in lasts without activity.
    /// </summary>
    public TimeSpan SessionLifetime { get; init; } = TimeSpan.FromDays(30);

    /// <summary>
    /// How often a signed-in user is checked against the user list, so removing a user takes effect without waiting for the session to end.
    /// </summary>
    public TimeSpan UserRefreshInterval { get; init; } = TimeSpan.FromMinutes(1);

    /// <summary>
    /// The user every request acts as when authentication is disabled.
    /// </summary>
    public string DisabledUserEmail { get; init; } = "dev@localhost";

    /// <summary>
    /// The request header callers send an API key in.
    /// </summary>
    public string ApiKeyHeader { get; init; } = "X-Api-Key";

    /// <summary>
    /// Emails added to the user list at startup when missing, so the first person can sign in. They can't be deleted or changed in the app while they're listed here.
    /// </summary>
    public List<string> BootstrapEmails { get; init; } = [];

    /// <summary>
    /// Where to store the keys that protect the sign-in cookie. Set this when the app runs where the default location doesn't last, like a container.
    /// </summary>
    public string? DataProtectionKeysPath { get; init; }

    public IReadOnlyCollection<string> EffectiveScopes => Scopes.Count > 0 ? Scopes : _defaultScopes;

    public void Validate()
    {
        if (Disabled)
        {
            return;
        }

        var missing = new List<string>();

        if (string.IsNullOrWhiteSpace(Authority))
        {
            missing.Add(nameof(Authority));
        }

        if (string.IsNullOrWhiteSpace(ClientId))
        {
            missing.Add(nameof(ClientId));
        }

        if (string.IsNullOrWhiteSpace(ClientSecret))
        {
            missing.Add(nameof(ClientSecret));
        }

        if (missing.Count > 0)
        {
            throw new InvalidOperationException(
                $"Authentication isn't configured. Set Authentication:{string.Join(", Authentication:", missing)}, or set Authentication:Disabled to true to run without authentication.");
        }
    }
}
