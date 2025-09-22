using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Car.Model.Models;

public class OrderModel
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int OrderId { get; set; }
    
    public int CarId { get; set; }
    public CarModel? Car { get; set; }
    
    public int CustumerId { get; set; }
    public CustumerModel? Custumer { get; set; }
    
    [DataType(DataType.Date)]
    [Column(TypeName = "timestamp with time zone")] 
    public DateTime OrderDate { get; set; }
    public decimal Price { get; set; }
}