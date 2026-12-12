namespace FoodStuffs.Model.Auth;

/// <summary>
/// A newly generated API key. The key is shown to the person once. Only the hash and prefix are stored.
/// </summary>
/// <param name="Key">The full key to give to the caller.</param>
/// <param name="Hash">The hash to store and look the key up by.</param>
/// <param name="Prefix">The start of the key, safe to show so keys can be told apart.</param>
public sealed record GeneratedApiKey(string Key, string Hash, string Prefix);
