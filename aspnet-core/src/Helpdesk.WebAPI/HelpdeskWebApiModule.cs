using Helpdesk.Base.EFCore;
using Helpdesk.Base.Infrastructure.Interceptors;
using Helpdesk.Base.Shared.ModuleManagement;
using Helpdesk.EntityFrameworkCore.DbContext;
using Helpdesk.ExceptionHandling;
using Helpdesk.ExceptionHandling.Contract.ResultPattern;
using Helpdesk.IdentityAccount.Domain;
using Helpdesk.IdentityAccount.Domain.UserManagement.Roles;
using Helpdesk.Infrastructure;
using Helpdesk.JsonLocalization;
using Helpdesk.Presentation;
using Helpdesk.Validation.Contracts;
using Helpdesk.WebAPI.OpenIddict;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using OpenIddict.Validation.AspNetCore;
using System.Threading.RateLimiting;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace Helpdesk.WebAPI;

[HelpdeskDependency([typeof(HelpdeskInfrastructureModule)])]
[HelpdeskDependency([typeof(HelpdeskPresentationModule)])]
public class HelpdeskWebApiModule : HelpdeskModule
{
    public override void ConfigureServices(IServiceCollection services)
    {

        services.AddCors(o =>
        {
            o.AddDefaultPolicy(options =>
            {
                options.WithOrigins("https://localhost:4200", "http://localhost:4200")
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .SetIsOriginAllowed(origin => true);
            });
        });

        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo { Title = "My API", Version = "v1" });
            options.AddSecurityDefinition("oauth2", new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.OAuth2,
                Flows = new OpenApiOAuthFlows
                {
                    AuthorizationCode = new OpenApiOAuthFlow
                    {
                        AuthorizationUrl = new Uri("https://localhost:7287/connect/authorize"),
                        TokenUrl = new Uri("https://localhost:7287/connect/token"),
                        Scopes = new Dictionary<string, string>
            {
                {"api", "Access to API"}
            }
                    }
                }
            });

            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference {Type = ReferenceType.SecurityScheme, Id="oauth2"}
                    },
                    Array.Empty<string>()
                }
            });
        });

        services.AddIdentity<ApplicationUser, IdentityRole>()
            .AddRoles<IdentityRole>()
            .AddRoleManager<RoleManager<IdentityRole>>()
            .AddSignInManager<SignInManager<ApplicationUser>>()
            .AddUserManager<UserManager<ApplicationUser>>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        services.AddRateLimiter(options =>
        {
            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
            {
                var partitionKey = httpContext.User.Identity?.Name ?? httpContext.Connection.RemoteIpAddress?.ToString();

                // c.Type is full name of Claim. EndWith needed for actual Claim Type.
                var userRoles = httpContext.User.Claims.Where(c => c.Type.EndsWith(Claims.Role));

                return RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: partitionKey ?? "unknown",
                    factory: key =>
                    {
                        if (userRoles.Any(r => r.Value == UserRoles.AdminRole))
                            return CreateOptions(3000, 30);

                        else if (userRoles.Any(r => r.Value == UserRoles.TenantRole))
                            return CreateOptions(2000, 20);

                        else if (userRoles.Any(r => r.Value == UserRoles.CustomerRole))
                            return CreateOptions(1500, 15);

                        else if (userRoles.Any(r => r.Value == UserRoles.UserRole))
                            return CreateOptions(1000, 10);

                        else
                            return CreateOptions();
                    }
                );
            });

            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;


            static FixedWindowRateLimiterOptions CreateOptions(int permitLimit = 500, int queueLimit = 50)
            {
                return new FixedWindowRateLimiterOptions()
                {
                    Window = TimeSpan.FromSeconds(60),
                    PermitLimit = permitLimit,
                    QueueLimit = queueLimit,
                    QueueProcessingOrder = QueueProcessingOrder.OldestFirst
                };
            }
        });

        services.AddOpenIddict()
        .AddCore(options =>
        {
            options.UseEntityFrameworkCore()
            .UseDbContext<ApplicationDbContext>();
        })
        .AddServer(options =>
        {
            options.SetTokenEndpointUris("connect/token");
            options.SetAuthorizationEndpointUris("connect/authorize");
            options.SetEndSessionEndpointUris("connect/logout");

            options.RegisterScopes(Scopes.Email, Scopes.Profile, Scopes.Roles, "api");

            options.AllowAuthorizationCodeFlow()
            .RequireProofKeyForCodeExchange()
            .AllowClientCredentialsFlow()
            .AllowRefreshTokenFlow()
            .AllowPasswordFlow();


            options.DisableAccessTokenEncryption();

            options.AddDevelopmentEncryptionCertificate()
            .AddDevelopmentSigningCertificate();

            options.UseAspNetCore()
            .EnableTokenEndpointPassthrough()
            .EnableAuthorizationEndpointPassthrough()
            .EnableEndSessionEndpointPassthrough();
        })
        .AddValidation(options =>
        {
            options.UseLocalServer();
            options.UseAspNetCore();
        });


        services.AddDbContext<IApplicationDbContext, ApplicationDbContext>((sp, options) =>
        {
            options.UseNpgsql("User ID=postgres;Password=myPassword;Host=localhost;Port=5432;Database=myDataBase;");
            options.UseOpenIddict();
            options.AddInterceptors(sp.GetRequiredService<AddDataConcurrencyCheckerInterceptor>());
            options.AddInterceptors(sp.GetRequiredService<AddAuditedInterceptor>());
        });


        services.AddControllers(options =>
        {
            options.Filters.Add<ResultHandlingFilter>();
            options.Filters.Add<ValidationResultFilter>();
        }).AddDataAnnotationsLocalization(options =>
        {
            // type is actualy doesn't matter. because we are using a custom localizer
            options.DataAnnotationLocalizerProvider = (type, factory) => factory.Create(typeof(Type));
        });
        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        services.AddEndpointsApiExplorer();

        services.AddAuthentication(OpenIddictValidationAspNetCoreDefaults.AuthenticationScheme)
            .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, o =>
            {
                o.LoginPath = "/Identity/Account/Login";

            });

        services.AddAuthorization(options =>
        {
            options.DefaultPolicy = new AuthorizationPolicyBuilder()
            .AddAuthenticationSchemes(OpenIddictValidationAspNetCoreDefaults.AuthenticationScheme)
            .RequireAuthenticatedUser()
            .Build();
        });

        services.AddHostedService<OpenIddictClientSeeder>();
    }

    public override void OnAppInitialization(WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
                options.OAuthClientId("web-client");
                options.OAuthClientSecret("901564A5-E7FE-42CB-B10D-61EF6A8F3654");
                options.OAuthUsePkce();
            });
        }
        app.UseMiddleware<ExceptionHandlingMiddleware>();
        app.UseCultureMiddleware();
        app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseRouting();
        app.UseRateLimiter();
        app.UseRequestLocalization();
        app.UseCors();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapRazorPages();
        app.MapControllers();
    }
}
