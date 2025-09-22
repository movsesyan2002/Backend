namespace ApplicationLayer.ServiceInterfaces;

public interface ICustumerProfileService
{
    Task<IEnumerable<CustumerProfileDto>> GetAllAsync();
    Task<CustumerProfileDto?> GetByCustumerIdAsync(int custumerId);
    Task<CustumerProfileDto> CreateCustumerProfileAsync(CreateCustumerProfileDto custumerProfileDto);
    Task<bool> UpdateProfileDtoAsync(int id, UpdateCustumerProfileDto updatedProfile);
    Task<bool> DeleteProfileDtoAsync(int id);
}