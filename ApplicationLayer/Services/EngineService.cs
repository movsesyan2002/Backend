using ApplicationLayer.ServiceInterfaces;
using AutoMapper;
using Car.Model.Interfaces;
using Car.Model.Models;

namespace ApplicationLayer.Services;

public class EngineService : IEngineService
{
    private readonly IEngineRepository _engineRepository;
    private readonly IMapper _mapper;

    public EngineService(IEngineRepository engineRepository, IMapper mapper)
    {
        _engineRepository = engineRepository;
        _mapper = mapper;
    }
    
    public async Task<IEnumerable<EngineDto>> GetAllAsync()
        => _mapper.Map<IEnumerable<EngineDto>>(await _engineRepository.GetAlLAsync());

    public async Task<EngineDto?> GetByIdAsync(int id)
        => _mapper.Map<EngineDto>(await _engineRepository.GetByIdAsync(id));


    public async Task<IEnumerable<EngineDto>> GetWithPowerRange(int start, int end)
    {
        return  _mapper.Map<IEnumerable<EngineDto>>(await _engineRepository.GetByPowerAsync(start, end));
    }



    public async Task<EngineDto> CreateEngineAsync(CreateEngine dto)
    {
        var engine = _mapper.Map<EngineModel>(dto);
        await _engineRepository.AddAsync(engine);
        return _mapper.Map<EngineDto>(engine);
    }

    public async Task<bool> UpdateEngineAsync(int id, UpdateEngine dto)
    {
        var engine = await _engineRepository.GetByIdAsync(id);
        if (engine == null) return false;

        _mapper.Map(dto, engine);
        _engineRepository.Update(engine);
        return true;
    }

    public async Task<bool> DeleteEngineAsync(int id)
    {
        var engine = await _engineRepository.GetByIdAsync(id);
        if (engine == null) return false;

        _engineRepository.Remove(engine);
        return true;
    }

    public async Task<IEnumerable<EngineDto>> GetByFuelTypeAsync(string fuelType)
    {
        var result = await _engineRepository.GetByFuelTypeAsync(fuelType);
        return _mapper.Map<IEnumerable<EngineDto>>(result);
    }
    
    
}