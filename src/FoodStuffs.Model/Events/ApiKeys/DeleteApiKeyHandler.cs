using FoodStuffs.Model.Data;
using FoodStuffs.Model.Events.ApiKeys.Models;
using Microsoft.EntityFrameworkCore;
using VoidCore.Model.Functional;
using VoidCore.Model.Responses.Messages;

namespace FoodStuffs.Model.Events.ApiKeys;

public class DeleteApiKeyHandler(FoodStuffsContext data) : CustomEventHandlerAbstract<DeleteApiKeyRequest, EntityMessage<int>>
{
    public override async Task<IResult<EntityMessage<int>>> Handle(DeleteApiKeyRequest request, CancellationToken cancellationToken = default)
    {
        var apiKey = await data.ApiKeys
            .TagWith(GetTag())
            .FirstOrDefaultAsync(k => k.Id == request.Id, cancellationToken);

        if (apiKey is null)
        {
            return Fail(new ApiKeyNotFoundFailure());
        }

        data.ApiKeys.Remove(apiKey);

        await data.SaveChangesAsync(CancellationToken.None);

        return Ok(EntityMessage.Create("API key deleted.", apiKey.Id));
    }
}
