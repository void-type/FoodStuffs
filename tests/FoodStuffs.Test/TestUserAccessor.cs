using VoidCore.Model.Auth;

namespace FoodStuffs.Test;

/// <summary>
/// A fixed user for tests that save entities, which need someone to record as the author.
/// </summary>
public class TestUserAccessor : ICurrentUserAccessor
{
    private static readonly DomainUser _user = new("SingleUser", []);

    public string GetUserName()
    {
        return _user.Login;
    }

    public Task<DomainUser> GetUser()
    {
        return Task.FromResult(_user);
    }
}
