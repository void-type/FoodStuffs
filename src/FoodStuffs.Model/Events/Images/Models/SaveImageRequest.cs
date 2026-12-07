namespace FoodStuffs.Model.Events.Images.Models;

public record SaveImageRequest(int? RecipeId, int? GroceryItemId, Stream FileStream);
