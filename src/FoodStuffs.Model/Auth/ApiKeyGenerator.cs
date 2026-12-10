using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;

namespace FoodStuffs.Model.Auth;

/// <summary>
/// Makes and hashes API keys. Keys are random, so a fast unsalted hash is enough to protect them in storage and allows lookup by hash.
/// </summary>
public static class ApiKeyGenerator
{
    private const string KeyPrefix = "vk_";
    private const int VisibleSecretCharacters = 4;
    private const int SecretBytes = 32;

    public static GeneratedApiKey Generate()
    {
        var key = KeyPrefix + Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(SecretBytes));

        return new GeneratedApiKey(key, Hash(key), key[..(KeyPrefix.Length + VisibleSecretCharacters)]);
    }

    public static string Hash(string key)
    {
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(key)));
    }
}
