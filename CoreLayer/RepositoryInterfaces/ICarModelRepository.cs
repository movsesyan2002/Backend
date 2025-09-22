using System.Collections.Generic;
using Car.Model.Models;

namespace Car.Model.Interfaces
{
    public interface ICarModelRepository : IRepository<CarModel>
    {
        Task<IEnumerable<CarModel>> GetAlLAsyncByBrand(string brandname);
        Task<IEnumerable<CarModel>> GetAlLAsyncByBrand(string brandname, string modelname);
        Task<IEnumerable<CarModel>> GetByYearRangeAsync(int fromyear, int toyear);
        Task<IEnumerable<CarModel>> GetCarsWithEnginesAsync();
    }
    
}