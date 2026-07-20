using Microsoft.AspNetCore.Builder;

namespace Helpdesk.Base.Shared.ModuleManagement;

public static class HelpdeskModuleManagementExtension
{
    public static WebApplication InitializeApplication(this WebApplicationBuilder builder)
    {
        var modules = HelpdeskModuleInitializer.Modules;

        var app = builder.Build();

        foreach (var module in modules)
            if (Activator.CreateInstance(module) is IPreAppInitialization preAppInit)
                preAppInit.PreAppInitialization(app);

        foreach (var module in modules)
            if (Activator.CreateInstance(module) is IOnAppInitialization onAppInit)
                onAppInit.OnAppInitialization(app);

        foreach (var module in modules)
            if (Activator.CreateInstance(module) is IPostAppInitialization postAppInit)
                postAppInit.PostAppInitialization(app);

        return app;
    }

    public static void PrepareAppInitialization<TType>(this WebApplicationBuilder builder) where TType : HelpdeskModule
    {
        HelpdeskModuleInitializer.PrepareAppInitialization<TType>(builder);
    }
}
