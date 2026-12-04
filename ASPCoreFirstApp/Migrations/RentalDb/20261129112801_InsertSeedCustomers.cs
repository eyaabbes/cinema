using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ASPCoreFirstApp.Migrations.RentalDb
{
    /// <inheritdoc />
    public partial class InsertSeedCustomers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
    table: "Customers",
    columns: new[] { "Id", "Email", "MembershipTypeId", "Name" },
    values: new object[,]
    {
        { 2, "amal@example.com", 2, "Amal Ben Salah" },
        { 3, "youssef@example.com", 1, "Youssef Trabelsi" }
    });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
    table: "Customers",
    keyColumn: "Id",
    keyValues: new object[] { 2, 3 });
        }
    }
}
