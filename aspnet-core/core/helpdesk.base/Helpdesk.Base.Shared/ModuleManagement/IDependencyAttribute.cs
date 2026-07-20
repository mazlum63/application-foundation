namespace Helpdesk.Base.Shared.ModuleManagement;

public interface IDependencyAttribute
{
    Type[] GetTypes();
}
