
namespace Stara.InsightsPlatform.Infrastructure.Persistence.Repositories
{
    public interface IMachineClientsLocationRepository
    {
        Task<bool> CheckStationAsync(string station);
        Task<bool> ValidateAsync(string station);
        Task<bool> CheckAsync(string station);
    }
}