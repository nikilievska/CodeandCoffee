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
            var coffees = await _coffeeRepository.GetAllCoffees();

            // Get current user role - adjust this as per your auth logic
            string selectedRole = "Anonymous";

            if (User.Identity.IsAuthenticated)
            {
                var user = User; // or use UserManager if injected and available
                                 // You need to inject UserManager<IdentityUser> in your controller if you want to get roles from DB.
                                 // For now, you can just use User.IsInRole or pass the role from elsewhere.

                if (User.IsInRole("Admin"))
                {
                    selectedRole = "Admin";
                }
                else if (User.IsInRole("User"))
                {
                    selectedRole = "User";
                }
            }

            var viewModel = new CoffeeViewModel
            {
                Coffees = coffees.ToList(),
                SelectedRole = selectedRole
            };

            var userId = User.Identity.IsAuthenticated ? User.Identity.Name : "Anonymous";
            var userOrders = await _orderRepository.GetOrdersByUserId(userId);

            decimal totalPrice = userOrders.Sum(order => order.TotalPrice);
            TempData["TotalPrice"] = totalPrice.ToString("F2");

            return View(viewModel);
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
