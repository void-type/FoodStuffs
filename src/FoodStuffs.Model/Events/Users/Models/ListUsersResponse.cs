namespace FoodStuffs.Model.Events.Users.Models;

public record ListUsersResponse(
    int Id,
    string Email,
    string? DisplayName,
    DateTimeOffset? LastSignInOn);
