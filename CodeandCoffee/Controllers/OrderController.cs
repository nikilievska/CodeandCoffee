using CodeandCoffee.Models;
using CodeandCoffee.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Linq;

public class OrderController : Controller
{
    private readonly IOrderRepository _orderRepository;

    public OrderController(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<IActionResult> MyOrders()
    {
        var userId = User.Identity.IsAuthenticated ? User.Identity.Name : "Anonymous";
        var orders = await _orderRepository.GetOrdersByUserId(userId);
        ViewBag.TotalPrice = orders.Sum(o => o.TotalPrice);
        return View(orders);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteOrder(int id)
    {
        var userId = User.Identity.IsAuthenticated ? User.Identity.Name : "Anonymous";
        var orders = await _orderRepository.GetOrdersByUserId(userId);
        var orderToDelete = orders.FirstOrDefault(o => o.Id == id);

        if (orderToDelete != null)
        {
            await _orderRepository.DeleteOrder(id);
        }

        return RedirectToAction("MyOrders");
    }
}
