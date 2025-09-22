using Car.Model;
using Car.Model.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repository;

public class CarRepository : Repository<CarModel>, ICarModelRepository
{
    public CarRepository(CarShowRoomDbContext context) : base(context){}

    public async Task<IEnumerable<CarModel>> GetAlLAsyncByBrand(string brandname)
    {
        
        return await _context.Cars.Where(c => c.Name == brandname).ToListAsync() ;
    }
    
    public async Task<IEnumerable<CarModel>> GetAlLAsyncByBrand(string brandname, string modelname)
    {
        return await _context.Cars.Where(c => c.Name == brandname || c.ModelName == modelname).ToListAsync();
    }

    public async Task<IEnumerable<CarModel>> GetByYearRangeAsync(int fromyear, int toyear)
    {
        return await _context.Cars.
            Where(c => c.Year.Year >= fromyear && c.Year.Year <= toyear)
            .ToListAsync();
    }

    public async Task<IEnumerable<CarModel>> GetCarsWithEnginesAsync()
    {
        return await _context.Cars.Include(e => e.Engines)
            .ToListAsync();
    }
}