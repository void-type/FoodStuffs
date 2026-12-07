using FoodStuffs.Model.Data.Models;
using VoidCore.Model.Functional;

namespace FoodStuffs.Model.Events.Images;

internal static class ImageOwnerRules
{
    /// <summary>
    /// Images can only be changed through an owner that is available. A recipe in the recycle bin is hidden by its query filter,
    /// which leaves <see cref="Image.Recipe"/> null even though <see cref="Image.RecipeId"/> is set.
    /// If the recipe is already tracked by the context it is still attached, so <see cref="Recipe.IsDeleted"/> is checked too.
    /// The image must be loaded with both owner navigations.
    /// </summary>
    public static IResult<Image> ValidateOwnerIsAvailable(Image image)
    {
        var hasOwner = image.Recipe is { IsDeleted: false } || image.GroceryItem is not null;

        return hasOwner ?
            Result.Ok(image) :
            Result.Fail<Image>(new ImageNotFoundFailure());
    }
}
