using VoidCore.Model.Data;

namespace FoodStuffs.Model.Data.Models;

/// <summary>
/// A person who is allowed to sign in. Access is granted by email and the identity provider's issuer and subject are bound on first sign-in.
/// </summary>
public class AppUser : IAuditable
{
    public int Id { get; set; }

    public string Email { get; set; } = null!;

    public string? DisplayName { get; set; }

    public string? ExternalIssuer { get; set; }

    public string? ExternalSubject { get; set; }

    public DateTimeOffset? LastSignInOn { get; set; }

    public string CreatedBy { get; set; } = null!;

    public DateTimeOffset CreatedOn { get; set; }

    public string ModifiedBy { get; set; } = null!;

    public DateTimeOffset ModifiedOn { get; set; }
}
