using VoidCore.Model.Functional;

namespace FoodStuffs.Model.Events;

public class ApiKeyNotFoundFailure : Failure
{
    public ApiKeyNotFoundFailure()
        : base(errorMessage: "API key not found.", uiHandle: "ApiKeyId")
    {
    }
}
