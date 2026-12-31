using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

[ApiController]
[Route("mobileauth")]
public class MobileAuthController(
    IOptionsMonitor<BearerTokenOptions> bearerTokenOptions,
    TimeProvider timeProvider) : ControllerBase
{
    private const string CallbackScheme = "hideandseek"; // Match your MAUI custom scheme

    [HttpGet("{scheme}")]
    public async Task Login([FromRoute] string scheme)
    {
        // 1. Check if the temporary cookie has a completed login from Discord (or another provider)
        var auth = await HttpContext.AuthenticateAsync("ExternalCookie");

        if (!auth.Succeeded || auth.Principal == null)
        {
            // 2. Kick off the OAuth redirect to Discord (or any future scheme)
            await HttpContext.ChallengeAsync(scheme);
            return;
        }

        // 3. Extract user info from the external provider
        var providerUserId = auth.Principal.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var email = auth.Principal.FindFirstValue(ClaimTypes.Email) ?? "";
        var username = auth.Principal.FindFirstValue(ClaimTypes.Name) ?? "";

        // TODO: Look up or create this user in your database here and get your internal userId

        // 4. Build the ClaimsPrincipal that will be encrypted inside your API's Bearer token
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, $"{scheme}:{providerUserId}"), // Or your DB user ID
            new(ClaimTypes.Name, username),
            new(ClaimTypes.Email, email),
            new("provider", scheme)
        };

        var identity = new ClaimsIdentity(claims, BearerTokenDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        // 5. Mint an official ASP.NET Core Bearer token using the built-in protector
        var options = bearerTokenOptions.Get(BearerTokenDefaults.AuthenticationScheme);
        options.BearerTokenExpiration = TimeSpan.FromDays(1);
        var utcNow = timeProvider.GetUtcNow();
        var properties = new AuthenticationProperties
        {
            IssuedUtc = utcNow,
            ExpiresUtc = utcNow.Add(options.BearerTokenExpiration)
        };

        var ticket = new AuthenticationTicket(principal, properties, BearerTokenDefaults.AuthenticationScheme);
        var accessToken = options.BearerTokenProtector.Protect(ticket);

        // 6. Delete the temporary cookie and redirect back to your MAUI app
        await HttpContext.SignOutAsync("ExternalCookie");

        var redirectUrl = $"{CallbackScheme}://auth#access_token={Uri.EscapeDataString(accessToken)}" +
                          $"&expires_in={(int)options.BearerTokenExpiration.TotalSeconds}";

        Response.Redirect(redirectUrl);
    }

    // Test endpoint to verify your MAUI app's Bearer token works
    [Authorize]
    [HttpGet("me")]
    public IActionResult GetCurrentUser()
    {
        return Ok(new
        {
            Id = User.FindFirstValue(ClaimTypes.NameIdentifier),
            Name = User.FindFirstValue(ClaimTypes.Name),
            Provider = User.FindFirstValue("provider")
        });
    }
}
