using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RMS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class seeding_data : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Departments",
                columns: new[] { "Id", "Description", "IsActive", "Name" },
                values: new object[,]
                {
                    { new Guid("4658e3a8-b9ad-48b6-b64f-03270ad9fdc8"), "This is Human Resource post need 5+ experience", true, "Human Resources" },
                    { new Guid("5658e3a8-b9ad-48b6-b64f-03270ad9fdc8"), "This is .Net Developer post need 2+ experience", true, "Software Engineering" },
                    { new Guid("6658e3a8-b9ad-48b6-b64f-03270ad9fdc8"), "This is Product Management post need 8+ experience", true, "Product Management" },
                    { new Guid("7658e3a8-b9ad-48b6-b64f-03270ad9fdc8"), "This is Tester post need 7+ experience", true, "Tester" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: new Guid("4658e3a8-b9ad-48b6-b64f-03270ad9fdc8"));

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: new Guid("5658e3a8-b9ad-48b6-b64f-03270ad9fdc8"));

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: new Guid("6658e3a8-b9ad-48b6-b64f-03270ad9fdc8"));

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: new Guid("7658e3a8-b9ad-48b6-b64f-03270ad9fdc8"));
        }
    }
}
