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
        public DbSet<Ingredient> Ingredients { get; set; }
        public DbSet<CoffeeIngredient> CoffeeIngredients { get; set; }
        public DbSet<Order> Orders { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<CoffeeIngredient>()
                .HasKey(ci => new { ci.CoffeeId, ci.IngredientId });

            modelBuilder.Entity<CoffeeIngredient>()
                .HasOne(ci => ci.Coffee)
                .WithMany(c => c.CoffeeIngredients)
                .HasForeignKey(ci => ci.CoffeeId);

            modelBuilder.Entity<CoffeeIngredient>()
                .HasOne(ci => ci.Ingredient)
                .WithMany(i => i.CoffeeIngredients)
                .HasForeignKey(ci => ci.IngredientId);

            modelBuilder.Entity<Ingredient>().HasData(
                new Ingredient { Id = 1, Name = "Milk", Price = 0.50m },
                new Ingredient { Id = 2, Name = "Whipped Cream", Price = 0.70m },
                new Ingredient { Id = 3, Name = "Caramel", Price = 0.60m },
                new Ingredient { Id = 4, Name = "Vanilla Syrup", Price = 0.60m }
            );
            modelBuilder.Entity<CoffeeIngredient>().HasData(
                new CoffeeIngredient { CoffeeId = 3, IngredientId = 1 },
                new CoffeeIngredient { CoffeeId = 4, IngredientId = 1 },
                new CoffeeIngredient { CoffeeId = 4, IngredientId = 2 },
                new CoffeeIngredient { CoffeeId = 7, IngredientId = 1 },
                new CoffeeIngredient { CoffeeId = 7, IngredientId = 2 },
                new CoffeeIngredient { CoffeeId = 7, IngredientId = 3 }
            );

            modelBuilder.Entity<Coffee>().HasData(
                new Coffee { Id = 1, Name = "Espresso", Description = "Strong and rich shot of coffee", Price = 2.50m, ImagePath = "images/espresso.jpg" },
                new Coffee { Id = 2, Name = "Americano", Description = "Espresso with added hot water", Price = 2.80m, ImagePath = "images/americano.jpg" },
                new Coffee { Id = 3, Name = "Latte", Description = "Espresso with steamed milk", Price = 3.20m, ImagePath = "images/latte.jpg" },
                new Coffee { Id = 4, Name = "Cappuccino", Description = "Espresso with steamed milk and foam", Price = 3.00m, ImagePath = "images/cappuccino.jpg" },
                new Coffee { Id = 5, Name = "Flat White", Description = "Espresso with microfoam", Price = 3.10m, ImagePath = "images/flatwhite.jpg" },
                new Coffee { Id = 6, Name = "Macchiato", Description = "Espresso with a dash of milk foam", Price = 2.90m, ImagePath = "images/macchiato.jpg" },
                new Coffee { Id = 7, Name = "Mocha", Description = "Espresso with chocolate and steamed milk", Price = 3.50m, ImagePath = "images/mocha.jpg" },
                new Coffee { Id = 8, Name = "Affogato", Description = "Espresso poured over ice cream", Price = 3.80m, ImagePath = "images/affogato.jpg" },
                new Coffee { Id = 9, Name = "Cold Brew", Description = "Slow-steeped cold coffee", Price = 3.30m, ImagePath = "images/coldbrew.jpg" },
                new Coffee { Id = 10, Name = "Nitro Cold Brew", Description = "Cold brew infused with nitrogen", Price = 3.90m, ImagePath = "images/nitro.jpg" }
            );

        }
    }
}

