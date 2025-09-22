namespace ApplicationLayer.ServiceInterfaces;

public interface IOrderService
{
    Task<IEnumerable<OrderDto>> GetByWithCarsAsync(int orderId);
    Task<IEnumerable<OrderDto>> GetAllOrdersAsync();
    Task<OrderDto> GetByIdAsync(int id);
    Task<OrderDto> CreateAsync(CreateOrderDto createdDto);
    Task<bool> UpdateAsync(int id, UpdateOrderDto updatedDto);
    Task<bool> DeleteAsync(int id);
}