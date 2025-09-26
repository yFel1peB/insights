using Microsoft.EntityFrameworkCore;
using Stara.InsightsPlatform.Core.Entities;

namespace Stara.InsightsPlatform.Infrastructure.Persistence
{
    public class InsightsPlatformDbContext : DbContext
    {
        public InsightsPlatformDbContext(DbContextOptions<InsightsPlatformDbContext> options) : base(options)
        {

        }
        // 1. dotnet ef migrations add NomeDaMigration -p ./Stara.Insights.Infrastructure -s ./Stara.InsightsPlatform.API
        // 2. dotnet ef database update -p ./Stara.InsightsPlatform.API
        public DbSet<MyEntity> Station { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder
                .Entity<MyEntity>(x =>
                {
                    x.HasKey(x => x.Id);
                });

            base.OnModelCreating(builder);
        }
    }
}