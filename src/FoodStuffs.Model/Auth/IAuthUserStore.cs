namespace FoodStuffs.Model.Auth;

/// <summary>
/// The application's list of people who may sign in. The identity provider proves who someone is and this decides whether they have access.
/// </summary>
public interface IAuthUserStore
{
    /// <summary>
    /// Check a completed provider sign-in against the user list.
    /// </summary>
    /// <returns>The user, or null when the email isn't on the list or the provider identity doesn't match the one the user is bound to.</returns>
    Task<AuthUser?> SignInAsync(ExternalLogin login, CancellationToken cancellationToken);

    /// <summary>
    /// Find a user by email so their access can be rechecked during a session.
    /// </summary>
    /// <returns>The user, or null when they're no longer on the list.</returns>
    Task<AuthUser?> FindAsync(string email, CancellationToken cancellationToken);

    /// <summary>
    /// Add users for any of the emails that aren't on the list yet. Used to seed the first user.
    /// </summary>
    Task EnsureUsersAsync(IReadOnlyCollection<string> emails, CancellationToken cancellationToken);
}
