using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.HttpOverrides;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders =
        ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;

    // Clear the default loopback-only restrictions because NPM usually runs
    // in a separate Docker container or on another internal IP
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

builder.Services.AddControllers();

builder.Services.AddAuthentication(options =>
    {
        // Default scheme for authenticating API calls from MAUI
        options.DefaultScheme = BearerTokenDefaults.AuthenticationScheme;
        // Temporary cookie scheme used only while redirecting to/from Discord
        options.DefaultSignInScheme = "ExternalCookie";
    })
    .AddBearerToken(BearerTokenDefaults.AuthenticationScheme)
    .AddCookie("ExternalCookie")
    .AddDiscord(options =>
    {
        options.ClientId = builder.Configuration["Authentication:Discord:ClientId"]!;
        options.ClientSecret = builder.Configuration["Authentication:Discord:ClientSecret"]!;
        options.CallbackPath = "/signin-discord";
        options.SaveTokens = true;

        options.Scope.Add("identify");
    });

builder.Services.AddAuthorization();

var app = builder.Build();


//app.UseHttpsRedirection();

// Order matters: Authentication must come before Authorization
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
