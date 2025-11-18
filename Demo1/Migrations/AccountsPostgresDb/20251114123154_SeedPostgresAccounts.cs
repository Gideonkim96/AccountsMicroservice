using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Demo1.Migrations.AccountsPostgresDb
{
    /// <inheritdoc />
    public partial class SeedPostgresAccounts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Accounts",
                columns: new[] { "Id", "Name", "balance", "branch" },
                values: new object[,]
                {
                    { new Guid("32ee1b45-a6bd-4364-9d22-9f39fae5dcdc"), "Olivia Green", 6700, "Kisumu" },
                    { new Guid("475cab66-0d9c-4a8a-b0d3-d6297a31e019"), "Noah White", 4200, "Nakuru" },
                    { new Guid("5e68141a-afb5-4be2-9058-9216a5625f88"), "Emma Watson", 8000, "Nairobi" },
                    { new Guid("73747776-52d4-4151-b45e-ab58fc7d5b4e"), "Liam Brown", 15000, "Mombasa" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: new Guid("32ee1b45-a6bd-4364-9d22-9f39fae5dcdc"));

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: new Guid("475cab66-0d9c-4a8a-b0d3-d6297a31e019"));

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: new Guid("5e68141a-afb5-4be2-9058-9216a5625f88"));

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: new Guid("73747776-52d4-4151-b45e-ab58fc7d5b4e"));
        }
    }
}
