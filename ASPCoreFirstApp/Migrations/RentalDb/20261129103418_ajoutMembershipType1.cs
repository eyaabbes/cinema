using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ASPCoreFirstApp.Migrations.RentalDb
{
    /// <inheritdoc />
    public partial class ajoutMembershipType1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "Rentals",
                schema: "rental",
                newName: "Rentals");

            migrationBuilder.RenameTable(
                name: "MembershipTypes",
                schema: "rental",
                newName: "MembershipTypes");

            migrationBuilder.RenameTable(
                name: "Customers",
                schema: "rental",
                newName: "Customers");

            migrationBuilder.InsertData(
                table: "MembershipTypes",
                columns: new[] { "Id", "DiscountPercent", "Name" },
                values: new object[,]
                {
                    { 1, 0, "Standard" },
                    { 2, 10, "Premium" },
                    { 3, 20, "Gold" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "MembershipTypes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "MembershipTypes",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "MembershipTypes",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.EnsureSchema(
                name: "rental");

            migrationBuilder.RenameTable(
                name: "Rentals",
                newName: "Rentals",
                newSchema: "rental");

            migrationBuilder.RenameTable(
                name: "MembershipTypes",
                newName: "MembershipTypes",
                newSchema: "rental");

            migrationBuilder.RenameTable(
                name: "Customers",
                newName: "Customers",
                newSchema: "rental");
        }
    }
}
