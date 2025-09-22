using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ApplicationLayer;

public class CustumerDto
{
    public int Id { get; set; }
    
    public string? Name { get; set; }
    public string? Surname { get; set; }
    [Phone]
    public string? Phonenumber { get; set; }
    public string? Address { get; set; }
    public IEnumerable<OrderBriefDto> Orders { get; set; } 
}

public class CreateCustumerDto
{
    public string? Name { get; set; }
    public string? Surname { get; set; }
    [Phone]
    public string? Phonenumber { get; set; }
    public string? Address { get; set; }
}

public class UpdateCustumerDto
{
    [DefaultValue("")]
    public string? Name { get; set; }
    [DefaultValue("")]
    public string? Surname { get; set; }
    [DefaultValue("")]
    [Phone]
    public string? Phonenumber { get; set; }
    [DefaultValue("")]
    public string? Address { get; set; }
}