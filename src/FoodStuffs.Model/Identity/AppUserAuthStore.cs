using FoodStuffs.Model.Auth;
using FoodStuffs.Model.Data;
using FoodStuffs.Model.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace FoodStuffs.Model.Identity;

public class AppUserAuthStore(FoodStuffsContext data, TimeProvider timeProvider) : IAuthUserStore
{
    private const int DisplayNameMaxLength = 200;

    public async Task<AuthUser?> SignInAsync(ExternalLogin login, CancellationToken cancellationToken)
    {
        var email = AuthEmail.Normalize(login.Email);

        var user = await data.AppUsers
            .TagWith("Auth sign-in lookup")
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == email, cancellationToken);

        if (user is null)
        {
            return null;
        }

        // A user is bound to the provider identity from their first sign-in. When the provider is changed in configuration the issuer
        // differs, so the user binds to the new provider by email instead of being locked out.
        var isBoundToThisIssuer = user.ExternalSubject is not null && string.Equals(user.ExternalIssuer, login.Issuer, StringComparison.Ordinal);

        if (isBoundToThisIssuer && !string.Equals(user.ExternalSubject, login.Subject, StringComparison.Ordinal))
        {
            return null;
        }

        var displayName = string.IsNullOrWhiteSpace(login.DisplayName)
            ? user.DisplayName
            : Truncate(login.DisplayName.Trim(), DisplayNameMaxLength);

        var now = timeProvider.GetUtcNow();

        // Bypasses the audit interceptor on purpose so signing in doesn't overwrite who last edited the user.
        await data.AppUsers
            .TagWith("Auth sign-in update")
            .Where(u => u.Id == user.Id)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(u => u.ExternalIssuer, login.Issuer)
                    .SetProperty(u => u.ExternalSubject, login.Subject)
                    .SetProperty(u => u.DisplayName, displayName)
                    .SetProperty(u => u.LastSignInOn, now),
                cancellationToken);

        return new AuthUser(user.Email, displayName, []);
    }

    public async Task<AuthUser?> FindAsync(string email, CancellationToken cancellationToken)
    {
        var normalized = AuthEmail.Normalize(email);

        var user = await data.AppUsers
            .TagWith("Auth user lookup")
            .AsNoTracking()
            .Where(u => u.Email == normalized)
            .Select(u => new { u.Email, u.DisplayName })
            .FirstOrDefaultAsync(cancellationToken);

        return user is null ? null : new AuthUser(user.Email, user.DisplayName, []);
    }

    public async Task EnsureUsersAsync(IReadOnlyCollection<string> emails, CancellationToken cancellationToken)
    {
        var wanted = emails
            .Select(AuthEmail.Normalize)
            .Where(e => e.Length > 0)
            .Distinct(StringComparer.Ordinal)
            .ToList();

        if (wanted.Count == 0)
        {
            return;
        }

        var existing = await data.AppUsers
            .TagWith("Auth bootstrap lookup")
            .Where(u => wanted.Contains(u.Email))
            .Select(u => u.Email)
            .ToListAsync(cancellationToken);

        var missing = wanted.Except(existing, StringComparer.Ordinal).ToList();

        if (missing.Count == 0)
        {
            return;
        }

        data.AppUsers.AddRange(missing.Select(email => new AppUser { Email = email }));

        await data.SaveChangesAsync(cancellationToken);
    }

    private static string Truncate(string value, int maxLength)
    {
        return value.Length <= maxLength ? value : value[..maxLength];
    }
}
