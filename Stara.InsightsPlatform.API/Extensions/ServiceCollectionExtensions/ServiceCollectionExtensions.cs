using Stara.InsightsPlatform.API.Extensions.CustomExtensions;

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
                    // .AddIntegrationGeminiClient(configuration) // Cliente Gemini AI Descomentar quando for usar Gemini AI
                    .AddControllers();

            return services;
        }
    }
}