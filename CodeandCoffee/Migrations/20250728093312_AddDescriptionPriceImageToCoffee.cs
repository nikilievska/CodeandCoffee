using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeandCoffee.Migrations
{
    /// <inheritdoc />
    public partial class AddDescriptionPriceImageToCoffee : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Coffies",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Coffies",
                type: "character varying(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ImagePath",
                table: "Coffies",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "Price",
                table: "Coffies",
                type: "numeric(10,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.UpdateData(
                table: "Coffies",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "ImagePath", "Price" },
                values: new object[] { "Strong and rich shot of coffee", "images/espresso.jpg", 2.50m });

            migrationBuilder.UpdateData(
                table: "Coffies",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "ImagePath", "Price" },
                values: new object[] { "Espresso with added hot water", "images/americano.jpg", 2.80m });

            migrationBuilder.UpdateData(
                table: "Coffies",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Description", "ImagePath", "Price" },
                values: new object[] { "Espresso with steamed milk", "images/latte.jpg", 3.20m });

            migrationBuilder.UpdateData(
                table: "Coffies",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Description", "ImagePath", "Price" },
                values: new object[] { "Espresso with steamed milk and foam", "images/cappuccino.jpg", 3.00m });

            migrationBuilder.UpdateData(
                table: "Coffies",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Description", "ImagePath", "Price" },
                values: new object[] { "Espresso with microfoam", "images/flatwhite.jpg", 3.10m });

            migrationBuilder.UpdateData(
                table: "Coffies",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Description", "ImagePath", "Price" },
                values: new object[] { "Espresso with a dash of milk foam", "images/macchiato.jpg", 2.90m });

            migrationBuilder.UpdateData(
                table: "Coffies",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Description", "ImagePath", "Price" },
                values: new object[] { "Espresso with chocolate and steamed milk", "images/mocha.jpg", 3.50m });

            migrationBuilder.UpdateData(
                table: "Coffies",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Description", "ImagePath", "Price" },
                values: new object[] { "Espresso poured over ice cream", "images/affogato.jpg", 3.80m });

            migrationBuilder.UpdateData(
                table: "Coffies",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Description", "ImagePath", "Price" },
                values: new object[] { "Slow-steeped cold coffee", "images/coldbrew.jpg", 3.30m });

            migrationBuilder.UpdateData(
                table: "Coffies",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Description", "ImagePath", "Price" },
                values: new object[] { "Cold brew infused with nitrogen", "images/nitro.jpg", 3.90m });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "Coffies");

            migrationBuilder.DropColumn(
                name: "ImagePath",
                table: "Coffies");

            migrationBuilder.DropColumn(
                name: "Price",
                table: "Coffies");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Coffies",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);
        }
    }
}
