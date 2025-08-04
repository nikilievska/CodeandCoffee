using CodeandCoffee.Models;
using CodeandCoffee.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CodeandCoffee.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ICoffeeRepository _coffeeRepository;
        private readonly IOrderRepository _orderRepository;

        public HomeController(ILogger<HomeController> logger, ICoffeeRepository coffeeRepository, IOrderRepository orderRepository)
        {
            _logger = logger;
            _coffeeRepository = coffeeRepository;
            _orderRepository = orderRepository;
        }

        public async Task<IActionResult> Index()
        {
            IEnumerable<Coffee> coffees = await _coffeeRepository.GetAllCoffees();

            var userId = User.Identity.IsAuthenticated ? User.Identity.Name : "Anonymous";
            var userOrders = await _orderRepository.GetOrdersByUserId(userId);

            decimal totalPrice = userOrders.Sum(order => order.TotalPrice);

            TempData["TotalPrice"] = totalPrice.ToString("F2");

            return View(coffees);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
