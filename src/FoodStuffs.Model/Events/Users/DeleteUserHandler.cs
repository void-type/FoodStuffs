using FoodStuffs.Model.Data;
using FoodStuffs.Model.Events.Users.Models;
using Microsoft.EntityFrameworkCore;
using VoidCore.Model.Functional;
using VoidCore.Model.Responses.Messages;

namespace FoodStuffs.Model.Events.Users;

public class DeleteUserHandler(FoodStuffsContext data) : CustomEventHandlerAbstract<DeleteUserRequest, EntityMessage<int>>
{
    public override async Task<IResult<EntityMessage<int>>> Handle(DeleteUserRequest request, CancellationToken cancellationToken = default)
    {
        var user = await data.AppUsers
            .TagWith(GetTag())
            .FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken);

        if (user is null)
        {
            return Fail(new UserNotFoundFailure());
        }

        if (!await data.AppUsers.AnyAsync(u => u.Id != user.Id, cancellationToken))
        {
            return Fail(new Failure("The last user can't be deleted because nobody could sign in.", "UserId"));
        }

        data.AppUsers.Remove(user);

        await data.SaveChangesAsync(CancellationToken.None);

        return Ok(EntityMessage.Create("User deleted.", user.Id));
    }
}
