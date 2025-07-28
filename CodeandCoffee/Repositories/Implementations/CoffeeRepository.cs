using CodeandCoffee.Data;
using CodeandCoffee.Models;
using CodeandCoffee.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;

namespace CodeandCoffee.Repositories.Implementations
{
    public class CoffeeRepository : ICoffeeRepository
    {
        private readonly ApplicationDbContext _context;

        public CoffeeRepository(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<IEnumerable<Coffee>> GetAllCoffees()
        {
            return await _context.Coffies.ToListAsync();
        }


        public async Task<Coffee> GetCoffeeById(int id)
        {
            return await _context.Coffies
            .Include(c => c.CoffeeIngredients)
                .ThenInclude(ci => ci.Ingredient)
            .FirstOrDefaultAsync(c => c.Id == id);
        }

        //public async Task AddCoffee(Coffee coffee)
        //{
        //    _context.Coffies.Add(coffee);
        //    await _context.SaveChangesAsync();
        //}

        //public async Task<IEnumerable<Coffee>> GetCoffiesByType(int coffeeTypeId)
        //{
        //    return await _context.Coffies
        //        .Where(b => b.BurgerTypeId == burgerTypeId)
        //        .Include(b => b.BurgerType)
        //        .ToListAsync();
        //}
        //public async Task Delete(int id)
        //{
        //    var deleteCoffee = _context.Coffies.Find(id);
        //    _context.Coffies.Remove(deleteCoffee);
        //    await _context.SaveChangesAsync();
        //}



        //public async Task UpdateCoffee(Coffee coffee)
        //{
        //    var existingBurger = await _context.Coffies
        //        .Include(b => b.BurgerIngredients)
        //        .FirstOrDefaultAsync(b => b.Id == burger.Id);

        //    if (existingBurger != null)
        //    {
        //        // Update scalar properties
        //        existingBurger.Name = burger.Name;
        //        existingBurger.Price = burger.Price;
        //        existingBurger.Description = burger.Description;
        //        existingBurger.BurgerTypeId = burger.BurgerTypeId;
        //        existingBurger.ImagePath = burger.ImagePath;

        //        // Update ingredients
        //        _context.burgerIngredients.RemoveRange(existingBurger.BurgerIngredients); // Remove old ingredients
        //        foreach (var ingredient in burger.BurgerIngredients)
        //        {
        //            existingBurger.BurgerIngredients.Add(new BurgerIngredient
        //            {
        //                IngredientId = ingredient.IngredientId
        //            });
        //        }

        //        await _context.SaveChangesAsync();
        //    }
        //}


    }
}

