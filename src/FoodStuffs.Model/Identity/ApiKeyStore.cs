using FoodStuffs.Model.Auth;
using FoodStuffs.Model.Data;
using Microsoft.EntityFrameworkCore;

namespace FoodStuffs.Model.Identity;

public class ApiKeyStore(FoodStuffsContext data, TimeProvider timeProvider) : IApiKeyStore
{
    // Recording every use would write on every request. Knowing roughly when a key was last used is enough.
    private static readonly TimeSpan _lastUsedGranularity = TimeSpan.FromMinutes(10);

    public async Task<ApiKeyIdentity?> FindAsync(string keyHash, CancellationToken cancellationToken)
    {
        var key = await data.ApiKeys
            .TagWith("Auth API key lookup")
            .AsNoTracking()
            .Where(k => k.KeyHash == keyHash)
            .Select(k => new { k.Id, k.Name, k.LastUsedOn })
            .FirstOrDefaultAsync(cancellationToken);

        if (key is null)
        {
            return null;
        }

        var now = timeProvider.GetUtcNow();

        if (key.LastUsedOn is null || now - key.LastUsedOn > _lastUsedGranularity)
        {
            // Bypasses the audit interceptor on purpose so using a key doesn't overwrite who last edited it.
            await data.ApiKeys
                .TagWith("Auth API key last used")
                .Where(k => k.Id == key.Id)
                .ExecuteUpdateAsync(setters => setters.SetProperty(k => k.LastUsedOn, now), cancellationToken);
        }

        return new ApiKeyIdentity(key.Name, []);
    }
}
