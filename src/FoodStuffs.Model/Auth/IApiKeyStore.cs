namespace FoodStuffs.Model.Auth;

/// <summary>
/// The application's API keys. Only hashes are stored, so a key can't be read back after it is created.
/// </summary>
public interface IApiKeyStore
{
    /// <summary>
    /// Find the key with a hash, noting that it was used.
    /// </summary>
    /// <returns>The key's identity, or null when no key has the hash.</returns>
    Task<ApiKeyIdentity?> FindAsync(string keyHash, CancellationToken cancellationToken);
}
