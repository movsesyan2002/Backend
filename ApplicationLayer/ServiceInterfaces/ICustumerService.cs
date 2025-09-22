using System.ComponentModel.DataAnnotations;

namespace ApplicationLayer.ServiceInterfaces;

public interface ICustumerService
{
    Task<IEnumerable<CustumerDto>> GetAllAsync();
    Task<CustumerDto> GetByIdAsync(int id);
    Task<CustumerDto> CreateCustumerAsync(CreateCustumerDto custumerDto);
    Task<bool> UpdateCustumerAsync(int id,UpdateCustumerDto updatedDto);
    Task<bool> DeleteCustumerAsync(int id);
    Task<CustumerDto> GetCustemerWithOrdersByIdAsync(int id);
    Task<CustumerDto> GetByPhoneNumber([Phone] string phonenumber);
    Task<CustumerDto> GetFullInfoAsync(int id);
    Task<IEnumerable<OrderDto>> GetAllOrdersAsync(int custumerId);
}