using Helpdesk.LocalEventBus.Contracts;

namespace Helpdesk.LocalEventBus;

internal static class LocalEventBusHelper
{
    public static IEnumerable<Type> GetTypes()
    {
        var assemblies = AppDomain.CurrentDomain.GetAssemblies();
        var types = new List<Type>();
        foreach (var assembly in assemblies)
        {
            var assemblyTypes = assembly.GetTypes().Where(x => x.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(ILocalEventHandler<>)));
            types.AddRange(assemblyTypes);
        }

        return types;
    }
}
