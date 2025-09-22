using ApplicationLayer;
using ApplicationLayer.ServiceInterfaces;
using Microsoft.AspNetCore.Mvc;

namespace PresentationLayer.Controllers;
[ApiController]
[Route("api/[controller]")]
public class OrderController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrderController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrderDto>>> GetAllAsync()
    {
        var orders = await _orderService.GetAllOrdersAsync();
        if (orders == null) return NotFound("Orders is Empty");

        return Ok(orders);
    }

    [HttpGet("GetById")]
    public async Task<ActionResult<OrderDto>> GetByIdAsync(int id)
    {
        var order = await _orderService.GetByIdAsync(id);
        if (order == null) NotFound();

        return Ok(order);
    }
    
    [HttpGet("GetWithCars/{id}")]
    public async Task<ActionResult<IEnumerable<OrderDto>>> GetWithCarsAsync(int id)
    {
        var orders = await _orderService.GetByWithCarsAsync(id);
        if (!ModelState.IsValid) return NotFound("Orders is Empty");

        return Ok(orders);
    }

    [HttpPost]
    public async Task<ActionResult<OrderDto>> CreateAsync([FromForm]CreateOrderDto dto)
    {
        var order = await _orderService.CreateAsync(dto);
        if (!ModelState.IsValid) return BadRequest();

        return Ok(order);
    }

    [HttpPut]
    public async Task<ActionResult> UpdateAsync(int id,[FromForm] UpdateOrderDto dto)
    {
        var entity = await _orderService.UpdateAsync(id, dto);
        if (!entity) return BadRequest();
        return Accepted();
    }

    [HttpDelete]
    public async Task<ActionResult> DeleteAsync(int id)
    {
        var result = await _orderService.DeleteAsync(id);
        if (!result) return BadRequest();

        return Accepted();
    }
}