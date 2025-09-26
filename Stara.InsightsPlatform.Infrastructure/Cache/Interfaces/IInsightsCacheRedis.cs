namespace Stara.InsightsPlatform.Infrastructure.Cache.Interfaces
{
    public interface IInsightsCacheRedis
    {
        Task<Dictionary<string, int>?> GetCachedInsightAsync(string station);
    }
}