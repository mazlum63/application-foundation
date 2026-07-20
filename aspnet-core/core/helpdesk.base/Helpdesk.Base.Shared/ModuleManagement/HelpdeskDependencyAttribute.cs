namespace Helpdesk.Base.Shared.ModuleManagement;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
public class HelpdeskDependencyAttribute : Attribute, IDependencyAttribute
{
    private Type[] DependencyTypes;
    public HelpdeskDependencyAttribute(Type[]? dependencyTypes)
    {
        DependencyTypes = dependencyTypes ?? Type.EmptyTypes;
    }

    public Type[] GetTypes()
    {
        return DependencyTypes;
    }
}
