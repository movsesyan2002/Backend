namespace ApplicationLayer.ServiceInterfaces;

public interface IEngineService
{
    Task<IEnumerable<EngineDto>> GetAllAsync();
    Task<EngineDto> GetByIdAsync(int id);
    Task<IEnumerable<EngineDto>> GetWithPowerRange(int start, int end);
    Task<EngineDto> CreateEngineAsync(CreateEngine engineDto);
    Task<bool> UpdateEngineAsync(int id, UpdateEngine engineDto);
    Task<bool> DeleteEngineAsync(int id);

    Task<IEnumerable<EngineDto>> GetByFuelTypeAsync(string fueltype);
}