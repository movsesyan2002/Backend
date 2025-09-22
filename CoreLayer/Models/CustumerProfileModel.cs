using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Car.Model.Models;

public class CustumerProfileModel
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    public int CustumerId { get; set; }
    public CustumerModel? Custumer { get; set; }
    
    [EmailAddress]
    public string? Email { get; set; }
    
    [DataType(DataType.Date)]
    [Column(TypeName = "timestamp with time zone")]
    public DateTime BirthDay { get; set; }

}