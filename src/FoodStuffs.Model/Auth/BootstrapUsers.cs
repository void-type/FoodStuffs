namespace FoodStuffs.Model.Auth;

/// <summary>
/// The users from the Authentication:BootstrapEmails setting. They're added back at every startup, so deleting them or changing their email
/// in the app wouldn't last.
/// </summary>
public class BootstrapUsers(IEnumerable<string> emails)
{
    private readonly HashSet<string> _emails = emails.Select(AuthEmail.Normalize).ToHashSet(StringComparer.Ordinal);

    /// <summary>
    /// Check if a normalized email belongs to a bootstrap user.
    /// </summary>
    public bool Contains(string email) => _emails.Contains(email);
}
