using Helpdesk.EntityFrameworkCore.DbContext;
using OpenIddict.Abstractions;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace Helpdesk.WebAPI.OpenIddict;

public class OpenIddictClientSeeder : IHostedService
{
    private readonly IServiceProvider serviceProvider;

    public OpenIddictClientSeeder(IServiceProvider serviceProvider)
    {
        this.serviceProvider = serviceProvider;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await this.SeedClientAsync("postman", "postman-secret", "Postman", "https://oauth.pstmn.io/v1/callback", "https://oauth.pstmn.io/v1/callback", cancellationToken);
        await this.SeedClientAsync("web-client", "901564A5-E7FE-42CB-B10D-61EF6A8F3654", "Swager", "https://localhost:7287/swagger/oauth2-redirect.html", "https://localhost:7287/resources", cancellationToken);
        await this.SeedClientAsync("angular", "angular-secret", "Angular", "http://localhost:4200", "http://localhost:4200", cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public async Task SeedClientAsync(string clientId, string clientSecret, string displayName, string redirectUri, string postLogoutRedirectUri, CancellationToken cancellationToken)
    {
        using var scope = this.serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await context.Database.EnsureCreatedAsync(cancellationToken);

        var manager = scope.ServiceProvider.GetRequiredService<IOpenIddictApplicationManager>();

        if (await manager.FindByClientIdAsync(clientId, cancellationToken) is null)
        {
            await manager.CreateAsync(new OpenIddictApplicationDescriptor
            {
                ClientId = clientId,
                ClientSecret = clientSecret,
                RedirectUris = { new Uri(redirectUri) },
                PostLogoutRedirectUris = { new Uri(postLogoutRedirectUri) },
                DisplayName = displayName,
                Permissions =
                {
                    Permissions.Endpoints.Authorization,
                    Permissions.Endpoints.EndSession,
                    Permissions.Endpoints.Token,

                    Permissions.GrantTypes.AuthorizationCode,
                    Permissions.GrantTypes.ClientCredentials,
                    Permissions.GrantTypes.RefreshToken,
                    Permissions.GrantTypes.Password,

                    Permissions.Scopes.Roles,
                    Permissions.Scopes.Profile,
                    Permissions.Scopes.Email,

                    Permissions.Prefixes.Scope + "api",

                    Permissions.ResponseTypes.Code
                }
            }, cancellationToken);
        }
    }
}
