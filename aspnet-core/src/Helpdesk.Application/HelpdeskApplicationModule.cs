using Helpdesk.Base.Shared.ModuleManagement;
using Helpdesk.Core.Application;
using Helpdesk.Domain;

namespace Helpdesk.Application;

[HelpdeskDependency([typeof(HelpdeskDomainModule)])]
[HelpdeskDependency([typeof(HelpdeskCoreApplicationModule)])]
public class HelpdeskApplicationModule : HelpdeskModule
{
}
