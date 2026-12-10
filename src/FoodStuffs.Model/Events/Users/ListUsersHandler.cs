using FoodStuffs.Model.Data;
using FoodStuffs.Model.Events.Users.Models;
using Microsoft.EntityFrameworkCore;
using VoidCore.Model.Functional;

namespace FoodStuffs.Model.Events.Users;

public class ListUsersHandler(FoodStuffsContext data) : CustomEventHandlerAbstract<ListUsersRequest, List<ListUsersResponse>>
{
    public override async Task<IResult<List<ListUsersResponse>>> Handle(ListUsersRequest request, CancellationToken cancellationToken = default)
    {
        var users = await data.AppUsers
            .TagWith(GetTag())
            .AsNoTracking()
            .OrderBy(u => u.Email)
            .Select(u => new ListUsersResponse(u.Id, u.Email, u.DisplayName, u.LastSignInOn))
            .ToListAsync(cancellationToken);

        return Ok(users);
    }
}
