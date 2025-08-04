using CodeandCoffee.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CodeandCoffee.Controllers
{
    public class AdminOrderController : Controller
    {
        private readonly IOrderRepository _orderRepository;

        public AdminOrderController(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public async Task<IActionResult> AllOrders()
        {
            var allOrders = await _orderRepository.GetAllOrders();
            ViewBag.TotalPrice = allOrders.Sum(o => o.TotalPrice);
            return View(allOrders);
        }
    }
}
