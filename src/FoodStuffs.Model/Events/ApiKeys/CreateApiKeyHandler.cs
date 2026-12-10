using FoodStuffs.Model.Auth;
using FoodStuffs.Model.Data;
using FoodStuffs.Model.Data.Models;
using FoodStuffs.Model.Events.ApiKeys.Models;
using Microsoft.EntityFrameworkCore;
using VoidCore.Model.Functional;
using VoidCore.Model.RuleValidator;

namespace FoodStuffs.Model.Events.ApiKeys;

public class CreateApiKeyHandler(FoodStuffsContext data, CreateApiKeyRequestValidator validator) : CustomEventHandlerAbstract<CreateApiKeyRequest, CreateApiKeyResponse>
{
    public override async Task<IResult<CreateApiKeyResponse>> Handle(CreateApiKeyRequest request, CancellationToken cancellationToken = default)
    {
        return await request
            .Validate(validator)
            .ThenAsync(async request => await CreateAsync(request, cancellationToken));
    }

    private async Task<IResult<CreateApiKeyResponse>> CreateAsync(CreateApiKeyRequest request, CancellationToken cancellationToken)
    {
        var name = request.Name.Trim();

        if (await data.ApiKeys.TagWith(GetTag()).AnyAsync(k => k.Name == name, cancellationToken))
        {
            return Fail(new Failure("API key name already exists.", "name"));
        }

        var generated = ApiKeyGenerator.Generate();

        var apiKey = new ApiKey
        {
            Name = name,
            KeyHash = generated.Hash,
            KeyPrefix = generated.Prefix,
        };

        data.ApiKeys.Add(apiKey);

        await data.SaveChangesAsync(CancellationToken.None);

        return Ok(new CreateApiKeyResponse(apiKey.Id, "API key created. Copy it now because it can't be shown again.", generated.Key));
    }
}
