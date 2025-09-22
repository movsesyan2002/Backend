using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Car.Model.Models;

public class CustumerModel
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Surname { get; set; }
    [Phone]
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    
    public CustumerProfileModel? Profile { get; set; } // One -> one

    public virtual ICollection<OrderModel> Orders { get; set; } // One -> Many
}