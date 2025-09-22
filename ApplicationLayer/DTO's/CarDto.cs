using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ApplicationLayer;

public class CarDto
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? ModelName { get; set; }
    public string? Vin { get; set; }
    public string? Color { get; set; }
    public decimal Price { get; set; }
    [DataType(DataType.Date)]
    public DateTime Year { get; set; }
    public IEnumerable<EngineBriefDto> EngineBriefDtos { get; set; }
}

public class CreateCarDto
{
    [Required]
    public string? Name { get; set; }
    [Required]
    public string? ModelName { get; set; }
    [Required]
    public string? Vin { get; set; }
    [Required]
    public decimal Price { get; set; }
    [Required]
    public string? Color { get; set; }

    [DataType(DataType.Date)]
    public DateTime Year { get; set; }
    [Required]
    public IEnumerable<int>? Engines { get; set; }
}

public class UpdateCarDto
{
    
    [DefaultValue("")]
    public decimal Price { get; set; }
    public IEnumerable<int>? EngineIds { get; set; }
}