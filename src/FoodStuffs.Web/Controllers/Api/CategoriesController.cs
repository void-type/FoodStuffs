using FoodStuffs.Model.Events.Categories;
using FoodStuffs.Model.Events.Categories.Models;
using Microsoft.AspNetCore.Mvc;
using VoidCore.AspNet.ClientApp;
using VoidCore.AspNet.Routing;
using VoidCore.Model.Functional;
using VoidCore.Model.Responses.Collections;
using VoidCore.Model.Responses.Messages;

namespace FoodStuffs.Web.Controllers.Api;

/// <summary>
/// Manage categories.
/// </summary>
[Route(ApiRoutes.BasePath + "/categories")]
public class CategoriesController : ApiControllerBase
{
    /// <summary>
    /// List categories. All parameters are optional and some have defaults.
    /// </summary>
    /// <param name="listHandler"></param>
    /// <param name="name">Name contains (case-insensitive)</param>
    /// <param name="isUnused">Specify to show items that have relations or no relations</param>
    /// <param name="sortBy">Column to sort by (case-insensitive). Options are: name, showOnCards, recipeCount. Default if empty is name.</param>
    /// <param name="sortDescending">Sort descending instead of ascending</param>
    /// <param name="isPagingEnabled">Set false to get all results</param>
    /// <param name="page">The page of results to retrieve</param>
    /// <param name="take">How many items in a page</param>
    /// <param name="cancellationToken"></param>
    [HttpGet]
    [ProducesResponseType(typeof(IItemSet<ListCategoriesResponse>), 200)]
    [ProducesResponseType(typeof(IItemSet<IFailure>), 400)]
    public async Task<IActionResult> ListAsync(ListCategoriesHandler listHandler, string? name = null, bool? isUnused = null, string? sortBy = null, bool sortDescending = false, bool isPagingEnabled = true, int page = 1, int take = 30, CancellationToken cancellationToken = default)
    {
        var request = new ListCategoriesRequest(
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
    /// Get a category.
    /// </summary>
    /// <param name="getHandler"></param>
    /// <param name="id">The ID of the category to get</param>
    /// <param name="cancellationToken"></param>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(GetCategoryResponse), 200)]
    [ProducesResponseType(typeof(IItemSet<IFailure>), 400)]
    public async Task<IActionResult> GetAsync(GetCategoryHandler getHandler, int id, CancellationToken cancellationToken)
    {
        var request = new GetCategoryRequest(id);

        return await getHandler
            .Handle(request, cancellationToken)
            .MapAsync(HttpResponder.Respond);
    }

    /// <summary>
    /// Save a category. Will update if found, otherwise a new item will be created.
    /// </summary>
    /// <param name="saveHandler"></param>
    /// <param name="request">The category to save</param>
    /// <param name="cancellationToken"></param>
    [HttpPost]
    [ProducesResponseType(typeof(EntityMessage<int>), 200)]
    [ProducesResponseType(typeof(IItemSet<IFailure>), 400)]
    public async Task<IActionResult> SaveAsync(SaveCategoryHandler saveHandler, SaveCategoryRequest request, CancellationToken cancellationToken)
    {
        return await saveHandler
            .Handle(request, cancellationToken)
            .MapAsync(HttpResponder.Respond);
    }

    /// <summary>
    /// Delete a category.
    /// </summary>
    /// <param name="deleteHandler"></param>
    /// <param name="id">The ID of the category</param>
    /// <param name="cancellationToken"></param>
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(EntityMessage<int>), 200)]
    [ProducesResponseType(typeof(IItemSet<IFailure>), 400)]
    public async Task<IActionResult> DeleteAsync(DeleteCategoryHandler deleteHandler, int id, CancellationToken cancellationToken)
    {
        var request = new DeleteCategoryRequest(id);

        return await deleteHandler
            .Handle(request, cancellationToken)
            .MapAsync(HttpResponder.Respond);
    }

    /// <summary>
    /// Add category to all recipes.
    /// </summary>
    /// <param name="saveHandler"></param>
    /// <param name="request">The category to save</param>
    /// <param name="cancellationToken"></param>
    [HttpPost("add-to-all-recipes")]
    [ProducesResponseType(typeof(EntityMessage<int>), 200)]
    [ProducesResponseType(typeof(IItemSet<IFailure>), 400)]
    public async Task<IActionResult> AddToAllRecipesAsync(AddCategoryToAllRecipesHandler saveHandler, AddCategoryToAllRecipesRequest request, CancellationToken cancellationToken)
    {
        return await saveHandler
            .Handle(request, cancellationToken)
            .MapAsync(HttpResponder.Respond);
    }
}
