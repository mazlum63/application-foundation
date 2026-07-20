using Microsoft.AspNetCore.Builder;

namespace Helpdesk.Base.Shared.ModuleManagement;

internal interface IPreAppInitialization
{
    void PreAppInitialization(WebApplication app);
}
