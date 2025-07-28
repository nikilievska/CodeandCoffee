using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CodeandCoffee.Migrations
{
    /// <inheritdoc />
    public partial class AddCoffeeAndIngredientSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "CoffeeIngredients",
                columns: new[] { "CoffeeId", "IngredientId" },
                values: new object[,]
                {
                    { 3, 1 },
                    { 4, 1 },
                    { 4, 2 },
                    { 7, 1 },
                    { 7, 2 },
                    { 7, 3 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "CoffeeIngredients",
                keyColumns: new[] { "CoffeeId", "IngredientId" },
                keyValues: new object[] { 3, 1 });

            migrationBuilder.DeleteData(
                table: "CoffeeIngredients",
                keyColumns: new[] { "CoffeeId", "IngredientId" },
                keyValues: new object[] { 4, 1 });

            migrationBuilder.DeleteData(
                table: "CoffeeIngredients",
                keyColumns: new[] { "CoffeeId", "IngredientId" },
                keyValues: new object[] { 4, 2 });

            migrationBuilder.DeleteData(
                table: "CoffeeIngredients",
                keyColumns: new[] { "CoffeeId", "IngredientId" },
                keyValues: new object[] { 7, 1 });

            migrationBuilder.DeleteData(
                table: "CoffeeIngredients",
                keyColumns: new[] { "CoffeeId", "IngredientId" },
                keyValues: new object[] { 7, 2 });

            migrationBuilder.DeleteData(
                table: "CoffeeIngredients",
                keyColumns: new[] { "CoffeeId", "IngredientId" },
                keyValues: new object[] { 7, 3 });
        }
    }
}
