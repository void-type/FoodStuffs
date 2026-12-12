using VoidCore.AspNet.Auth;

namespace FoodStuffs.Web.Auth;

/// <summary>
/// Requires a signed-in person, not an API key. Use on anything that manages access.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public class InteractiveOnlyAttribute : AutoPolicyAuthorizeAttribute
{
}
