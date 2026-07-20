using Helpdesk.Base.EFCore;
using Helpdesk.Base.Shared.ModuleManagement;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("Helpdesk.EntityFrameworkCore")]

namespace Helpdesk.Core.EFCore;

[HelpdeskDependency([typeof(HelpdeskBaseEFCoreModule)])]
public class HelpdeskCoreEFCoreModule : HelpdeskModule
{
}
