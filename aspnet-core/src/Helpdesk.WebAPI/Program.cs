using Helpdesk.Base.Shared.ModuleManagement;
using Helpdesk.JsonLocalization;
using Helpdesk.WebAPI;

var builder = WebApplication.CreateBuilder(args);

builder.PrepareAppInitialization<HelpdeskWebApiModule>();
JsonLocalization.LoadResources();

var app = builder.InitializeApplication();

app.Run();