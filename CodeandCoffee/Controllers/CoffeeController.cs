using CodeandCoffee.Models;
using CodeandCoffee.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace CodeandCoffee.Controllers
{
    public class CoffeeController : Controller
    {
        private readonly ICoffeeRepository _coffeeRepository;
        private readonly IOrderRepository _orderRepository;

        public CoffeeController(ICoffeeRepository coffeeRepository, IOrderRepository orderRepository)
        {
            _coffeeRepository = coffeeRepository;
            _orderRepository = orderRepository;
        }

        public async Task<IActionResult> Index()
        {
            var coffies = await _coffeeRepository.GetAllCoffees();

            // Get all orders for the current user (or all orders if you want)
            var userId = User.Identity.IsAuthenticated ? User.Identity.Name : "Anonymous";
            var userOrders = await _orderRepository.GetOrdersByUserId(userId); // You need this method in your repo

            // Sum all order prices
            decimal totalPrice = userOrders.Sum(order => order.TotalPrice);

            TempData["TotalPrice"] = totalPrice.ToString("F2"); // Format as needed
            return View(coffies);
        }

        public async Task<IActionResult> Details(int id)
        {
            var coffee = await _coffeeRepository.GetCoffeeById(id);

            if (coffee == null)
                return NotFound();

            return View(coffee);
        }

        public async Task<IActionResult> Orders()
        {
            var orders = await _orderRepository.GetAllOrders();
            return View(orders);
        }


        [HttpPost]
        public async Task<IActionResult> PlaceOrder(int CoffeeId, string SelectedSugarType, int SugarQuantity)
        {
            var coffee = await _coffeeRepository.GetCoffeeById(CoffeeId);
            if (coffee == null)
                return NotFound();

            // Calculate total price, example:
            decimal totalPrice = coffee.Price;

            // Add price for sugar quantity if needed, example (assume 0.1 per sugar unit)
            totalPrice += SugarQuantity * 0.1m;

            var order = new Order
            {
                CoffeeId = CoffeeId,
                SugarType = SelectedSugarType,
                SugarQuantity = SugarQuantity,
                TotalPrice = totalPrice,
                UserId = User.Identity.IsAuthenticated ? User.Identity.Name : "Anonymous"
            };

            await _orderRepository.PlaceOrder(order);

            TempData["SuccessMessage"] = "Your order was placed successfully!";
            TempData["TotalPrice"] = totalPrice.ToString();
            return RedirectToAction("Index");
        }
    }
}
