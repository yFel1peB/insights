using Autofac;
using Autofac.Extensions.DependencyInjection;
using Serilog;
using Stara.InsightsPlatform.API.Extensions.CustomExtensions;
using Stara.InsightsPlatform.API.Extensions.ServiceCollectionExtensions;
using Stara.InsightsPlatform.Application.Models;
using Stara.InsightsPlatform.Controllers;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());

builder.Configuration
    .ReplaceConnectionStringVariable()
    .ReplaceEventBusVariables();

builder.Services
    .AddApplicationServices(builder.Configuration);
    builder.Services.Configure<LLMOptions>(builder.Configuration.GetSection("LLM"));

builder.Host.ConfigureContainer<ContainerBuilder>(container =>
{
    container.AddAutoFacModules(builder.Configuration, typeof(InsightsActionController).Assembly);
});

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateLogger();

var app = builder.Build();
app.UseRouting();


app.UseCors("CorsPolicy");
app.UseAuthorization();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "InsightsPlatform API v1");
    c.RoutePrefix = "swagger"; // acess�vel via /swagger/
    c.ConfigObject = new Swashbuckle.AspNetCore.SwaggerUI.ConfigObject
    {
        DeepLinking = true,
        DisplayRequestDuration = true,
        DefaultModelsExpandDepth = 1
    };
});


app.MapControllers();
app.Run();

