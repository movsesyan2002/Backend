using ApplicationLayer;
using ApplicationLayer.ServiceInterfaces;
using Microsoft.AspNetCore.Mvc;

namespace PresentationLayer.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EngineController : ControllerBase
{
    private readonly IEngineService _engineService;

    public EngineController(IEngineService engineService)
    {
        _engineService = engineService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EngineDto>>> GetAllAsync()
    {
        var engines = await _engineService.GetAllAsync();
        if (engines == null) return NotFound();

        return Ok(engines);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<EngineDto>> GetEngineByIdAsync([FromForm] int id)
    {
        var engine = await _engineService.GetByIdAsync(id);
        if (engine == null) return NotFound();

        return Ok(engine);
    }

    [HttpGet("GetWithFuelType/{fueltype}")]
    public async Task<ActionResult<IEnumerable<EngineDto>>> GetEnginesWithFuelType(string fueltype)
    {
        var engines = await _engineService.GetByFuelTypeAsync(fueltype);
        if (engines == null) return NotFound("Fuel type existed");

        return Ok(engines);
    }
    
    [HttpGet("GetWithPower/{start:int}/{end:int}")]
    public async Task<ActionResult<IEnumerable<EngineDto>>> GetEnginesWithPowerRange(int start, int end)
    {
        var engines = await _engineService.GetWithPowerRange(start,end);
        if (engines == null) return NotFound("No Cars with this Power Range");

        return Ok(engines);
    }

    [HttpPost]
    public async Task<ActionResult<EngineDto>> CreateEngine([FromForm] CreateEngine dto)
    {
        var engine = await _engineService.CreateEngineAsync(dto);
        if (engine == null) return BadRequest();

        return Ok(engine);
    }
    
    [HttpPut]
    public async Task<ActionResult<EngineDto>> UpdateEngine([FromForm] int id,[FromForm] UpdateEngine dto)
    {
        var engine = await _engineService.UpdateEngineAsync(id, dto);
        if (engine == false) return BadRequest();

        return Ok(engine);
    }
    
    [HttpDelete]
    public async Task<ActionResult<EngineDto>> DeleteEngine([FromForm] int id)
    {
        var engine = await _engineService.DeleteEngineAsync(id);
        if (engine == false) return BadRequest();

        return Ok(engine);
    }
}