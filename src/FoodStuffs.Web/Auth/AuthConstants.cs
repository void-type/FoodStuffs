namespace FoodStuffs.Web.Auth;

public static class AuthConstants
{
    public static class Schemes
    {
        /// <summary>
        /// Picks the cookie or the API key for each request.
        /// </summary>
        public const string Selector = "AppAuth";
        public const string Cookie = "Cookies";
        public const string Oidc = "OpenIdConnect";
        public const string ApiKey = "ApiKey";
        public const string Disabled = "Disabled";
    }

    public static class Claims
    {
        /// <summary>
        /// How the caller authenticated. Only this app sets it, so it can be trusted to tell people from API keys.
        /// </summary>
        public const string Method = "app:auth-method";
        public const string DisplayName = "app:display-name";
    }

    public static class Methods
    {
        public const string User = "user";
        public const string ApiKey = "apikey";
        public const string Disabled = "disabled";
    }

    public static class Policies
    {
        /// <summary>
        /// A person, not an API key. Required for managing users and API keys so a leaked key can't grant itself more access.
        /// </summary>
        public const string Interactive = "Interactive";
    }

    public static class Paths
    {
        public const string Login = "/auth/login";
        public const string Denied = "/auth/denied";
        public const string Failed = "/auth/failed";
        public const string SignedOut = "/auth/signed-out";
        public const string Forbidden = "/error/403";
    }
}
