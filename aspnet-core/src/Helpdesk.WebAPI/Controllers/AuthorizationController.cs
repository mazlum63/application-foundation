using Helpdesk.IdentityAccount.Domain;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;
using System.Security.Claims;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace Helpdesk.WebAPI.Controllers
{
    public class AuthorizationController(IOpenIddictApplicationManager applicationManager, Microsoft.AspNetCore.Identity.UserManager<ApplicationUser> userManager) : ControllerBase
    {
        [ApiExplorerSettings(IgnoreApi = true)]
        [HttpPost("~/connect/token"), Produces("application/json")]
        public async Task<IActionResult> Exchange()
        {
            var request = HttpContext.GetOpenIddictServerRequest() ?? throw new InvalidOperationException("The OpenID Connect request cannot be retrieved.");

            ClaimsPrincipal claimsPrincipal;

            if (request.IsAuthorizationCodeGrantType() || request.IsRefreshTokenGrantType())
            {
                claimsPrincipal = (await HttpContext.AuthenticateAsync(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme)).Principal;
            }

            else if (request.IsClientCredentialsGrantType())
            {
                var application = await applicationManager.FindByClientIdAsync(request.ClientId) ?? throw new InvalidOperationException("The application cannot be found.");

                var identity = new ClaimsIdentity(TokenValidationParameters.DefaultAuthenticationType, Claims.Name, Claims.Role);

                identity.SetClaim(Claims.Subject, await applicationManager.GetClientIdAsync(application));
                identity.SetClaim(Claims.Name, await applicationManager.GetDisplayNameAsync(application));

                identity.SetDestinations(static claim => claim.Type switch
                {
                    Claims.Name when claim.Subject.HasScope(Scopes.Profile) => [Destinations.AccessToken, Destinations.IdentityToken],
                    _ => new[] { Destinations.AccessToken }
                });

                claimsPrincipal = new ClaimsPrincipal(identity);

                claimsPrincipal.SetScopes(request.GetScopes());
            }

            else
            {
                throw new InvalidOperationException("The specified grant type is not supported.");
            }

            return SignIn(claimsPrincipal, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
        }


        [ApiExplorerSettings(IgnoreApi = true)]
        [HttpGet("~/connect/authorize")]
        [HttpPost("~/connect/authorize")]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> Authorize()
        {
            var user = HttpContext.User;

            if (!user.Identity.IsAuthenticated)
            {
                return Challenge(
                    authenticationSchemes: CookieAuthenticationDefaults.AuthenticationScheme,
                    properties: new AuthenticationProperties
                    {
                        RedirectUri = Request.PathBase + Request.Path + QueryString.Create(
                            Request.HasFormContentType ? [.. Request.Form] : [.. Request.Query])
                    });
            }

            var request = HttpContext.GetOpenIddictServerRequest() ?? throw new InvalidOperationException("The OpenID Connect request cannot be retrieved.");

            var appUser = await userManager.GetUserAsync(HttpContext.User);
            var claims = new List<Claim>
            {
                new Claim(Claims.Subject, value: appUser!.Id),
                new Claim(Claims.Name, value: appUser.Name ?? "").SetDestinations(Destinations.IdentityToken),
                new Claim(Claims.Username, value : appUser.UserName!).SetDestinations(Destinations.IdentityToken, Destinations.AccessToken),
                new Claim(Claims.FamilyName, value: appUser.Surname ?? "").SetDestinations(Destinations.IdentityToken),
                new Claim(Claims.Email, value : appUser.Email!).SetDestinations(Destinations.IdentityToken),
                new Claim("two_factor", value: appUser.TwoFactorEnabled.ToString()).SetDestinations(Destinations.IdentityToken),
            };

            var roles = await userManager.GetRolesAsync(appUser);
            claims.AddRange(roles.Select(role => new Claim(Claims.Role, role).SetDestinations(Destinations.IdentityToken, Destinations.AccessToken)));

            var claimsIdentity = new ClaimsIdentity(claims, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
            var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);
            claimsPrincipal.SetScopes(request.GetScopes());

            return SignIn(claimsPrincipal, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
        }

        [ApiExplorerSettings(IgnoreApi = true)]
        [HttpGet("~/connect/logout")]
        [HttpPost("~/connect/logout")]
        public async Task<IActionResult> LogoutPost()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            return SignOut(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
        }
    }
}
