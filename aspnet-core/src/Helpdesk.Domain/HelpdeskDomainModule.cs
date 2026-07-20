using Helpdesk.Base.Shared.ModuleManagement;
using Helpdesk.Core.Domain;

namespace Helpdesk.Domain;

[HelpdeskDependency([typeof(HelpdeskCoreDomainModule)])]
public class HelpdeskDomainModule : HelpdeskModule
{
}
