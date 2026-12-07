using VoidCore.Model.Data;

namespace FoodStuffs.Model.Data.Models;

public class Image : IAuditable
{
    public int Id { get; set; }

    public string FileName { get; set; } = null!;

    public string CreatedBy { get; set; } = null!;

    public DateTimeOffset CreatedOn { get; set; }

    public string ModifiedBy { get; set; } = null!;

    public DateTimeOffset ModifiedOn { get; set; }

    // An image belongs to exactly one owner: a recipe or a grocery item.
    public int? RecipeId { get; set; }

    public virtual Recipe? Recipe { get; set; }

    public int? GroceryItemId { get; set; }

    public virtual GroceryItem? GroceryItem { get; set; }

    public virtual ImageBlob ImageBlob { get; set; } = null!;
}
