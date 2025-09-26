using Microsoft.EntityFrameworkCore;

namespace Stara.InsightsPlatform.Infrastructure.Persistence.Repositories
{
    public class MachineClientsLocationRepository : IMachineClientsLocationRepository
    {
        private readonly InsightsPlatformDbContext _dbContext;
        public MachineClientsLocationRepository(InsightsPlatformDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<bool> CheckStationAsync(string station)
        {
            var existsPickup = await _dbContext.Station
                .AnyAsync(x => x.Id == station);

            var existsDropoff = await _dbContext.Station
                .AnyAsync(x => x.Id == station);

            return existsPickup && existsDropoff;
        }

        public async Task<bool> ValidateAsync(string station)
        {

            return true;
        }

        public async Task<bool> CheckAsync(string station)
        {


            return true;
        }
    }
}