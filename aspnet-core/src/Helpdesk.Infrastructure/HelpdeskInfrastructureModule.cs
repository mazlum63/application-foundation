using Helpdesk.Application;
using Helpdesk.Base.Shared.ModuleManagement;
using Helpdesk.Core.Infrastructure;

namespace Helpdesk.Infrastructure;

[HelpdeskDependency([typeof(HelpdeskApplicationModule)])]
[HelpdeskDependency([typeof(HelpdeskCoreInfrastructureModule)])]
public class HelpdeskInfrastructureModule : HelpdeskModule
{
}
