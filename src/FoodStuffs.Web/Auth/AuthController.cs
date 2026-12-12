using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodStuffs.Web.Auth;

/// <summary>
/// Sign in, sign out, and the pages shown when sign-in doesn't finish.
/// </summary>
[AllowAnonymous]
[ApiExplorerSettings(IgnoreApi = true)]
[Route("auth")]
public class AuthController(AuthenticationSettings settings) : Controller
{
    private const int MaxEmailLength = 320;

    [HttpGet("login")]
    public IActionResult Login(string? returnUrl = null, string? prompt = null)
    {
        var target = Url.IsLocalUrl(returnUrl) ? returnUrl : "/";

        if (settings.Disabled || User.Identity?.IsAuthenticated == true)
        {
            return LocalRedirect(target);
        }

        var properties = new AuthenticationProperties { RedirectUri = target };

        AuthenticationEvents.RequestPrompt(properties, prompt);

        return Challenge(properties, AuthConstants.Schemes.Oidc);
    }

    // The client calls this with fetch so the antiforgery header is sent, then goes to the signed-out page. That page doesn't sign
    // back in on its own, because the provider would still be signed in and would send the person straight back.
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        if (!settings.Disabled)
        {
            await HttpContext.SignOutAsync(AuthConstants.Schemes.Cookie);
        }

        return NoContent();
    }

    [HttpGet("signed-out")]
    public IActionResult SignedOut()
    {
        return View("Message", new AuthMessageViewModel
        {
            Title = "Signed out",
            Description = "You've been signed out.",
            ShowSignIn = true,
        });
    }

    [HttpGet("denied")]
    public IActionResult Denied(string? email = null)
    {
        var account = string.IsNullOrWhiteSpace(email) || email.Length > MaxEmailLength
            ? "That account"
            : email;

        return View("Message", new AuthMessageViewModel
        {
            Title = "Not authorized",
            Description = $"{account} isn't allowed to use this app. Ask someone who uses it to add your email, or sign in with another account.",
            ShowSignIn = true,
        });
    }

    [HttpGet("failed")]
    public IActionResult Failed()
    {
        return View("Message", new AuthMessageViewModel
        {
            Title = "Sign-in failed",
            Description = "Signing in didn't finish. Try again.",
            ShowSignIn = true,
        });
    }
}
