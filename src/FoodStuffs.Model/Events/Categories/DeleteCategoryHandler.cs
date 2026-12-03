using FoodStuffs.Model.Data;
using FoodStuffs.Model.Events.Categories.Models;
using FoodStuffs.Model.Search;
using Microsoft.EntityFrameworkCore;
using VoidCore.Model.Functional;
using VoidCore.Model.Responses.Messages;

namespace FoodStuffs.Model.Events.Categories;

public class DeleteCategoryHandler(FoodStuffsContext data, ISearchIndexService searchIndex) : CustomEventHandlerAbstract<DeleteCategoryRequest, EntityMessage<int>>
{
    public override async Task<IResult<EntityMessage<int>>> Handle(DeleteCategoryRequest request, CancellationToken cancellationToken = default)
    {
        return await data.Categories
            .TagWith(GetTag())
            .Include(c => c.Recipes)
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken)
            .MapAsync(Maybe.From)
            .ToResultAsync(new CategoryNotFoundFailure())
            .TeeOnSuccessAsync(async c =>
            {
                var recipeIds = c.Recipes.ConvertAll(r => r.Id);

                data.Categories.Remove(c);

                await data.SaveChangesAsync(CancellationToken.None);

                searchIndex.EnqueueUpdate(SearchIndex.Recipes, recipeIds);
            })
            .SelectAsync(r => EntityMessage.Create("Category deleted.", r.Id));
    }
}
