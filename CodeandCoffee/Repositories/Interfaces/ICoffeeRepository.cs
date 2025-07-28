using CodeandCoffee.Models;
using System;

namespace CodeandCoffee.Repositories.Interfaces
{
    public interface ICoffeeRepository
    {
        Task<IEnumerable<Coffee>> GetAllCoffees();
        Task<Coffee> GetCoffeeById(int id);
        //Task<IEnumerable<Coffee>> GetCoffiesByType(int coffeeTypeId);
        //Task AddCoffee(Coffee coffee);
        //Task Delete(int id);
        //Task UpdateCoffee(Coffee coffee);
    }
}
