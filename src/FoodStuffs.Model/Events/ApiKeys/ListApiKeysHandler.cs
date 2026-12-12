using FoodStuffs.Model.Data;
using FoodStuffs.Model.Events.ApiKeys.Models;
using Microsoft.EntityFrameworkCore;
using VoidCore.Model.Functional;

namespace FoodStuffs.Model.Events.ApiKeys;

public class ListApiKeysHandler(FoodStuffsContext data) : CustomEventHandlerAbstract<ListApiKeysRequest, List<ListApiKeysResponse>>
{
    public override async Task<IResult<List<ListApiKeysResponse>>> Handle(ListApiKeysRequest request, CancellationToken cancellationToken = default)
    {
        var keys = await data.ApiKeys
            .TagWith(GetTag())
            .AsNoTracking()
            .OrderBy(k => k.Name)
            .Select(k => new ListApiKeysResponse(k.Id, k.Name, k.KeyPrefix, k.CreatedBy, k.CreatedOn, k.LastUsedOn))
            .ToListAsync(cancellationToken);

        return Ok(keys);
    }
}
