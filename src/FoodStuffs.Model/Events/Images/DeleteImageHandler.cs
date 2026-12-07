using FoodStuffs.Model.Data;
using FoodStuffs.Model.Events.Images.Models;
using FoodStuffs.Model.Search;
using Microsoft.EntityFrameworkCore;
using VoidCore.Model.Functional;
using VoidCore.Model.Responses.Messages;

namespace FoodStuffs.Model.Events.Images;

public class DeleteImageHandler(FoodStuffsContext data, ISearchIndexService searchIndex) : CustomEventHandlerAbstract<DeleteImageRequest, EntityMessage<string>>
{
    public override async Task<IResult<EntityMessage<string>>> Handle(DeleteImageRequest request, CancellationToken cancellationToken = default)
    {
        return await data.Images
            .TagWith(GetTag())
            .Include(x => x.Recipe)
            .Include(x => x.GroceryItem)
            .FirstOrDefaultAsync(i => i.FileName == request.Name, cancellationToken)
            .MapAsync(Maybe.From)
            .ToResultAsync(new ImageNotFoundFailure())
            .ThenAsync(ImageOwnerRules.ValidateOwnerIsAvailable)
            .TeeOnSuccessAsync(async i =>
            {
                if (i.Recipe?.PinnedImageId == i.Id)
                {
                    i.Recipe.PinnedImageId = null;
                }

                if (i.GroceryItem?.PinnedImageId == i.Id)
                {
                    i.GroceryItem.PinnedImageId = null;
                }

                data.Remove(i);

                await data.SaveChangesAsync(CancellationToken.None);

                if (i.RecipeId.HasValue)
                {
                    await searchIndex.UpdateAsync(SearchIndex.Recipes, i.RecipeId.Value, CancellationToken.None);
                }
            })
            .SelectAsync(_ => EntityMessage.Create("Image deleted.", request.Name));
    }
}
