using System.ComponentModel.DataAnnotations;
using ApplicationLayer;
using ApplicationLayer.ServiceInterfaces;
using Microsoft.AspNetCore.Mvc;

namespace PresentationLayer.Controllers;
[ApiController]
[Route("api/[controller]")]
public class CustumerControllers : ControllerBase
{
    private readonly ICustumerService _custumerService;

    public CustumerControllers(ICustumerService custumerService)
    {
        _custumerService = custumerService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CustumerDto>>> GetAllAsync()
    {
        var result = await _custumerService.GetAllAsync();
        if (!ModelState.IsValid) return NotFound();
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CustumerDto>> GetByIdAsync(int id)
    {
        var result = await _custumerService.GetByIdAsync(id);
        if (!ModelState.IsValid) return NotFound();
        return Ok(result);
    }

    [HttpGet("Getorder/{id}")]
    public async Task<ActionResult<CustumerDto>> GetGetCustemerWithOrdersByIdAsync([FromForm] int id)
    {
        var result = await _custumerService.GetCustemerWithOrdersByIdAsync(id);
        if (!ModelState.IsValid) return NotFound();

        return Ok(result);
    }

    [HttpGet("PhoneNumber")]
    public async Task<ActionResult<CustumerDto>> GetByPhone([Phone] string phonenumber)
    {
        var result = await _custumerService.GetByPhoneNumber(phonenumber);
        if (!ModelState.IsValid) return NotFound();

        return Ok(result);
    }

    [HttpGet("GetFullInfo")]
    public async Task<ActionResult<CustumerDto>> GetFullInfo(int id)
    {
        var result = await _custumerService.GetFullInfoAsync(id);
        if (!ModelState.IsValid) return NotFound();

        return Ok(result);
    }

    [HttpGet("GetAllOlders")]
    public async Task<ActionResult<IEnumerable<OrderBriefDto>>> GetAllOlders(int custumerId)
    {
        var result = await _custumerService.GetAllOrdersAsync(custumerId);
        if (!ModelState.IsValid) return NotFound();

        return Ok(result);
    }
    [HttpPost]
    public async Task<ActionResult<CustumerDto>> CreateCustumer([FromForm] CreateCustumerDto dto)
    {
        var result = await _custumerService.CreateCustumerAsync(dto);
        if (!ModelState.IsValid) return BadRequest();
        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateCustumer(int id, [FromForm] UpdateCustumerDto dto)
    {
        var result = await _custumerService.UpdateCustumerAsync(id, dto);
        if (!result) return NotFound();
        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteCustumer(int id)
    {
        var result =await _custumerService.DeleteCustumerAsync(id);
        if (!result) return NotFound();
        return Accepted();
    }
    
    
}