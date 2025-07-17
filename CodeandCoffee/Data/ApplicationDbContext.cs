using CodeandCoffee.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CodeandCoffee.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Coffee> Coffies { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Coffee>().HasData(
                new Coffee { Id = 1, Name = "Espresso" },
                new Coffee { Id = 2, Name = "Americano" },
                new Coffee { Id = 3, Name = "Latte" },
                new Coffee { Id = 4, Name = "Cappuccino" },
                new Coffee { Id = 5, Name = "Flat White" },
                new Coffee { Id = 6, Name = "Macchiato" },
                new Coffee { Id = 7, Name = "Mocha" },
                new Coffee { Id = 8, Name = "Affogato" },
                new Coffee { Id = 9, Name = "Cold Brew" },
                new Coffee { Id = 10, Name = "Nitro Cold Brew" }
            );
        }
    }
}
