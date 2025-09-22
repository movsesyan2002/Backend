using Car.Model.Models;

namespace Car.Model.Interfaces
{

    public interface IOrderRepository : IRepository<OrderModel>
    {
        Task<IEnumerable<OrderModel>> GetOrdersByCustumerIDAsync(int custumerId);
        Task<IEnumerable<OrderModel>> GetOrdersByDateRange(DateTime fromdate, DateTime todate);
        Task<IEnumerable<OrderModel>> GetOrdersByOrderIDAsync(int orderId);
    }

  
}