using FoodStuffs.Model.Events.GroceryItems;
using FoodStuffs.Model.Events.GroceryItems.Models;
using FoodStuffs.Model.Search;
using FoodStuffs.Model.Search.GroceryItems.Models;
using Microsoft.AspNetCore.Mvc;
using VoidCore.AspNet.ClientApp;
using VoidCore.AspNet.Routing;
using VoidCore.Model.Functional;
using VoidCore.Model.Responses.Collections;
using VoidCore.Model.Responses.Messages;

namespace FoodStuffs.Web.Controllers.Api;

/// <summary>
/// Manage grocery items.
/// </summary>
[Route(ApiRoutes.BasePath + "/grocery-items")]
public class GroceryItemsController : ApiControllerBase
{
    /// <summary>
    /// Search for grocery items using the following criteria. All are optional and some have defaults.
    /// </summary>
    /// <param name="searchHandler"></param>
    /// <param name="searchText">Search text (case-insensitive)</param>
    /// <param name="storageLocations">Storage location IDs to filter on</param>
    /// <param name="matchAllStorageLocations">When true, grocery items returned will match all selected storage locations</param>
    /// <param name="groceryAisles">Grocery aisle IDs to filter on</param>
    /// <param name="groceryStores">Grocery store IDs to filter on</param>
    /// <param name="matchAllGroceryStores">When true, grocery items returned will match all selected grocery stores</param>
    /// <param name="isOutOfStock">If the grocery items are out of stock</param>
    /// <param name="isUnused">If the grocery items have no relations</param>
    /// <param name="sortBy">Field name to sort by (case-insensitive). Options are: newest, oldest, a-z, z-a, random. Default if empty is search score.</param>
    /// <param name="randomSortSeed">Give a seed for stable random sorting. By default is stable for 24 hours on the server.</param>
    /// <param name="isPagingEnabled">Set false to get all results</param>
    /// <param name="page">The page of results to retrieve</param>
    /// <param name="take">How many items in a page</param>
    /// <param name="cancellationToken"></param>
    [HttpGet]
    [ProducesResponseType(typeof(SearchGroceryItemsResponse), 200)]
    [ProducesResponseType(typeof(IItemSet<IFailure>), 400)]
    // [ApiController] infers an array as the body, so the array parameters keep [FromQuery].
    public async Task<IActionResult> SearchAsync(
        SearchGroceryItemsHandler searchHandler,
        string? searchText = null,
        [FromQuery] int[]? storageLocations = null,
        bool matchAllStorageLocations = false,
        [FromQuery] int[]? groceryAisles = null,
        [FromQuery] int[]? groceryStores = null,
        bool matchAllGroceryStores = false,
        bool? isOutOfStock = null,
        bool? isUnused = null,
        string? sortBy = null,
        string? randomSortSeed = null,
        bool isPagingEnabled = true,
        int page = 1,
        int take = 30,
        CancellationToken cancellationToken = default)
    {
        var request = new SearchGroceryItemsRequest(
            SearchText: searchText,
            StorageLocationIds: storageLocations,
            MatchAllStorageLocations: matchAllStorageLocations,
            GroceryAisleIds: groceryAisles,
            GroceryStoreIds: groceryStores,
            MatchAllGroceryStores: matchAllGroceryStores,
            IsOutOfStock: isOutOfStock,
            IsUnused: isUnused,
            SortBy: sortBy,
            RandomSortSeed: randomSortSeed,
            IsPagingEnabled: isPagingEnabled,
            Page: page,
            Take: take);

        return await searchHandler
            .Handle(request, cancellationToken)
            .MapAsync(HttpResponder.Respond);
    }

    /// <summary>
    /// Suggest grocery items based on search.
    /// </summary>
    /// <param name="suggestHandler"></param>
    /// <param name="searchText">Search text (case-insensitive)</param>
    /// <param name="isPagingEnabled">Set false to get all results</param>
    /// <param name="take">How many items in a page</param>
    /// <param name="cancellationToken"></param>
    [HttpGet("suggest")]
    [ProducesResponseType(typeof(IItemSet<SuggestGroceryItemsResultItem>), 200)]
    [ProducesResponseType(typeof(IItemSet<IFailure>), 400)]
    public async Task<IActionResult> SuggestAsync(
        SuggestGroceryItemsHandler suggestHandler,
        string? searchText = null,
        bool isPagingEnabled = true,
        int take = 8,
        CancellationToken cancellationToken = default)
    {
        var request = new SuggestGroceryItemsRequest(
            SearchText: searchText,
            IsPagingEnabled: isPagingEnabled,
            Page: 1,
            Take: take);

        return await suggestHandler
            .Handle(request, cancellationToken)
            .MapAsync(HttpResponder.Respond);
    }

    /// <summary>
    /// Get a grocery item.
    /// </summary>
    /// <param name="getHandler"></param>
    /// <param name="id">The ID of the grocery item to get</param>
    /// <param name="cancellationToken"></param>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(GetGroceryItemResponse), 200)]
    [ProducesResponseType(typeof(IItemSet<IFailure>), 400)]
    public async Task<IActionResult> GetAsync(GetGroceryItemHandler getHandler, int id, CancellationToken cancellationToken)
    {
        var request = new GetGroceryItemRequest(id);

        return await getHandler
            .Handle(request, cancellationToken)
            .MapAsync(HttpResponder.Respond);
    }

    /// <summary>
    /// Save a grocery item. Will update if found, otherwise a new item will be created.
    /// </summary>
    /// <param name="saveHandler"></param>
    /// <param name="request">The grocery item to save</param>
    /// <param name="cancellationToken"></param>
    [HttpPost]
    [ProducesResponseType(typeof(EntityMessage<int>), 200)]
    [ProducesResponseType(typeof(IItemSet<IFailure>), 400)]
    public async Task<IActionResult> SaveAsync(SaveGroceryItemHandler saveHandler, SaveGroceryItemRequest request, CancellationToken cancellationToken)
    {
        return await saveHandler
            .Handle(request, cancellationToken)
            .MapAsync(HttpResponder.Respond);
    }

    /// <summary>
    /// Update a grocery item inventory.
    /// </summary>
    /// <param name="saveHandler"></param>
    /// <param name="request">The grocery item to save</param>
    /// <param name="cancellationToken"></param>
    [HttpPost("inventory")]
    [ProducesResponseType(typeof(EntityMessage<int>), 200)]
    [ProducesResponseType(typeof(IItemSet<IFailure>), 400)]
    public async Task<IActionResult> SaveInventoryAsync(SaveGroceryItemInventoryHandler saveHandler, SaveGroceryItemInventoryRequest request, CancellationToken cancellationToken)
    {
        return await saveHandler
            .Handle(request, cancellationToken)
            .MapAsync(HttpResponder.Respond);
    }

    /// <summary>
    /// Delete a grocery item.
    /// </summary>
    /// <param name="deleteHandler"></param>
    /// <param name="id">The ID of the grocery item</param>
    /// <param name="cancellationToken"></param>
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(EntityMessage<int>), 200)]
    [ProducesResponseType(typeof(IItemSet<IFailure>), 400)]
    public async Task<IActionResult> DeleteAsync(DeleteGroceryItemHandler deleteHandler, int id, CancellationToken cancellationToken)
    {
        var request = new DeleteGroceryItemRequest(id);

        return await deleteHandler
            .Handle(request, cancellationToken)
            .MapAsync(HttpResponder.Respond);
    }

    /// <summary>
    /// Rebuild the grocery item search index.
    /// </summary>
    [HttpPost("rebuild-index")]
    [ProducesResponseType(typeof(UserMessage), 200)]
    public async Task<IActionResult> RebuildAsync(ISearchIndexService searchIndex)
    {
        // A rebuild empties the index first, so it runs to completion even if the client disconnects.
        await searchIndex.RebuildAsync(SearchIndex.GroceryItems, CancellationToken.None);

        return HttpResponder.Respond(Result.Ok(new UserMessage("Grocery item index rebuilt.")));
    }
}
