using Helpdesk.Base.Domain.Repositories.Interfaces;
using Helpdesk.Base.Infrastructure.Interceptors;
using Helpdesk.Base.Infrastructure.Repositories;
using Helpdesk.Base.Shared.ModuleManagement;
using Microsoft.Extensions.DependencyInjection;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("Helpdesk.Core.Infrastructure")]

namespace Helpdesk.Base.Infrastructure;

public class HelpdeskBaseInfrastructureModule : HelpdeskModule
{
    public override void ConfigureServices(IServiceCollection services)
    {
        services.AddScoped(typeof(IReadOnlyBasicRepository<>), typeof(Repository<>));
        services.AddScoped(typeof(IReadOnlyRepository<>), typeof(Repository<>));
        services.AddScoped(typeof(IBasicRepository<>), typeof(Repository<>));
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

        services.AddScoped(typeof(IReadOnlyBasicRepository<,>), typeof(Repository<,>));
        services.AddScoped(typeof(IReadOnlyRepository<,>), typeof(Repository<,>));
        services.AddScoped(typeof(IBasicRepository<,>), typeof(Repository<,>));
        services.AddScoped(typeof(IRepository<,>), typeof(Repository<,>));


        services.AddScoped<AddAuditedInterceptor>();
        services.AddScoped<AddDataConcurrencyCheckerInterceptor>();
    }
}
