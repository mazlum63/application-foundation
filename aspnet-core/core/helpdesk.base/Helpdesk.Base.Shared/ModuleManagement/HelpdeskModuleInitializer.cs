using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Helpdesk.Base.Shared.ModuleManagement;

public static class HelpdeskModuleInitializer
{
    internal static List<Type> Modules { get; set; }

    internal static void PrepareAppInitialization<TType>(WebApplicationBuilder builder) where TType : HelpdeskModule
    {
        Modules = ResolveModuleLoadOrder(typeof(TType));

        ConfigureServices(builder.Services);
    }

    private static void ConfigureServices(IServiceCollection services)
    {
        foreach (var module in Modules)
            if (Activator.CreateInstance(module) is IPreConfigurationServices preConfigServices)
                preConfigServices.PreConfigureServices(services);

        foreach (var module in Modules)
            if (Activator.CreateInstance(module) is IHelpdeskModule helpdeskModule)
                helpdeskModule.ConfigureServices(services);

        foreach (var module in Modules)
            if (Activator.CreateInstance(module) is IPostConfigurationServices postConfigServices)
                postConfigServices.PostConfigureServices(services);
    }

    private static List<Type> ResolveModuleLoadOrder(Type moduleType)
    {
        HashSet<Type> types = [];
        void DiveInnerTypes(Type type)
        {
            if (!types.Contains(type))
            {
                foreach (var dependency in GetModuleDependencies(type))
                {
                    DiveInnerTypes(dependency);
                }
                types.Add(type);
            }
        }

        DiveInnerTypes(moduleType);

        return [.. types];
    }

    private static List<Type> GetModuleDependencies(Type type)
    {
        List<Type> dependencies = [];

        var dependencyAttr = type.GetCustomAttributes<HelpdeskDependencyAttribute>();

        foreach (var attr in dependencyAttr)
        {
            dependencies.AddRange(attr.GetTypes());
        }

        return dependencies;
    }
}