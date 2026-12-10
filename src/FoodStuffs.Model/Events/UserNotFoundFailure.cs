using VoidCore.Model.Functional;

namespace FoodStuffs.Model.Events;

public class UserNotFoundFailure : Failure
{
    public UserNotFoundFailure()
        : base(errorMessage: "User not found.", uiHandle: "UserId")
    {
    }
}
