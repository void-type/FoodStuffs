using FoodStuffs.Model.Events;
using FoodStuffs.Model.Events.MealPlans;
using FoodStuffs.Model.Events.MealPlans.Models;
using Microsoft.AspNetCore.Mvc;
using VoidCore.AspNet.ClientApp;
using VoidCore.AspNet.Routing;
using VoidCore.Model.Functional;
using VoidCore.Model.Responses.Collections;
using VoidCore.Model.Responses.Messages;

namespace FoodStuffs.Web.Controllers.Api;

/// <summary>
/// Manage meal plans.
/// </summary>
[Route(ApiRoutes.BasePath + "/meal-plans")]
public class MealPlansController : ApiControllerBase
{
    /// <summary>
    /// List meal plans. All parameters are optional and some have defaults.
    /// </summary>
    /// <param name="listHandler"></param>
    /// <param name="isPagingEnabled">Set false to get all results</param>
    /// <param name="page">The page of results to retrieve</param>
    /// <param name="take">How many items in a page</param>
    /// <param name="cancellationToken"></param>
    [HttpGet]
    [ProducesResponseType(typeof(IItemSet<ListMealPlansResponse>), 200)]
    [ProducesResponseType(typeof(IItemSet<IFailure>), 400)]
    public async Task<IActionResult> ListAsync(ListMealPlansHandler listHandler, bool isPagingEnabled = true, int page = 1, int take = 30, CancellationToken cancellationToken = default)
    {
        var request = new ListMealPlansRequest(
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
    /// Get a meal plan.
    /// </summary>
    /// <param name="getHandler"></param>
    /// <param name="id">The ID of the meal plan to get</param>
    /// <param name="cancellationToken"></param>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(GetMealPlanResponse), 200)]
    [ProducesResponseType(typeof(IItemSet<IFailure>), 400)]
    public async Task<IActionResult> GetAsync(GetMealPlanHandler getHandler, int id, CancellationToken cancellationToken)
    {
        var request = new GetMealPlanRequest(id);

        return await getHandler
            .Handle(request, cancellationToken)
            .MapAsync(HttpResponder.Respond);
    }

    /// <summary>
    /// Save a meal plan. Will update if found, otherwise a new meal plan will be created.
    /// </summary>
    /// <param name="saveHandler"></param>
    /// <param name="request">The meal plan to save</param>
    /// <param name="cancellationToken"></param>
    [HttpPost]
    [ProducesResponseType(typeof(EntityMessage<int>), 200)]
    [ProducesResponseType(typeof(IItemSet<IFailure>), 400)]
    public async Task<IActionResult> SaveAsync(SaveMealPlanHandler saveHandler, SaveMealPlanRequest request, CancellationToken cancellationToken)
    {
        return await saveHandler
            .Handle(request, cancellationToken)
            .MapAsync(HttpResponder.Respond);
    }

    /// <summary>
    /// Add a recipe to a meal plan.
    /// </summary>
    /// <param name="addRecipeHandler"></param>
    /// <param name="id">The ID of the meal plan</param>
    /// <param name="recipeId">The ID of the recipe to add</param>
    /// <param name="cancellationToken"></param>
    [HttpPost("{id}/add-recipe/{recipeId}")]
    [ProducesResponseType(typeof(EntityResponse<GetMealPlanResponse>), 200)]
    [ProducesResponseType(typeof(IItemSet<IFailure>), 400)]
    public async Task<IActionResult> AddRecipeAsync(AddMealPlanRecipeHandler addRecipeHandler, int id, int recipeId, CancellationToken cancellationToken)
    {
        var request = new AddMealPlanRecipeRequest(id, recipeId);

        return await addRecipeHandler
            .Handle(request, cancellationToken)
            .MapAsync(HttpResponder.Respond);
    }

    /// <summary>
    /// Remove a recipe from a meal plan.
    /// </summary>
    /// <param name="removeRecipeHandler"></param>
    /// <param name="id">The ID of the meal plan</param>
    /// <param name="recipeId">The ID of the recipe to remove</param>
    /// <param name="cancellationToken"></param>
    [HttpPost("{id}/remove-recipe/{recipeId}")]
    [ProducesResponseType(typeof(EntityResponse<GetMealPlanResponse>), 200)]
    [ProducesResponseType(typeof(IItemSet<IFailure>), 400)]
    public async Task<IActionResult> RemoveRecipeAsync(RemoveMealPlanRecipeHandler removeRecipeHandler, int id, int recipeId, CancellationToken cancellationToken)
    {
        var request = new RemoveMealPlanRecipeRequest(id, recipeId);

        return await removeRecipeHandler
            .Handle(request, cancellationToken)
            .MapAsync(HttpResponder.Respond);
    }

    /// <summary>
    /// Delete a meal plan.
    /// </summary>
    /// <param name="deleteHandler"></param>
    /// <param name="id">The ID of the meal plan</param>
    /// <param name="cancellationToken"></param>
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(EntityMessage<int>), 200)]
    [ProducesResponseType(typeof(IItemSet<IFailure>), 400)]
    public async Task<IActionResult> DeleteAsync(DeleteMealPlanHandler deleteHandler, int id, CancellationToken cancellationToken)
    {
        var request = new DeleteMealPlanRequest(id);

        return await deleteHandler
            .Handle(request, cancellationToken)
            .MapAsync(HttpResponder.Respond);
    }
}
