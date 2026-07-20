using Microsoft.AspNetCore.Builder;

namespace Helpdesk.Base.Shared.ModuleManagement;

internal interface IPostAppInitialization
{
    void PostAppInitialization(WebApplication app);
}
