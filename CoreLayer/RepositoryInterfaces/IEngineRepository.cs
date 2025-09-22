using Car.Model.Models;

namespace Car.Model.Interfaces
{

    public interface IEngineRepository : IRepository<EngineModel>
    {
        Task<IEnumerable<EngineModel>> GetByFuelTypeAsync(string fuelType);
        Task<IEnumerable<EngineModel>> GetByPowerAsync(int frompower, int topower);
        Task<ICollection<EngineModel>> GetByIdsAsync(IEnumerable<int> ids);

    }
}