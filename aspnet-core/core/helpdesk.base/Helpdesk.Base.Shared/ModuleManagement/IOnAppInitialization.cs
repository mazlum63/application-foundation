using Microsoft.AspNetCore.Builder;

namespace Helpdesk.Base.Shared.ModuleManagement;

internal interface IOnAppInitialization
{
    void OnAppInitialization(WebApplication app);
}
