using FoodStuffs.Model.Events.Images;
using FoodStuffs.Model.Events.Images.Models;
using Microsoft.AspNetCore.Mvc;
using VoidCore.AspNet.ClientApp;
using VoidCore.AspNet.Routing;
using VoidCore.Model.Functional;
using VoidCore.Model.Guards;
using VoidCore.Model.Responses.Messages;

namespace FoodStuffs.Web.Controllers.Api;

/// <summary>
/// Manage recipe and grocery item images.
/// </summary>
[Route(ApiRoutes.BasePath + "/images")]
public class ImagesController : ApiControllerBase
{
    /// <summary>
    /// Get an image.
    /// </summary>
    /// <param name="getHandler"></param>
    /// <param name="name">The name of the image to download</param>
    /// <param name="cancellationToken"></param>
    [HttpGet("{name}")]
    [ProducesResponseType(typeof(FileContentResult), 200)]
    public async Task<IActionResult> GetAsync(GetImageHandler getHandler, string name, CancellationToken cancellationToken)
    {
        var request = new GetImageRequest(name);

        return await getHandler
            .Handle(request, cancellationToken)
            // Image file names are unique (GUID-based) and are never modified in place, so successful responses can be cached
            // indefinitely. They are private because the images are only for signed-in users, and a shared cache would serve a
            // stored copy without checking.
            .TeeOnSuccessAsync(() => Response.Headers.CacheControl = "private, max-age=31536000, immutable")
            .MapAsync(HttpResponder.RespondWithInlineFile);
    }

    /// <summary>
    /// Upload an image using a multi-part form file. Provide either a recipe ID or a grocery item ID.
    /// </summary>
    /// <param name="saveHandler"></param>
    /// <param name="recipeId">The ID of the recipe the image belongs to</param>
    /// <param name="groceryItemId">The ID of the grocery item the image belongs to</param>
    /// <param name="file">The file to upload</param>
    /// <param name="cancellationToken"></param>
    [HttpPost]
    [ProducesResponseType(typeof(EntityMessage<string>), 200)]
    public async Task<IActionResult> UploadAsync(SaveImageHandler saveHandler, int? recipeId, int? groceryItemId, IFormFile file, CancellationToken cancellationToken)
    {
        await using var fileStream = file
            .EnsureNotNull()
            .OpenReadStream();

        var request = new SaveImageRequest(recipeId, groceryItemId, fileStream);

        return await saveHandler
            .Handle(request, cancellationToken)
            .MapAsync(HttpResponder.Respond);
    }

    /// <summary>
    /// Delete an image.
    /// </summary>
    /// <param name="deleteHandler"></param>
    /// <param name="name">The name of the image to delete</param>
    /// <param name="cancellationToken"></param>
    [HttpDelete("{name}")]
    [ProducesResponseType(typeof(EntityMessage<string>), 200)]
    public async Task<IActionResult> DeleteAsync(DeleteImageHandler deleteHandler, string name, CancellationToken cancellationToken)
    {
        var request = new DeleteImageRequest(name);

        return await deleteHandler
            .Handle(request, cancellationToken)
            .MapAsync(HttpResponder.Respond);
    }

    /// <summary>
    /// Pin an image. This image will be the default image for its recipe or grocery item.
    /// </summary>
    /// <param name="pinHandler"></param>
    /// <param name="name">The name of the image to pin</param>
    /// <param name="cancellationToken"></param>
    [HttpPost("pin/{name}")]
    [ProducesResponseType(typeof(EntityMessage<string>), 200)]
    public async Task<IActionResult> PinAsync(PinImageHandler pinHandler, string name, CancellationToken cancellationToken)
    {
        var request = new PinImageRequest(name);

        return await pinHandler
            .Handle(request, cancellationToken)
            .MapAsync(HttpResponder.Respond);
    }
}
