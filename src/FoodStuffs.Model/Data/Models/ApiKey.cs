using VoidCore.Model.Data;

namespace FoodStuffs.Model.Data.Models;

/// <summary>
/// A key that lets a script or integration call the API without a signed-in person. Only the hash of the key is stored.
/// </summary>
public class ApiKey : IAuditable
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string KeyHash { get; set; } = null!;

    public string KeyPrefix { get; set; } = null!;

    public DateTimeOffset? LastUsedOn { get; set; }

    public string CreatedBy { get; set; } = null!;

    public DateTimeOffset CreatedOn { get; set; }

    public string ModifiedBy { get; set; } = null!;

    public DateTimeOffset ModifiedOn { get; set; }
}
