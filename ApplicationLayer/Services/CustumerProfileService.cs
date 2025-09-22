using ApplicationLayer.ServiceInterfaces;
using AutoMapper;
using Car.Model.Interfaces;
using Car.Model.Models;

namespace ApplicationLayer.Services;

public class CustumerProfileService : ICustumerProfileService
{
    private readonly ICustumerProfileRepository _profileRepository;
    private readonly IMapper _mapper;

    public CustumerProfileService(
        ICustumerProfileRepository profileRepository,
        IMapper mapper)
    {
        _profileRepository = profileRepository;
        _mapper = mapper;
    }

    public async Task<CustumerProfileDto?> GetByCustumerIdAsync(int id)
    {
        var entity = await _profileRepository.GetByIdAsync(id);
        return _mapper.Map<CustumerProfileDto>(entity);
    }

    public async Task<IEnumerable<CustumerProfileDto>> GetAllAsync()
    {
        var profiles = await _profileRepository.GetAlLAsync();
        return _mapper.Map<IEnumerable<CustumerProfileDto>>(profiles);
    }

    public async Task<CustumerProfileDto> CreateCustumerProfileAsync(CreateCustumerProfileDto dto)
    {
        var entity = _mapper.Map<CustumerProfileModel>(dto);
        entity.BirthDay = DateTime.SpecifyKind(entity.BirthDay, DateTimeKind.Utc);

        await _profileRepository.AddAsync(entity);
        return _mapper.Map<CustumerProfileDto>(entity);
    }

    public async Task<bool> UpdateProfileDtoAsync(int id, UpdateCustumerProfileDto dto)
    {
        var entity = await _profileRepository.GetByIdAsync(id);
        if (entity == null) return false;

        _mapper.Map(dto, entity);
        entity.BirthDay = DateTime.SpecifyKind(entity.BirthDay, DateTimeKind.Utc);
        _profileRepository.Update(entity);
        return true;
    }

    public async Task<bool> DeleteProfileDtoAsync(int id)
    {
        var entity = await _profileRepository.GetByIdAsync(id);
        if (entity == null) return false;

        _profileRepository.Remove(entity);
        return true;
    }

}