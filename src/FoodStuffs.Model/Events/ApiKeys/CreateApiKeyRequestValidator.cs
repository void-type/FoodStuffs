using FoodStuffs.Model.Events.ApiKeys.Models;
using VoidCore.Model.Functional;
using VoidCore.Model.RuleValidator;

namespace FoodStuffs.Model.Events.ApiKeys;

public class CreateApiKeyRequestValidator : RuleValidatorAbstract<CreateApiKeyRequest>
{
    public CreateApiKeyRequestValidator()
    {
        CreateRule(new Failure("Name is required.", "name"))
            .InvalidWhen(entity => string.IsNullOrWhiteSpace(entity.Name));

        CreateRule(new Failure("Name can't be longer than 200 characters.", "name"))
            .InvalidWhen(entity => entity.Name?.Length > 200);
    }
}
