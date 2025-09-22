using System.ComponentModel.DataAnnotations;
using ApplicationLayer.ServiceInterfaces;
using AutoMapper;
using Car.Model.Interfaces;
using Car.Model.Models;

namespace ApplicationLayer.Services;

public class CustumerService : ICustumerService
{
    private readonly ICustumerRepository _custumerRepository;
    private readonly IOrderRepository _orderRepository;
    private readonly IMapper _mapper;
    
    public CustumerService(ICustumerRepository customerRepository,
        IOrderRepository orderRepository,
        IMapper mapper)
    {
        _custumerRepository = customerRepository;
        _orderRepository = orderRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<CustumerDto>> GetAllAsync()
    {
        var custumers = await _custumerRepository.GetAlLAsync();
        return _mapper.Map<IEnumerable<CustumerDto>>(custumers);
    }

    public async Task<CustumerDto> GetByIdAsync(int id)
    {
        var custumer = await _custumerRepository.GetByIdAsync(id);
        return _mapper.Map<CustumerDto>(custumer);
    }

    public async Task<CustumerDto> GetCustemerWithOrdersByIdAsync(int id)
    {
        var custumers = await _custumerRepository.GetCustemerOrdersByIdAsync(id);
        return _mapper.Map<CustumerDto>(custumers);
    }
    
    public async Task<CustumerDto> GetByPhoneNumber([Phone] string phonenumber)
    {
        var custumer = await _custumerRepository.GetByPhone(phonenumber);
        return _mapper.Map<CustumerDto>(custumer);
    }

    public async Task<CustumerDto> GetFullInfoAsync(int id)
    {
        var custumer = await _custumerRepository.GetFullInfoAsync(id);
        return _mapper.Map<CustumerDto>(custumer);
    }
    public async Task<CustumerDto> CreateCustumerAsync(CreateCustumerDto custumerDto)
    {
        var custumer = _mapper.Map<CustumerModel>(custumerDto);
        await _custumerRepository.AddAsync(custumer);
        return _mapper.Map<CustumerDto>(custumer);
    }

    public async Task<bool> UpdateCustumerAsync(int id,UpdateCustumerDto updatedDto)
    {
        var custumer = await _custumerRepository.GetByIdAsync(id);
        if (custumer == null) return false;
        
        if (updatedDto.Name != null) custumer.Name = updatedDto.Name;
        if (updatedDto.Surname != null) custumer.Surname = updatedDto.Surname;
        if (updatedDto.Phonenumber != null) custumer.PhoneNumber = updatedDto.Phonenumber;
        if (updatedDto.Address != null) custumer.Address = updatedDto.Address;

        _custumerRepository.Update(custumer);
        return true;
    }

    public async Task<bool> DeleteCustumerAsync(int id)
    {
        var custumer = await _custumerRepository.GetByIdAsync(id);
        if (custumer == null) return false;
        
        _custumerRepository.Remove(custumer);
        return true;
    }

    public async Task<IEnumerable<OrderDto>> GetAllOrdersAsync(int custumerId)
    {
        var orders = await _orderRepository.GetOrdersByCustumerIDAsync(custumerId);
        return _mapper.Map<IEnumerable<OrderDto>>(orders);
    }
}