using ApplicationLayer.ServiceInterfaces;
using AutoMapper;
using Car.Model;
using Car.Model.Interfaces;

namespace ApplicationLayer.Services;

public class CarService : ICarService
{
    private readonly ICarModelRepository _carModelRepository;
    private readonly IEngineRepository _engineRepository;
    private IMapper _mapper;

    public CarService(ICarModelRepository carModelRepository, IEngineRepository engineRepository,
        IMapper mapper)
    {
        _carModelRepository = carModelRepository;
        _engineRepository = engineRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<CarDto>> GetAllAsync()
    {
        var cars = await _carModelRepository.GetAlLAsync();
        return _mapper.Map<IEnumerable<CarDto>>(cars);
    }

    public async Task<CarDto?> GetByAsync(int id)
    {
        var car = await _carModelRepository.GetByIdAsync(id);
        return car == null ? null : _mapper.Map<CarDto>(car);
    }

    public async Task<IEnumerable<CarDto>> GetByBrandAsync(string brandname)
    {
        var cars = await _carModelRepository.GetAlLAsyncByBrand(brandname);
        return _mapper.Map<IEnumerable<CarDto>>(cars);
    }
    
    public async Task<IEnumerable<CarDto>> GetByBrandAsync(string brandname,string modelname)
    {
        var cars = await _carModelRepository.GetAlLAsyncByBrand(brandname, modelname);
        return _mapper.Map<IEnumerable<CarDto>>(cars);
    }

    public async Task<IEnumerable<CarDto>> GetByYearRangeAsync(int fromyear, int toyear)
    {
        var cars = await _carModelRepository.GetByYearRangeAsync(fromyear, toyear);
        return _mapper.Map<IEnumerable<CarDto>>(cars);
    }

    public async Task<IEnumerable<CarDto>> GetCarsWithEnginesAsync()
    {
        var cars = await _carModelRepository.GetCarsWithEnginesAsync();
        return _mapper.Map<IEnumerable<CarDto>>(cars);
    }
    
    public async Task<CarDto> CreateAsync(CreateCarDto dto)
    {
        var entity = _mapper.Map<CarModel>(dto);

        if (dto.Engines is not null && dto.Engines.Any())
        {
            entity.Engines = await _engineRepository.GetByIdsAsync(dto.Engines);
        }

        await _carModelRepository.AddAsync(entity);
        return _mapper.Map<CarDto>(entity);
    }

    public async Task<bool> UpdateCarAsync(int id, UpdateCarDto updated)
    {
        var car = await _carModelRepository.GetByIdAsync(id);
        if (car == null) return false;

        _mapper.Map(updated, car); 

        if (updated.EngineIds is not null)
        {
            car.Engines = await _engineRepository.GetByIdsAsync(updated.EngineIds);
        }

        _carModelRepository.Update(car);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var car = await _carModelRepository.GetByIdAsync(id);
        if (car == null) return false;

        _carModelRepository.Remove(car);
        return true;
    }
    
    
}