using FoodStuffs.Model.Data;
using FoodStuffs.Model.Data.Models;
using FoodStuffs.Model.Data.Queries;
using FoodStuffs.Model.Events.GroceryStores.Models;
using FoodStuffs.Model.Search;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using VoidCore.EntityFramework;
using VoidCore.Model.Functional;
using VoidCore.Model.Responses.Messages;
using VoidCore.Model.RuleValidator;

namespace FoodStuffs.Model.Events.GroceryStores;

public class SaveGroceryStoreHandler(FoodStuffsContext data, SaveGroceryStoreRequestValidator validator, ISearchIndexService searchIndex) : CustomEventHandlerAbstract<SaveGroceryStoreRequest, EntityMessage<int>>
{
    public override async Task<IResult<EntityMessage<int>>> Handle(SaveGroceryStoreRequest request, CancellationToken cancellationToken = default)
    {
        return await request
            .Validate(validator)
            .ThenAsync(async request => await SaveAsync(request, cancellationToken));
    }

    private async Task<IResult<EntityMessage<int>>> SaveAsync(SaveGroceryStoreRequest request, CancellationToken cancellationToken)
    {
        var requestedName = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(request.Name).Trim();

        var byId = new GroceryStoresWithAllRelatedSpecification(request.Id);

        var maybeGroceryStore = await data.GroceryStores
            .TagWith(GetTag(byId))
            .AsSplitQuery()
            .ApplyEfSpecification(byId)
            .OrderBy(x => x.Id)
            .FirstOrDefaultAsync(cancellationToken)
            .MapAsync(Maybe.From);

        // Check for conflicting items by name
        var byName = new GroceryStoresSpecification(requestedName);

        var conflictingGroceryStore = await data.GroceryStores
            .TagWith(GetTag(byName))
            .AsSplitQuery()
            .ApplyEfSpecification(byName)
            .OrderBy(x => x.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (conflictingGroceryStore is not null && conflictingGroceryStore.Id != request.Id)
        {
            return Fail(new Failure("Grocery store name already exists.", "name"));
        }

        var groceryStoreToEdit = maybeGroceryStore.Unwrap(() => new GroceryStore());

        var relatedGroceryItemIds = groceryStoreToEdit.GroceryItems.Select(gi => gi.Id).ToHashSet();

        Transfer(requestedName, groceryStoreToEdit);

        if (maybeGroceryStore.HasValue)
        {
            data.GroceryStores.Update(groceryStoreToEdit);
        }
        else
        {
            await data.GroceryStores.AddAsync(groceryStoreToEdit, cancellationToken);
        }

        await data.SaveChangesAsync(CancellationToken.None);

        relatedGroceryItemIds.UnionWith(groceryStoreToEdit.GroceryItems.Select(gi => gi.Id));

        searchIndex.EnqueueUpdate(SearchIndex.GroceryItems, relatedGroceryItemIds);

        return Ok(EntityMessage.Create($"Grocery store {(maybeGroceryStore.HasValue ? "updated" : "added")}.", groceryStoreToEdit.Id));
    }

    private static void Transfer(string formattedName, GroceryStore groceryStore)
    {
        groceryStore.Name = formattedName;
    }
}
