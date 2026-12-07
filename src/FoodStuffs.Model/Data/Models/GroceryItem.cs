using VoidCore.Model.Data;

namespace FoodStuffs.Model.Data.Models;

public class GroceryItem : IAuditable
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int InventoryQuantity { get; set; }

    public string CreatedBy { get; set; } = null!;

    public DateTimeOffset CreatedOn { get; set; }

    public string ModifiedBy { get; set; } = null!;

    public DateTimeOffset ModifiedOn { get; set; }

    public Image? DefaultImage => PinnedImage ?? Images.FirstOrDefault();

    public int? PinnedImageId { get; set; }

    public virtual Image? PinnedImage { get; set; }

    public virtual List<Image> Images { get; } = [];

    public virtual List<StorageLocation> StorageLocations { get; } = [];

    public virtual List<GroceryStore> GroceryStores { get; } = [];

    public virtual List<Recipe> Recipes { get; } = [];
}
