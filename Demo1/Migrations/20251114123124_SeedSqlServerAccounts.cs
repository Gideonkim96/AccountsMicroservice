using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Demo1.Migrations
{
    /// <inheritdoc />
    public partial class SeedSqlServerAccounts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Accounts",
                columns: new[] { "Id", "Name", "balance", "branch" },
                values: new object[,]
                {
                    { new Guid("218a55ab-ac88-4033-ad81-f92bc0f83617"), "Bob Smith", 12000, "Mombasa" },
                    { new Guid("6c9ba6d3-463d-4bd3-a12c-90f5b6b62d33"), "Alice Johnson", 5000, "Nairobi" },
                    { new Guid("6fb1e3d0-20e0-47f4-a58b-e549742c5bdb"), "David Kim", 3000, "Nakuru" },
                    { new Guid("a3f6287e-0a39-4b31-a555-8918da7ab89a"), "Carol Davis", 7500, "Kisumu" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: new Guid("218a55ab-ac88-4033-ad81-f92bc0f83617"));

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: new Guid("6c9ba6d3-463d-4bd3-a12c-90f5b6b62d33"));

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: new Guid("6fb1e3d0-20e0-47f4-a58b-e549742c5bdb"));

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: new Guid("a3f6287e-0a39-4b31-a555-8918da7ab89a"));
        }
    }
}
