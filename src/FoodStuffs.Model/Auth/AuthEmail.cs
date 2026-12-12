namespace FoodStuffs.Model.Auth;

public static class AuthEmail
{
    /// <summary>
    /// Emails are stored trimmed and lowercase so a lookup matches however the provider or a person typed it, regardless of database collation.
    /// </summary>
    public static string Normalize(string? email)
    {
        return (email ?? string.Empty).Trim().ToLowerInvariant();
    }
}
