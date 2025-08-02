using CodeandCoffee.Models;
using CodeandCoffee.Repositories.Interfaces;
using CodeandCoffee.Data;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace CodeandCoffee.Repositories.Implementations
{
    public class OrderRepository : IOrderRepository
    {
        private readonly ApplicationDbContext _context;

        public OrderRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task PlaceOrder(Order order)
        {
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Order>> GetAllOrders()
        {
            return await _context.Orders.Include(o => o.Coffee).ToListAsync();
        }

    }
}
