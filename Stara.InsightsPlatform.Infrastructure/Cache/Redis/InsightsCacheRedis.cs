using StackExchange.Redis;
using Stara.InsightsPlatform.Infrastructure.Cache.Interfaces;
using System.Text.Json;

namespace Stara.InsightsPlatform.Infrastructure.Cache.Redis
{
    public class InsightsCacheRedis : IInsightsCacheRedis
    {
        private readonly IDatabase _db;
        public InsightsCacheRedis(IConnectionMultiplexer redis)
        {
            _db = redis.GetDatabase();
        }


        public async Task<Dictionary<string, int>?> GetCachedInsightAsync(string station)
        {
            var data = await _db.StringGetAsync($"station:laststate:{station}");

            if (data.IsNullOrEmpty)
                return null;

            return JsonSerializer.Deserialize<Dictionary<string, int>>(data!);
        }


    }
}