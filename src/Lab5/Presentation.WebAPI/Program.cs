using Application.Config;
using Application.Extensions;
using Infrastructure.Extensions;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton(new SystemConfig
{
    SystemPassword = "1234",
});

builder.Services.AddInfrastructure();
builder.Services.AddApplication();
builder.Services.AddControllers();

WebApplication app = builder.Build();

app.MapControllers();
app.Run();