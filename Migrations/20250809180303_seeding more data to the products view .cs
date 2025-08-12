using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Ecommerce.Migrations
{
    /// <inheritdoc />
    public partial class seedingmoredatatotheproductsview : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 3, "Apparel and accessories", "Clothing" },
                    { 4, "Appliances for home use", "Home Appliances" },
                    { 5, "Sports equipment and apparel", "Sports" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "Description", "Name", "Price", "imagePath" },
                values: new object[,]
                {
                    { 4, 2, null, "Harry Potter", 15m, "images/harrypotter.jpeg" },
                    { 11, 1, null, "ASUS TUF Gaming Laptop", 1500m, "images/asustuf.jpeg" },
                    { 12, 1, null, "Samsung S25 Ultra 512Gb", 700m, "images/s25ultra.jpeg" },
                    { 5, 3, null, "Hoodie", 30m, "images/hoodie.jpeg" },
                    { 6, 3, null, "T-Shirt", 20m, "images/tshirt.jpeg" },
                    { 7, 4, null, "Air Fryer", 100m, "images/airfryer.jpeg" },
                    { 8, 4, null, "Vacuum Cleaner", 150m, "images/vacuumcleaner.jpeg" },
                    { 9, 5, null, "Sporting Outfit", 25m, "images/sportoutfit.jpeg" },
                    { 10, 5, null, "Running Shoes", 60m, "images/runningshoes.jpeg" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 5);
        }
    }
}
