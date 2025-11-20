using Autofac;
using Autofac.Extensions.DependencyInjection;
using Serilog;
using Stara.InsightsPlatform.API.Extensions.CustomExtensions;
using Stara.InsightsPlatform.API.Extensions.ServiceCollectionExtensions;
using Stara.InsightsPlatform.Application.Interfaces;
using Stara.InsightsPlatform.Application.Models;
using Stara.InsightsPlatform.Controllers;
using Stara.InsightsPlatform.Infrastructure.IntegrationAIClient.Models;
using Stara.InsightsPlatform.Infrastructure;
using Stara.InsightsPlatform.Infrastructure.GeminiAIClient;
using Stara.InsightsPlatform.Application.Services;

var builder = WebApplication.CreateBuilder(args);

// DI container: Autofac
builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(5000); 
});

// Config transforms (seus helpers)
builder.Configuration
    .ReplaceConnectionStringVariable()
    .ReplaceEventBusVariables();

// Services
builder.Services
    .AddApplicationServices(builder.Configuration);
builder.Services.Configure<LLMOptions>(builder.Configuration.GetSection("LLM"));
builder.Services.AddScoped<IGetVariablesService, GetVariablesService>();

builder.Services.Configure<PythonService>(builder.Configuration.GetSection("Python_Service"));
builder.Services.AddHttpClient<IPromptGeneration, PromptGenerationService>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS
const string CorsPolicy = "FrontEnd";
builder.Services.AddCors(options =>
{
    options.AddPolicy(CorsPolicy, policy =>
    {
        policy
            .WithOrigins("http://192.168.41.47")
            .AllowAnyHeader()
            .AllowAnyMethod();
            // .AllowCredentials(); // enviar cookies/autorização do front
    });
});

// Autofac modules
builder.Host.ConfigureContainer<ContainerBuilder>(container =>
{
    container.AddAutoFacModules(builder.Configuration, typeof(InsightsActionController).Assembly);
});

// Logging
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateLogger();

var app = builder.Build();

// Pipeline
if (app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "InsightsPlatform API v1");
        c.RoutePrefix = "swagger";
        c.ConfigObject = new Swashbuckle.AspNetCore.SwaggerUI.ConfigObject
        {
            DeepLinking = true,
            DisplayRequestDuration = true,
            DefaultModelsExpandDepth = 1
        };
    });
}

app.UseRouting();

// CORS tem que vir antes do MapControllers quando você precisa liberar endpoints de API
app.UseCors(CorsPolicy);

app.UseAuthorization();


// Controllers
app.MapControllers();

app.Run();
