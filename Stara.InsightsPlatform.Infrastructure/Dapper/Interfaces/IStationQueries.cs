namespace Stara.InsightsPlatform.Infrastructure.Dapper.Interfaces
{
    public interface IStationQueries
    {
        Task<string> GetData(string station);
    }
}