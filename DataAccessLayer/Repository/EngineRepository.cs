using Car.Model.Interfaces;
using Car.Model.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repository;

public class EngineRepository : Repository<EngineModel> , IEngineRepository
{
    public EngineRepository(CarShowRoomDbContext context) : base(context) {}

    public async Task<IEnumerable<EngineModel>> GetByFuelTypeAsync(string fuelType)
    {
        return await _context.Engines.
            Where(e => e.FuelType == fuelType).
            ToListAsync();
    }

    public async Task<IEnumerable<EngineModel>> GetByPowerAsync(int frompower, int topower)
    {
        return await _context.Engines.
            Where(e => e.PowerHp >= frompower && e.PowerHp <= topower).
            ToListAsync();
    }

   
    public async Task<ICollection<EngineModel>> GetByIdsAsync(IEnumerable<int> ids) {
        return await _context.Engines
            .Where(e => ids.Contains(e.EngineId))
            .ToListAsync();
    }
    

    
    
    
}