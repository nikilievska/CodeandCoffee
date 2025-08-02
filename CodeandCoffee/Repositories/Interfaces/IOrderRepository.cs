using CodeandCoffee.Models;

namespace CodeandCoffee.Repositories.Interfaces
{
    public interface IOrderRepository
    {
        Task PlaceOrder(Order order);
        Task<IEnumerable<Order>> GetAllOrders();
    }
}
