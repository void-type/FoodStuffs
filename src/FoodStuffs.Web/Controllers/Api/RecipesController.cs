using FoodStuffs.Model.Events;
using FoodStuffs.Model.Events.Recipes;
using FoodStuffs.Model.Events.Recipes.Models;
using FoodStuffs.Model.Search;
using FoodStuffs.Model.Search.Recipes.Models;
using Microsoft.AspNetCore.Mvc;
using VoidCore.AspNet.ClientApp;
using VoidCore.AspNet.Routing;
using VoidCore.Model.Functional;
using VoidCore.Model.Responses.Collections;
using VoidCore.Model.Responses.Messages;

namespace FoodStuffs.Web.Controllers.Api;

/// <summary>
/// Manage recipes.
/// </summary>
[Route(ApiRoutes.BasePath + "/recipes")]
public class RecipesController : ApiControllerBase
{
    /// <summary>
    /// Search for recipes using the following criteria. All are optional and some have defaults.
    /// </summary>
    /// <param name="searchHandler"></param>
    /// <param name="searchText">Search text (case-insensitive)</param>
    /// <param name="categories">Category IDs to filter on</param>
    /// <param name="matchAllCategories">When true, recipes returned will match all selected categories</param>
    /// <param name="groceryItemIds">Grocery item IDs to filter on</param>
    /// <param name="matchAllGroceryItems">When true, recipes returned will match all selected grocery items</param>
    /// <param name="isForMealPlanning">If the recipes should be enabled for meal planning</param>
    /// <param name="sortBy">Field name to sort by (case-insensitive). Options are: newest, oldest, a-z, z-a, random. Default if empty is search score.</param>
    /// <param name="randomSortSeed">Give a seed for stable random sorting. By default is stable for 24 hours on the server.</param>
    /// <param name="isPagingEnabled">Set false to get all results</param>
    /// <param name="page">The page of results to retrieve</param>
    /// <param name="take">How many items in a page</param>
    /// <param name="cancellationToken"></param>
    [HttpGet]
    [ProducesResponseType(typeof(SearchRecipesResponse), 200)]
    [ProducesResponseType(typeof(IItemSet<IFailure>), 400)]
    // [ApiController] infers an array as the body, so the array parameters keep [FromQuery].
    public async Task<IActionResult> SearchAsync(
        SearchRecipesHandler searchHandler,
        string? searchText = null,
        [FromQuery] int[]? categories = null,
        bool matchAllCategories = false,
        [FromQuery] int[]? groceryItemIds = null,
        bool matchAllGroceryItems = false,
        bool? isForMealPlanning = null,
        string? sortBy = null,
        string? randomSortSeed = null,
        bool isPagingEnabled = true,
        int page = 1,
        int take = 30,
        CancellationToken cancellationToken = default)
    {
        var request = new SearchRecipesRequest(
            SearchText: searchText,
            CategoryIds: categories,
            MatchAllCategories: matchAllCategories,
            GroceryItemIds: groceryItemIds,
            MatchAllGroceryItems: matchAllGroceryItems,
            IsForMealPlanning: isForMealPlanning,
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
    /// Suggest recipes based on search.
    /// </summary>
    /// <param name="suggestHandler"></param>
    /// <param name="searchText">Search text (case-insensitive)</param>
    /// <param name="isPagingEnabled">Set false to get all results</param>
    /// <param name="take">How many items in a page</param>
    /// <param name="cancellationToken"></param>
    [HttpGet("suggest")]
    [ProducesResponseType(typeof(IItemSet<SuggestRecipesResultItem>), 200)]
    [ProducesResponseType(typeof(IItemSet<IFailure>), 400)]
    public async Task<IActionResult> SuggestAsync(
        SuggestRecipesHandler suggestHandler,
        string? searchText = null,
        bool isPagingEnabled = true,
        int take = 8,
        CancellationToken cancellationToken = default)
    {
        var request = new SuggestRecipesRequest(
            SearchText: searchText,
            IsPagingEnabled: isPagingEnabled,
            Page: 1,
            Take: take);

        return await suggestHandler
            .Handle(request, cancellationToken)
            .MapAsync(HttpResponder.Respond);
    }

    /// <summary>
    /// Get a recipe.
    /// </summary>
    /// <param name="getHandler"></param>
    /// <param name="id">The ID of the recipe to get</param>
    /// <param name="cancellationToken"></param>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(GetRecipeResponse), 200)]
    [ProducesResponseType(typeof(IItemSet<IFailure>), 400)]
    public async Task<IActionResult> GetAsync(GetRecipeHandler getHandler, int id, CancellationToken cancellationToken)
    {
        var request = new GetRecipeRequest(id);

        return await getHandler
            .Handle(request, cancellationToken)
            .MapAsync(HttpResponder.Respond);
    }

    /// <summary>
    /// Save a recipe. Will update if found, otherwise a new recipe will be created.
    /// </summary>
    /// <param name="saveHandler"></param>
    /// <param name="request">The recipe to save</param>
    /// <param name="cancellationToken"></param>
    [HttpPost]
    [ProducesResponseType(typeof(EntityResponse<GetRecipeResponse>), 200)]
    [ProducesResponseType(typeof(IItemSet<IFailure>), 400)]
    public async Task<IActionResult> SaveAsync(SaveRecipeHandler saveHandler, SaveRecipeRequest request, CancellationToken cancellationToken)
    {
        return await saveHandler
            .Handle(request, cancellationToken)
            .MapAsync(HttpResponder.Respond);
    }

    /// <summary>
    /// Delete a recipe by moving it to the recycle bin.
    /// </summary>
    /// <param name="deleteHandler"></param>
    /// <param name="id">The ID of the recipe</param>
    /// <param name="cancellationToken"></param>
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(EntityMessage<int>), 200)]
    [ProducesResponseType(typeof(IItemSet<IFailure>), 400)]
    public async Task<IActionResult> DeleteAsync(DeleteRecipeHandler deleteHandler, int id, CancellationToken cancellationToken)
    {
        var request = new DeleteRecipeRequest(id);

        return await deleteHandler
            .Handle(request, cancellationToken)
            .MapAsync(HttpResponder.Respond);
    }

    /// <summary>
    /// List the recipes in the recycle bin, most recently deleted first.
    /// </summary>
    /// <param name="listHandler"></param>
    /// <param name="isPagingEnabled">Set false to get all results</param>
    /// <param name="page">The page of results to retrieve</param>
    /// <param name="take">How many items in a page</param>
    /// <param name="cancellationToken"></param>
    [HttpGet("deleted")]
    [ProducesResponseType(typeof(ListDeletedRecipesResponse), 200)]
    [ProducesResponseType(typeof(IItemSet<IFailure>), 400)]
    public async Task<IActionResult> ListDeletedAsync(ListDeletedRecipesHandler listHandler, bool isPagingEnabled = true, int page = 1, int take = 30, CancellationToken cancellationToken = default)
    {
        var request = new ListDeletedRecipesRequest(
            IsPagingEnabled: isPagingEnabled,
            Page: page,
            Take: take);

        return await listHandler
            .Handle(request, cancellationToken)
            .MapAsync(HttpResponder.Respond);
    }

    /// <summary>
    /// Permanently delete every recipe in the recycle bin.
    /// </summary>
    /// <param name="emptyHandler"></param>
    /// <param name="cancellationToken"></param>
    [HttpDelete("deleted")]
    [ProducesResponseType(typeof(UserMessage), 200)]
    [ProducesResponseType(typeof(IItemSet<IFailure>), 400)]
    public async Task<IActionResult> EmptyRecycleBinAsync(EmptyRecycleBinHandler emptyHandler, CancellationToken cancellationToken)
    {
        return await emptyHandler
            .Handle(new EmptyRecycleBinRequest(), cancellationToken)
            .MapAsync(HttpResponder.Respond);
    }

    /// <summary>
    /// Restore a recipe from the recycle bin.
    /// </summary>
    /// <param name="restoreHandler"></param>
    /// <param name="id">The ID of the recipe</param>
    /// <param name="cancellationToken"></param>
    [HttpPost("{id}/restore")]
    [ProducesResponseType(typeof(EntityMessage<int>), 200)]
    [ProducesResponseType(typeof(IItemSet<IFailure>), 400)]
    public async Task<IActionResult> RestoreAsync(RestoreRecipeHandler restoreHandler, int id, CancellationToken cancellationToken)
    {
        var request = new RestoreRecipeRequest(id);

        return await restoreHandler
            .Handle(request, cancellationToken)
            .MapAsync(HttpResponder.Respond);
    }

    /// <summary>
    /// Permanently delete a recipe that is in the recycle bin.
    /// </summary>
    /// <param name="deleteHandler"></param>
    /// <param name="id">The ID of the recipe</param>
    /// <param name="cancellationToken"></param>
    [HttpDelete("{id}/permanent")]
    [ProducesResponseType(typeof(EntityMessage<int>), 200)]
    [ProducesResponseType(typeof(IItemSet<IFailure>), 400)]
    public async Task<IActionResult> PermanentlyDeleteAsync(PermanentlyDeleteRecipeHandler deleteHandler, int id, CancellationToken cancellationToken)
    {
        var request = new PermanentlyDeleteRecipeRequest(id);

        return await deleteHandler
            .Handle(request, cancellationToken)
            .MapAsync(HttpResponder.Respond);
    }

    /// <summary>
    /// Rebuild the recipe search index.
    /// </summary>
    [HttpPost("rebuild-index")]
    [ProducesResponseType(typeof(UserMessage), 200)]
    public async Task<IActionResult> RebuildAsync(ISearchIndexService searchIndex)
    {
        // A rebuild empties the index first, so it runs to completion even if the client disconnects.
        await searchIndex.RebuildAsync(SearchIndex.Recipes, CancellationToken.None);

        return HttpResponder.Respond(Result.Ok(new UserMessage("Recipe index rebuilt.")));
    }
}
