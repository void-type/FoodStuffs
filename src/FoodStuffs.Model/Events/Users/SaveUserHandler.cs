using FoodStuffs.Model.Auth;
using FoodStuffs.Model.Data;
using FoodStuffs.Model.Data.Models;
using FoodStuffs.Model.Events.Users.Models;
using Microsoft.EntityFrameworkCore;
using VoidCore.Model.Functional;
using VoidCore.Model.Responses.Messages;
using VoidCore.Model.RuleValidator;

namespace FoodStuffs.Model.Events.Users;

public class SaveUserHandler(FoodStuffsContext data, SaveUserRequestValidator validator, BootstrapUsers bootstrapUsers) : CustomEventHandlerAbstract<SaveUserRequest, EntityMessage<int>>
{
    public override async Task<IResult<EntityMessage<int>>> Handle(SaveUserRequest request, CancellationToken cancellationToken = default)
    {
        return await request
            .Validate(validator)
            .ThenAsync(async request => await SaveAsync(request, cancellationToken));
    }

    private async Task<IResult<EntityMessage<int>>> SaveAsync(SaveUserRequest request, CancellationToken cancellationToken)
    {
        var email = AuthEmail.Normalize(request.Email);

        var isEmailTaken = await data.AppUsers
            .TagWith(GetTag())
            .AnyAsync(u => u.Email == email && u.Id != request.Id, cancellationToken);

        if (isEmailTaken)
        {
            return Fail(new Failure("Email already exists.", "email"));
        }

        var isNew = request.Id < 1;
        AppUser user;

        if (isNew)
        {
            user = new AppUser();
            data.AppUsers.Add(user);
        }
        else
        {
            var existing = await data.AppUsers
                .TagWith(GetTag())
                .FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken);

            if (existing is null)
            {
                return Fail(new UserNotFoundFailure());
            }

            user = existing;

            // A different email is a different person, so the provider identity they were bound to no longer applies.
            if (!string.Equals(user.Email, email, StringComparison.Ordinal))
            {
                if (bootstrapUsers.Contains(user.Email))
                {
                    return Fail(new Failure($"{user.Email} can't be changed because it's in the Authentication:BootstrapEmails setting. Remove it there and restart the app first.", "email"));
                }

                user.ExternalIssuer = null;
                user.ExternalSubject = null;
                user.DisplayName = null;
            }
        }

        user.Email = email;

        await data.SaveChangesAsync(CancellationToken.None);

        return Ok(EntityMessage.Create($"User {(isNew ? "added" : "updated")}.", user.Id));
    }
}
