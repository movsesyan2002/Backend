using ApplicationLayer.ServiceInterfaces;
using AutoMapper;
using Car.Model.Interfaces;
using Car.Model.Models;

namespace ApplicationLayer.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IMapper _mapper;

    public OrderService(IOrderRepository orderRepository, IMapper mapper)
    {
        _orderRepository = orderRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<OrderDto>> GetAllOrdersAsync()
        => _mapper.Map<IEnumerable<OrderDto>>(await _orderRepository.GetAlLAsync());

    public async Task<OrderDto?> GetByIdAsync(int id)
        => _mapper.Map<OrderDto>(await _orderRepository.GetByIdAsync(id));

    public async Task<OrderDto> CreateAsync(CreateOrderDto dto)
    {
        var entity = _mapper.Map<OrderModel>(dto);
        entity.OrderDate = DateTime.UtcNow;
        await _orderRepository.AddAsync(entity);
        var created = await _orderRepository.GetByIdAsync(entity.OrderId);
        return _mapper.Map<OrderDto>(entity);
    }

    public async Task<bool> UpdateAsync(int id, UpdateOrderDto dto)
    {
        var entity = await _orderRepository.GetByIdAsync(id);
        if (entity == null) return false;

        _mapper.Map(dto, entity);
        _orderRepository.Update(entity);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _orderRepository.GetByIdAsync(id);
        if (entity == null) return false;

        _orderRepository.Remove(entity);
        return true;
    }

    public async Task<IEnumerable<OrderDto>> GetByCustomerAsync(int customerId)
    {
        var result = await _orderRepository.GetOrdersByCustumerIDAsync(customerId);
        return _mapper.Map<IEnumerable<OrderDto>>(result);
    }

    public async Task<IEnumerable<OrderDto>> GetByWithCarsAsync(int orderId)
    {
        var result = await _orderRepository.GetOrdersByOrderIDAsync(orderId);
        return _mapper.Map<IEnumerable<OrderDto>>(result);
    }
}