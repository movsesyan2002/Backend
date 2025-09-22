using ApplicationLayer;
using ApplicationLayer.ServiceInterfaces;
using Microsoft.AspNetCore.Mvc;

namespace PresentationLayer.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CarsControllers : ControllerBase
{
    private readonly ICarService _carService;

    public CarsControllers(ICarService carservice)
    {
        _carService = carservice;
    }

    [HttpGet]
    public async Task<ActionResult<CarDto>> GetAll()
    {
        return Ok(await _carService.GetAllAsync());
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<CarDto>> GetByIdAsync(int id)
    {
        return Ok(await _carService.GetByAsync(id));
    }

    [HttpGet("byyear/{start:int}/{end:int}")]
    public async Task<ActionResult<CarDto>> GetByYearAsync(int start, int end)
    {
        if (start > end)
        {
            return BadRequest("started cannot big from ended");
        }

        return Ok(await _carService.GetByYearRangeAsync(start, end));

    }

    [HttpGet("GetWithEngines")]
    public async Task<ActionResult<CarDto>> GetWithEngines()
    {
        var cars = await _carService.GetCarsWithEnginesAsync();
        if (!ModelState.IsValid) return BadRequest();

        return Ok(cars);
    }
    
    [HttpPost]
    public async Task<IActionResult> Create([FromForm] CreateCarDto dto)
    {
        var result = await _carService.CreateAsync(dto);
        if (result == null) return BadRequest();
        return Accepted(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromForm] UpdateCarDto dto)
    {
        var result =await _carService.UpdateCarAsync( id, dto);
        if (result == false) return BadRequest();
        return NoContent();
    }
    
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _carService.DeleteAsync(id);
        return NoContent();
    }
}