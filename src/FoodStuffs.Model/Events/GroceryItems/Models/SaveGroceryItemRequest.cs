namespace FoodStuffs.Model.Events.GroceryItems.Models;

public record SaveGroceryItemRequest(
    int Id,
    string Name,
    int? InventoryQuantity,
    List<string> StorageLocations,
    List<string> GroceryStores);
