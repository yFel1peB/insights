using Autofac;
using MassTransit;
using Microsoft.AspNetCore.Mvc;
using Serilog;
using Serilog.Extensions.Logging;
using StackExchange.Redis;
using Stara.InsightsPlatform.Application.AutofacModules;
using Stara.InsightsPlatform.Application.Brokers.RabbitMQ.IntegrationEvent;
using Stara.InsightsPlatform.Application.Commands.Insights;
using Stara.InsightsPlatform.Infrastructure.Cache.Interfaces;
using Stara.InsightsPlatform.Infrastructure.Cache.Redis;
using Stara.InsightsPlatform.Infrastructure.GeminiAIClient;
using System.Reflection;

namespace Stara.InsightsPlatform.API.Extensions.CustomExtensions
{
    public static class CustomExtensionMethods
    {
        public static IConfiguration ReplaceConnectionStringVariable(this IConfiguration configuration)
        {
            // configuration.ReplaceConnectionStringSqlVariable("ConnectionStrings:InsightsPlatformDbContext");

            return configuration;
        }

        private static void ReplaceConnectionStringSqlVariable(this IConfiguration configuration, string connectionStringName)
        {
            configuration[connectionStringName] = configuration[connectionStringName]!
                .Replace("__DB_USER__", Environment.GetEnvironmentVariable("DB_USER") ?? throw new InvalidOperationException("DB_USER não está definida"))
                .Replace("__DB_PWD__", Environment.GetEnvironmentVariable("DB_PWD") ?? throw new InvalidOperationException("DB_PWD não está definida"))
                .Replace("__DB_HOST__", Environment.GetEnvironmentVariable("DB_HOST") ?? throw new InvalidOperationException("DB_HOST não está definida"))
                .Replace("__DB_NAME__", Environment.GetEnvironmentVariable("DB_NAME") ?? throw new InvalidOperationException("DB_NAME não está definida"));
        }

        public static IConfiguration ReplaceEventBusVariables(this IConfiguration configuration)
        {
            configuration["EventBusConnection"] = configuration["EventBusConnection"].Replace("__EVENTBUS_CONNECTION__", Environment.GetEnvironmentVariable("EVENTBUS_CONNECTION"));
            configuration["EventBusUserName"] = configuration["EventBusUserName"].Replace("__EVENTBUS_USER__", Environment.GetEnvironmentVariable("EVENTBUS_USER"));
            configuration["EventBusPassword"] = configuration["EventBusPassword"].Replace("__EVENTBUS_PWD__", Environment.GetEnvironmentVariable("EVENTBUS_PWD"));
            
            return configuration;
        }

        public static IServiceCollection AddCustomSwagger(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddEndpointsApiExplorer();

            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
                {
                    Title = "InsightsPlatform API",
                    Version = "v1",
                    Description = "API.Stara.InsightsPlatform HTTPS API"
                });

                options.EnableAnnotations();

                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                if (File.Exists(xmlPath))
                    options.IncludeXmlComments(xmlPath);
            });

            services.AddHttpClient();

            return services;
        }

        public static IServiceCollection AddSeriLog(this IServiceCollection services)
        {
            services.AddSingleton(Log.Logger);
            services.AddSingleton<ILoggerFactory>(services => new SerilogLoggerFactory(Log.Logger));
            
            return services;
        }

        public static IServiceCollection AddCustomMvc(this IServiceCollection services)
        {
            services.AddCors(options =>
            {
                options.AddPolicy("CorsPolicy",
                    builder => builder
                        .WithOrigins("*")
                        .AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader());
            });

            services
                .AddMvc()
                .AddControllersAsServices();

            return services;
        }

        public static IServiceCollection AddMediator(this IServiceCollection services)
        {
            services.AddMediatR(
                config => config.RegisterServicesFromAssemblyContaining<GetInsightsByStationCommand>()
            );
            
            return services;
        }

        //public static IServiceCollection AddPipelineBehavior(this IServiceCollection services)
        //{
        //    //services.AddTransient<IPipelineBehavior<GetInsightsByStationCommand, ResultViewModel>, GetInsightsByStationCommand>();
        //    services.AddTransient<IPipelineBehavior<GetInsightsByStationCommand, ResultViewModel>, GetInsightsByStationCommand>();

        //    return services;
        //}

        public static IServiceCollection AddAutoMapper(this IServiceCollection services)
        {
            services.AddAutoMapper(
                //typeof(InsightsMapping),
                );
            
            return services;
        }

        public static IServiceCollection AddRabbitMq(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddMassTransit(x =>
            {
                x.AddConsumers(typeof(IntegrationEventConsumer).Assembly);

                x.UsingRabbitMq((context, cfg) =>
                {
                    cfg.Host(configuration["EventBusConnection"], h =>
                    {
                        h.Username(configuration["EventBusUserName"]);
                        h.Password(configuration["EventBusPassword"]);
                    });

                    cfg.ReceiveEndpoint("rabbit-integration-test", ep =>
                    {
                        ep.ConfigureConsumer<IntegrationEventConsumer>(context);

                        ep.Bind("DataIntegration", bind =>
                        {
                            bind.ExchangeType = "fanout";
                            bind.RoutingKey = "";
                        });
                    });

                    Console.WriteLine("RabbitMQ configurado com sucesso!");
                });
            });

            return services;
        }

        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            //services.AddDbContext<InsightsPlatformDbContext>(options =>
            //    options.UseSqlServer(configuration.GetConnectionString(nameof(InsightsPlatformDbContext)),
            //        sqlServerOptionsAction: sqlOptions =>
            //        {
            //            sqlOptions.EnableRetryOnFailure(maxRetryCount: 10, maxRetryDelay: TimeSpan.FromSeconds(30), errorNumbersToAdd: null);
            //            sqlOptions.MigrationsAssembly("Stara.InsightsPlatform.Infrastructure");
            //        })
            //    );

            return services;
        }

        public static void AddAutoFacModules(this ContainerBuilder builder, IConfiguration configuration, Assembly apiAssembly)
        {
            builder.RegisterModule(new LocalContextsModule(configuration, configuration["ConnectionStrings:InsightsPlatformDbContext"]));

            builder.RegisterAssemblyTypes(apiAssembly)
                .Where(t => typeof(ControllerBase).IsAssignableFrom(t))
                .InstancePerDependency();
        }

        public static IServiceCollection AddRedis(this IServiceCollection services, IConfiguration configuration)
        {
            var multiplexer = ConnectionMultiplexer.Connect(configuration["ConnectionStrings:RedisConnection"]);

            services.AddSingleton<IConnectionMultiplexer>(multiplexer);
            services.AddSingleton<IInsightsCacheRedis, InsightsCacheRedis>();

            return services;
        }

        public static IServiceCollection AddIntegrationGeminiClient(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddHttpClient<GeminiAIClient>(client =>
            {
                client.BaseAddress = new Uri("https://generativelanguage.googleapis.com/"); 
                // client.Timeout = TimeSpan.FromMinutes(5);
            })
            .ConfigurePrimaryHttpMessageHandler(() =>
            {
                return new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
                };
            });

            return services;
        }

    }
}