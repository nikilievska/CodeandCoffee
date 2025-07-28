using CodeandCoffee.Repositories.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CodeandCoffee.Controllers
{
    public class CoffeeController : Controller
    {
        private readonly ICoffeeRepository _coffeeRepository;

        public CoffeeController(ICoffeeRepository coffeeRepository)
        {
            _coffeeRepository = coffeeRepository;
        }

        public async Task<IActionResult> Index()
        {
            var coffies = await _coffeeRepository.GetAllCoffees();
            return View(coffies);
        }
        public async Task<IActionResult> Details(int id)
        {
            var coffee = await _coffeeRepository.GetCoffeeById(id);

            if (coffee == null)
                return NotFound();

            return View(coffee);
        }


    }
}
