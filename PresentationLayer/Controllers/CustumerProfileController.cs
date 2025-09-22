using ApplicationLayer;
using ApplicationLayer.ServiceInterfaces;
using Microsoft.AspNetCore.Mvc;

namespace PresentationLayer.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustumerProfileController : ControllerBase
{
    private readonly ICustumerProfileService _custumerService;

    public CustumerProfileController(ICustumerProfileService custumerService)
    {
        _custumerService = custumerService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CustumerProfileDto>>> GetAllAsync()
    {
        var result = await _custumerService.GetAllAsync();
        if (!ModelState.IsValid) return NotFound("Is Empty");
    
        return Ok(result);
        
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<CustumerProfileDto>> GetByIdAsync(int id)
    {
        var result = await _custumerService.GetByCustumerIdAsync(id);
        if (result == null) return NotFound("No profile in this Id");
    
        return Ok(result);
        
    }
    
    [HttpPost]
    public async Task<ActionResult<CustumerProfileDto>> Create([FromForm] CreateCustumerProfileDto dto)
    {
    
        var created = await _custumerService.CreateCustumerProfileAsync(dto);
        if (!ModelState.IsValid) return BadRequest();
        
        return Ok(created);
    }
    
    [HttpPut("{id}")]
    public async Task<ActionResult> Update(int id, [FromForm] UpdateCustumerProfileDto dto)
    {
        var updated = await _custumerService.UpdateProfileDtoAsync(id, dto);
        if (!updated) return NotFound();
    
        return NoContent();
    }
    
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var removed = await _custumerService.DeleteProfileDtoAsync(id);
        if (!removed) return NotFound();
        return NoContent();
    }
    
}