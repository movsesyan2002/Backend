using System.ComponentModel.DataAnnotations;

namespace ApplicationLayer;

public class OrderDto
{
    public int Id { get; set; }
    [DataType(DataType.Date)]
    public DateTime OrderDate { get; set; }
    public decimal Price { get; set; }
    public int CustumerId { get; set; }
    public int CarId { get; set; }
    public CarBriefDto? Car { get; set; }

}

public class CreateOrderDto
{
    public int CustumerId { get; set; }
    public int CarId { get; set; }
    [DataType(DataType.Date)]
    public DateTime OrderDate { get; set; }
    public decimal Price { get; set; }
    public IEnumerable<int>? EngineIds { get; set; }
}

public class UpdateOrderDto
{
    public decimal Price { get; set; }
}

public class OrderBriefDto
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalPrice { get; set; }
}

public class CarBriefDto
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string Brand { get; set; } = default!;
}