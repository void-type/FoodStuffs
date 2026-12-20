using FoodStuffs.Model.Auth;
using FoodStuffs.Model.Data.Models;
using FoodStuffs.Model.Events.ApiKeys;
using FoodStuffs.Model.Events.ApiKeys.Models;
using FoodStuffs.Model.Events.Users;
using FoodStuffs.Model.Events.Users.Models;
using FoodStuffs.Model.Identity;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace FoodStuffs.Test;

public class UserAndApiKeyEventTests
{
    [Fact]
    public async Task Saving_a_user_adds_them_with_a_normalized_email()
    {
        await using var context = Deps.FoodStuffsContext();

        var result = await new SaveUserHandler(context, new SaveUserRequestValidator(), new BootstrapUsers([]))
            .Handle(new SaveUserRequest(0, "  New.Person@Example.com "));

        Assert.True(result.IsSuccess);
        Assert.Equal("new.person@example.com", (await context.AppUsers.SingleAsync()).Email);
    }

    [Theory]
    [InlineData("")]
    [InlineData("not-an-email")]
    [InlineData("Name <a@example.com>")]
    public async Task Saving_a_user_requires_a_valid_email(string email)
    {
        await using var context = Deps.FoodStuffsContext();

        var result = await new SaveUserHandler(context, new SaveUserRequestValidator(), new BootstrapUsers([]))
            .Handle(new SaveUserRequest(0, email));

        Assert.True(result.IsFailed);
        Assert.Empty(context.AppUsers);
    }

    [Fact]
    public async Task Saving_a_user_with_an_email_that_is_taken_fails()
    {
        await using var context = Deps.FoodStuffsContext();
        context.AppUsers.Add(new AppUser { Email = "a@example.com" });
        await context.SaveChangesAsync();

        var result = await new SaveUserHandler(context, new SaveUserRequestValidator(), new BootstrapUsers([]))
            .Handle(new SaveUserRequest(0, "A@example.com"));

        Assert.True(result.IsFailed);
    }

    [Fact]
    public async Task Changing_a_users_email_drops_the_provider_identity_they_were_bound_to()
    {
        await using var context = Deps.FoodStuffsContext();
        var user = context.AppUsers.Add(new AppUser { Email = "a@example.com", ExternalIssuer = "iss", ExternalSubject = "sub", DisplayName = "A" }).Entity;
        await context.SaveChangesAsync();

        var result = await new SaveUserHandler(context, new SaveUserRequestValidator(), new BootstrapUsers([]))
            .Handle(new SaveUserRequest(user.Id, "b@example.com"));

        Assert.True(result.IsSuccess);

        var saved = await context.AppUsers.AsNoTracking().SingleAsync();
        Assert.Equal("b@example.com", saved.Email);
        Assert.Null(saved.ExternalIssuer);
        Assert.Null(saved.ExternalSubject);
        Assert.Null(saved.DisplayName);
    }

    [Fact]
    public async Task The_last_user_cannot_be_deleted_but_others_can()
    {
        await using var context = Deps.FoodStuffsContext();
        var first = context.AppUsers.Add(new AppUser { Email = "a@example.com" }).Entity;
        var second = context.AppUsers.Add(new AppUser { Email = "b@example.com" }).Entity;
        await context.SaveChangesAsync();
        var handler = new DeleteUserHandler(context, new BootstrapUsers([]));

        Assert.True((await handler.Handle(new DeleteUserRequest(first.Id))).IsSuccess);
        Assert.True((await handler.Handle(new DeleteUserRequest(second.Id))).IsFailed);
        Assert.Equal("b@example.com", (await context.AppUsers.SingleAsync()).Email);
    }

    [Fact]
    public async Task Bootstrap_users_cannot_be_deleted_or_have_their_email_changed()
    {
        await using var context = Deps.FoodStuffsContext();
        var admin = context.AppUsers.Add(new AppUser { Email = "admin@example.com" }).Entity;
        var other = context.AppUsers.Add(new AppUser { Email = "a@example.com" }).Entity;
        await context.SaveChangesAsync();
        var bootstrapUsers = new BootstrapUsers([" Admin@Example.com "]);
        var save = new SaveUserHandler(context, new SaveUserRequestValidator(), bootstrapUsers);
        var delete = new DeleteUserHandler(context, bootstrapUsers);

        var deleted = await delete.Handle(new DeleteUserRequest(admin.Id));
        var changed = await save.Handle(new SaveUserRequest(admin.Id, "b@example.com"));
        var unchanged = await save.Handle(new SaveUserRequest(admin.Id, "ADMIN@example.com"));
        var otherDeleted = await delete.Handle(new DeleteUserRequest(other.Id));

        Assert.True(deleted.IsFailed);
        Assert.True(changed.IsFailed);
        Assert.True(unchanged.IsSuccess);
        Assert.True(otherDeleted.IsSuccess);
        Assert.Equal("admin@example.com", (await context.AppUsers.AsNoTracking().SingleAsync()).Email);
    }

    [Fact]
    public async Task A_created_api_key_authenticates_once_and_only_its_hash_is_stored()
    {
        await using var context = Deps.FoodStuffsContext();

        var created = await new CreateApiKeyHandler(context, new CreateApiKeyRequestValidator())
            .Handle(new CreateApiKeyRequest(" Home Assistant "));

        Assert.True(created.IsSuccess);
        var key = created.Value.Key;

        var saved = await context.ApiKeys.AsNoTracking().SingleAsync();
        Assert.Equal("Home Assistant", saved.Name);
        Assert.NotEqual(key, saved.KeyHash);
        Assert.StartsWith(saved.KeyPrefix, key, StringComparison.Ordinal);

        var store = new ApiKeyStore(context, Deps.TimeProviderLate);

        Assert.Equal("Home Assistant", (await store.FindAsync(ApiKeyGenerator.Hash(key), CancellationToken.None))?.Name);
        Assert.Null(await store.FindAsync(ApiKeyGenerator.Hash(key + "x"), CancellationToken.None));
        Assert.Equal(Deps.Late, (await context.ApiKeys.AsNoTracking().SingleAsync()).LastUsedOn);
    }

    [Fact]
    public async Task Api_key_names_are_unique_and_a_deleted_key_stops_working()
    {
        await using var context = Deps.FoodStuffsContext();
        var create = new CreateApiKeyHandler(context, new CreateApiKeyRequestValidator());

        var first = await create.Handle(new CreateApiKeyRequest("Script"));
        var duplicate = await create.Handle(new CreateApiKeyRequest("Script"));

        Assert.True(duplicate.IsFailed);

        await new DeleteApiKeyHandler(context).Handle(new DeleteApiKeyRequest(first.Value.Id));

        var store = new ApiKeyStore(context, Deps.TimeProviderLate);
        Assert.Null(await store.FindAsync(ApiKeyGenerator.Hash(first.Value.Key), CancellationToken.None));
    }

    [Fact]
    public void Generated_keys_are_unique_and_hash_consistently()
    {
        var a = ApiKeyGenerator.Generate();
        var b = ApiKeyGenerator.Generate();

        Assert.NotEqual(a.Key, b.Key);
        Assert.Equal(a.Hash, ApiKeyGenerator.Hash(a.Key));
        Assert.Equal(64, a.Hash.Length);
    }
}
