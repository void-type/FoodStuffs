using FoodStuffs.Model.Events.Users;
using FoodStuffs.Model.Events.Users.Models;
using FoodStuffs.Web.Auth;
using Microsoft.AspNetCore.Mvc;
using VoidCore.AspNet.ClientApp;
using VoidCore.AspNet.Routing;
using VoidCore.Model.Functional;
using VoidCore.Model.Responses.Messages;

namespace FoodStuffs.Web.Controllers.Api;

/// <summary>
/// Manage the people who can sign in.
/// </summary>
[InteractiveOnly]
[Route(ApiRoutes.BasePath + "/users")]
public class UsersController : ApiControllerBase
{
    /// <summary>
    /// List all users.
    /// </summary>
    /// <param name="listHandler"></param>
    /// <param name="cancellationToken"></param>
    [HttpGet]
    [ProducesResponseType(typeof(List<ListUsersResponse>), 200)]
    public async Task<IActionResult> ListAsync(ListUsersHandler listHandler, CancellationToken cancellationToken)
    {
        return await listHandler
            .Handle(new ListUsersRequest(), cancellationToken)
            .MapAsync(HttpResponder.Respond);
    }

    /// <summary>
    /// Save a user. Will update if found, otherwise a new user will be created.
    /// </summary>
    /// <param name="saveHandler"></param>
    /// <param name="request">The user to save</param>
    /// <param name="cancellationToken"></param>
    [HttpPost]
    [ProducesResponseType(typeof(EntityMessage<int>), 200)]
    public async Task<IActionResult> SaveAsync(SaveUserHandler saveHandler, SaveUserRequest request, CancellationToken cancellationToken)
    {
        return await saveHandler
            .Handle(request, cancellationToken)
            .MapAsync(HttpResponder.Respond);
    }

    /// <summary>
    /// Delete a user. The last user can't be deleted.
    /// </summary>
    /// <param name="deleteHandler"></param>
    /// <param name="id">The ID of the user</param>
    /// <param name="cancellationToken"></param>
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(EntityMessage<int>), 200)]
    public async Task<IActionResult> DeleteAsync(DeleteUserHandler deleteHandler, int id, CancellationToken cancellationToken)
    {
        return await deleteHandler
            .Handle(new DeleteUserRequest(id), cancellationToken)
            .MapAsync(HttpResponder.Respond);
    }
}
