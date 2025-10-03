using Stara.InsightsPlatform.API.Extensions.CustomExtensions;
using Stara.InsightsPlatform.Application.Interfaces;
using Stara.InsightsPlatform.Application.Services;
using Stara.InsightsPlatform.Infrastructure.Cache.Interfaces;
using Stara.InsightsPlatform.Infrastructure.IntegrationAIClient;

namespace Stara.InsightsPlatform.API.Extensions.ServiceCollectionExtensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddProblemDetails()
                    //.AddInfrastructure(configuration) // Descomentar quando for usar Entity Framework ou outro serviço de infraestrutura
                    .AddCustomSwagger(configuration)
                    //.AddRabbitMq(configuration) // Descomentar quando for usar RabbitMQ
                    .AddCustomMvc()
                    .AddSeriLog()
                    .AddMediator()
                    //.AddPipelineBehavior()
                    // .AddRedis(configuration) // Cache Redis Descomentar quando for usar Cache
                    .AddIntegrationGeminiClient(configuration) // Cliente Gemini AI Descomentar quando for usar Gemini AI
                    .AddControllers();

            services.AddScoped<IInsightsCuttingService, InsightsCuttingService>();
            services.AddScoped<IIntegrationAIService, IntegrationAIService>();
            services.AddScoped<IInsightsCacheRedis>(provider =>
                new MockCache());

            return services;
        }
    }
    public class MockCache : IInsightsCacheRedis
    {
        public Task<Dictionary<string, int>?> GetCachedInsightAsync(string station) 
            => Task.FromResult<Dictionary<string, int>?>(null);
    }
}