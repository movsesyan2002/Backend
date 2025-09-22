using System.ComponentModel.DataAnnotations;

namespace ApplicationLayer;

public class CustumerProfileDto
{
    public int Id { get; set; }
    
    public int CustumerId { get; set; } 

    [EmailAddress]
    public string? Email { get; set; }
    [DataType(DataType.Date)]
    public DateTime Birthday { get; set; }
}

public class CreateCustumerProfileDto
{
    public int CustumerId { get; set; }  

    [EmailAddress]
    public string? Email { get; set; }
    [DataType(DataType.Date)]
    public DateTime Birthday { get; set; }
}

public class UpdateCustumerProfileDto
{
    [EmailAddress]
    public string? Email { get; set; }
    [DataType(DataType.Date)]
    public DateTime Birthday { get; set; }
}