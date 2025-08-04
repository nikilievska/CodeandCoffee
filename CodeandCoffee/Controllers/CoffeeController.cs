using CodeandCoffee.Models;
using CodeandCoffee.Repositories.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace CodeandCoffee.Controllers
{
    public class CoffeeController : Controller
    {
        private readonly ICoffeeRepository _coffeeRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public CoffeeController(ICoffeeRepository coffeeRepository, IOrderRepository orderRepository, IWebHostEnvironment webHostEnvironment)
        {
            _coffeeRepository = coffeeRepository;
            _orderRepository = orderRepository;
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task<IActionResult> Index(string searchString)
        {
            var coffies = await _coffeeRepository.GetAllCoffees();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                coffies = coffies.
                Where(c => c.Name.Contains(searchString, StringComparison.OrdinalIgnoreCase)
                || (c.Description != null &&
                c.Description.Contains(searchString, StringComparison.OrdinalIgnoreCase)))
            .ToList();
            }

            var userId = User.Identity.IsAuthenticated ? User.Identity.Name : "Anonymous";
            var userOrders = await _orderRepository.GetOrdersByUserId(userId);

            decimal totalPrice = userOrders.Sum(order => order.TotalPrice);

            TempData["TotalPrice"] = totalPrice.ToString("F2");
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

        public IActionResult Create()
        {
            return View();
        }

        public async Task<IActionResult> Edit(int id)
        {
            var coffee = await _coffeeRepository.GetCoffeeById(id);
            if (coffee == null)
                return NotFound();

            return View(coffee);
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Coffee coffee, IFormFile? ImageFile)
        {
            if (ImageFile != null && ImageFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
                Directory.CreateDirectory(uploadsFolder); 

                var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(ImageFile.FileName);
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await ImageFile.CopyToAsync(stream);
                }

                coffee.ImagePath = "/images/" + uniqueFileName;
            }
            else
            {
                coffee.ImagePath = ""; 
            }

            try
            {
                await _coffeeRepository.Create(coffee);
                Console.WriteLine("Coffee saved successfully.");
                TempData["SuccessMessage"] = "Coffee added successfully!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving coffee: {ex.Message}");
                return View(coffee);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            _coffeeRepository.Delete(id);
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Coffee coffee, IFormFile? ImageFile)
        {
            // Get the current coffee from DB
            var dbCoffee = await _coffeeRepository.GetCoffeeById(coffee.Id);
            if (dbCoffee == null)
                return NotFound();

            // Update fields
            dbCoffee.Name = coffee.Name;
            dbCoffee.Description = coffee.Description;
            dbCoffee.Price = coffee.Price;

            if (ImageFile != null && ImageFile.Length > 0)
            {
                var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
                Directory.CreateDirectory(uploadPath);

                var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(ImageFile.FileName);
                var filePath = Path.Combine(uploadPath, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                    await ImageFile.CopyToAsync(stream);

                dbCoffee.ImagePath = "/images/" + uniqueFileName;
            }

            try
            {
                await _coffeeRepository.UpdateCoffee(dbCoffee); 
                TempData["SuccessMessage"] = "Coffee updated successfully!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while updating the coffee.");
                return View(coffee);
            }
        }

    }
}
