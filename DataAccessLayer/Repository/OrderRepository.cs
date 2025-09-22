using Car.Model.Interfaces;
using Car.Model.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repository;

public class OrderRepository : Repository<OrderModel>, IOrderRepository
{
    public OrderRepository(CarShowRoomDbContext context) : base(context) {}

    public async Task<IEnumerable<OrderModel>> GetOrdersByCustumerIDAsync(int custumerId)
    {
        return await _context.Orders
            .Where(o => o.CustumerId == custumerId)
            .Include(o => o.Car).ToListAsync();
    }
    
    public async Task<IEnumerable<OrderModel>> GetOrdersByOrderIDAsync(int orderId)
    {
        return await _context.Orders
            .Where(o => o.OrderId == orderId)
            .Include(o => o.Car).ToListAsync();
    }
    
    public async Task<IEnumerable<OrderModel>> GetOrdersByDateRange(DateTime fromdate, DateTime todate)
    {
        return await _context.Orders.Include(c => c.Car).Include(c => c.Custumer)
            .Where(o => o.OrderDate >= fromdate && o.OrderDate <= todate).ToListAsync();
    }

    
    
}