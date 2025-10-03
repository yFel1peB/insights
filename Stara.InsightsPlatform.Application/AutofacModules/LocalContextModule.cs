using Autofac;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Stara.InsightsPlatform.Application.Brokers.RabbitMQ.IntegrationEvent;
using Stara.InsightsPlatform.Infrastructure.Cache.Interfaces;
using Stara.InsightsPlatform.Infrastructure.Cache.Redis;
using Stara.InsightsPlatform.Infrastructure.Dapper.ConnectionFactory;
using Stara.InsightsPlatform.Infrastructure.Dapper.Interfaces;

namespace Stara.InsightsPlatform.Application.AutofacModules
{
    public class LocalContextsModule : Module
    {
        private readonly IConfiguration _configuration;
        private readonly string _sqlConnectionString;

        public LocalContextsModule(IConfiguration configuration, string sqlConnectionString)
        {
            _configuration = configuration;
            _sqlConnectionString = sqlConnectionString;
        }

        protected override void Load(ContainerBuilder builder)
        {
            builder.Register(x => new ConnectionFactory(_sqlConnectionString))
                .As<IConnectionFactory>()
                .InstancePerLifetimeScope();

            builder.RegisterAssemblyTypes(typeof(IntegrationEventConsumer).Assembly)
                    .AsClosedTypesOf(typeof(IConsumer<>));


            // builder.RegisterType<InsightsCacheRedis>()
                // .As<IInsightsCacheRedis>()
                // .InstancePerLifetimeScope();

            //builder.RegisterType<Repository>()
            //    .As<IRepository>()
            //    .InstancePerLifetimeScope();

            //builder.RegisterType<Queries>()
            //    .As<IQueries>()
            //    .InstancePerLifetimeScope();
        }
    }
}