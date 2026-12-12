namespace FoodStuffs.Model.Events.ApiKeys.Models;

public record ListApiKeysResponse(
    int Id,
    string Name,
    string KeyPrefix,
    string CreatedBy,
    DateTimeOffset CreatedOn,
    DateTimeOffset? LastUsedOn);
