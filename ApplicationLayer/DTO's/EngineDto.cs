using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ApplicationLayer;

public class EngineDto
{
    public int Id { get; set; }
    public string? EngineCode { get; set; }
    public int PowerHp { get; set; }
    public string? FuelType { get; set; }
}

public class CreateEngine
{
    [DefaultValue("")]
    [Required]
    public string? EngineCode { get; set; }
    [DefaultValue("")]
    [Required]
    public int PowerHp { get; set; }
    [DefaultValue("")]
    [Required]
    public string? FuelType { get; set; }
}

public class UpdateEngine
{
    [DefaultValue("")]
    public string? EngineCode { get; set; }
    [DefaultValue("")]
    public int PowerHp { get; set; }
    [DefaultValue("")]
    public string? FuelType { get; set; }
}

public class EngineBriefDto
{
    public int Id { get; set; }
    public string? EngineCode { get; set; }
}