namespace FoodStuffs.Model.Events.ApiKeys.Models;

/// <summary>
/// The only time the full key is available. Only its hash is stored.
/// </summary>
public record CreateApiKeyResponse(
    int Id,
    string Message,
    string Key);
