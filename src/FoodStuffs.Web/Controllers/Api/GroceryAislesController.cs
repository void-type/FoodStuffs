using FoodStuffs.Model.Events.GroceryAisles;
using FoodStuffs.Model.Events.GroceryAisles.Models;
using Microsoft.AspNetCore.Mvc;
using VoidCore.AspNet.ClientApp;
using VoidCore.AspNet.Routing;
using VoidCore.Model.Functional;
using VoidCore.Model.Responses.Collections;
using VoidCore.Model.Responses.Messages;

namespace FoodStuffs.Web.Controllers.Api;

/// <summary>
/// Manage grocery aisles.
/// </summary>
[Route(ApiRoutes.BasePath + "/grocery-aisles")]
public class GroceryAislesController : ApiControllerBase
{
    /// <summary>
    /// List grocery aisles. All parameters are optional and some have defaults.
    /// </summary>
    /// <param name="listHandler"></param>
    /// <param name="name">Name contains (case-insensitive)</param>
    /// <param name="isUnused">Specify to show items that have relations or no relations</param>
    /// <param name="sortBy">Column to sort by (case-insensitive). Options are: name, order, groceryItemCount. Default if empty is order.</param>
    /// <param name="sortDescending">Sort descending instead of ascending</param>
    /// <param name="isPagingEnabled">Set false to get all results</param>
    /// <param name="page">The page of results to retrieve</param>
    /// <param name="take">How many items in a page</param>
    /// <param name="cancellationToken"></param>
    [HttpGet]
    [ProducesResponseType(typeof(IItemSet<ListGroceryAislesResponse>), 200)]
    [ProducesResponseType(typeof(IItemSet<IFailure>), 400)]
    public async Task<IActionResult> ListAsync(ListGroceryAislesHandler listHandler, string? name = null, bool? isUnused = null, string? sortBy = null, bool sortDescending = false, bool isPagingEnabled = true, int page = 1, int take = 30, CancellationToken cancellationToken = default)
    {
        var request = new ListGroceryAislesRequest(
            NameSearch: name,
            IsUnused: isUnused,
            SortBy: sortBy,
            SortDescending: sortDescending,
            IsPagingEnabled: isPagingEnabled,
            Page: page,
            Take: take);

        // Cancel long-running queries
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken)
            .Tee(c => c.CancelAfter(5000));

        return await listHandler
            .Handle(request, cts.Token)
            .MapAsync(HttpResponder.Respond);
    }

    /// <summary>
    /// Get a grocery aisle.
    /// </summary>
    /// <param name="getHandler"></param>
    /// <param name="id">The ID of the grocery aisle to get</param>
    /// <param name="cancellationToken"></param>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(GetGroceryAisleResponse), 200)]
    [ProducesResponseType(typeof(IItemSet<IFailure>), 400)]
    public async Task<IActionResult> GetAsync(GetGroceryAisleHandler getHandler, int id, CancellationToken cancellationToken)
    {
        var request = new GetGroceryAisleRequest(id);

        return await getHandler
            .Handle(request, cancellationToken)
            .MapAsync(HttpResponder.Respond);
    }

    /// <summary>
    /// Save a grocery aisle. Will update if found, otherwise a new item will be created.
    /// </summary>
    /// <param name="saveHandler"></param>
    /// <param name="request">The grocery aisle to save</param>
    /// <param name="cancellationToken"></param>
    [HttpPost]
    [ProducesResponseType(typeof(EntityMessage<int>), 200)]
    [ProducesResponseType(typeof(IItemSet<IFailure>), 400)]
    public async Task<IActionResult> SaveAsync(SaveGroceryAisleHandler saveHandler, SaveGroceryAisleRequest request, CancellationToken cancellationToken)
    {
        return await saveHandler
            .Handle(request, cancellationToken)
            .MapAsync(HttpResponder.Respond);
    }

    /// <summary>
    /// Delete a grocery aisle.
    /// </summary>
    /// <param name="deleteHandler"></param>
    /// <param name="id">The ID of the grocery aisle</param>
    /// <param name="cancellationToken"></param>
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(EntityMessage<int>), 200)]
    [ProducesResponseType(typeof(IItemSet<IFailure>), 400)]
    public async Task<IActionResult> DeleteAsync(DeleteGroceryAisleHandler deleteHandler, int id, CancellationToken cancellationToken)
    {
        var request = new DeleteGroceryAisleRequest(id);

        return await deleteHandler
            .Handle(request, cancellationToken)
            .MapAsync(HttpResponder.Respond);
    }
}
