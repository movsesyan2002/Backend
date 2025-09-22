namespace ApplicationLayer.ServiceInterfaces;

public interface ICarService
{
    Task<IEnumerable<CarDto>> GetAllAsync();
    Task<CarDto?> GetByAsync(int id);
    Task<IEnumerable<CarDto>> GetByBrandAsync(string brandname);
    Task<IEnumerable<CarDto>> GetByBrandAsync(string brandname, string modelname);
    Task<IEnumerable<CarDto>> GetByYearRangeAsync(int fromyear, int toyear);
    Task<IEnumerable<CarDto>> GetCarsWithEnginesAsync();
    Task<CarDto> CreateAsync(CreateCarDto dto);
    Task<bool> UpdateCarAsync(int id, UpdateCarDto uptadet);
    Task<bool> DeleteAsync(int id);
}