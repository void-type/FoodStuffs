using FoodStuffs.Model.Events.ApiKeys;
using FoodStuffs.Model.Events.ApiKeys.Models;
using FoodStuffs.Web.Auth;
using Microsoft.AspNetCore.Mvc;
using VoidCore.AspNet.ClientApp;
using VoidCore.AspNet.Routing;
using VoidCore.Model.Functional;
using VoidCore.Model.Responses.Messages;

namespace FoodStuffs.Web.Controllers.Api;

/// <summary>
/// Manage the API keys that let scripts and integrations call the API. Send a key in the X-Api-Key header.
/// </summary>
[InteractiveOnly]
[Route(ApiRoutes.BasePath + "/api-keys")]
public class ApiKeysController : ApiControllerBase
{
    /// <summary>
    /// List all API keys. The keys themselves can't be retrieved, only their names and prefixes.
    /// </summary>
    /// <param name="listHandler"></param>
    /// <param name="cancellationToken"></param>
    [HttpGet]
    [ProducesResponseType(typeof(List<ListApiKeysResponse>), 200)]
    public async Task<IActionResult> ListAsync(ListApiKeysHandler listHandler, CancellationToken cancellationToken)
    {
        return await listHandler
            .Handle(new ListApiKeysRequest(), cancellationToken)
            .MapAsync(HttpResponder.Respond);
    }

    /// <summary>
    /// Create an API key. The response has the only copy of the key.
    /// </summary>
    /// <param name="createHandler"></param>
    /// <param name="request">The name of the key</param>
    /// <param name="cancellationToken"></param>
    [HttpPost]
    [ProducesResponseType(typeof(CreateApiKeyResponse), 200)]
    public async Task<IActionResult> CreateAsync(CreateApiKeyHandler createHandler, CreateApiKeyRequest request, CancellationToken cancellationToken)
    {
        return await createHandler
            .Handle(request, cancellationToken)
            .MapAsync(HttpResponder.Respond);
    }

    /// <summary>
    /// Delete an API key. Callers using it stop working immediately.
    /// </summary>
    /// <param name="deleteHandler"></param>
    /// <param name="id">The ID of the API key</param>
    /// <param name="cancellationToken"></param>
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(EntityMessage<int>), 200)]
    public async Task<IActionResult> DeleteAsync(DeleteApiKeyHandler deleteHandler, int id, CancellationToken cancellationToken)
    {
        return await deleteHandler
            .Handle(new DeleteApiKeyRequest(id), cancellationToken)
            .MapAsync(HttpResponder.Respond);
    }
}
