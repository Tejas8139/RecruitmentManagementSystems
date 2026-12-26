using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RMS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateJobCreatedAt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: new Guid("1658e3a8-b9ad-48b6-b64f-03270ad9fdc8"));

            migrationBuilder.DeleteData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: new Guid("9658e3a8-b9ad-48b6-b64f-03270ad9fdc8"));

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Jobs",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetimeoffset");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "CreatedAt",
                table: "Jobs",
                type: "datetimeoffset",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.InsertData(
                table: "Jobs",
                columns: new[] { "Id", "CreatedAt", "DepartmentId", "Description", "Location", "MaximumExperience", "MinimumExperience", "Status", "Title" },
                values: new object[,]
                {
                    { new Guid("1658e3a8-b9ad-48b6-b64f-03270ad9fdc8"), new DateTimeOffset(new DateTime(2026, 12, 24, 9, 54, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("5658e3a8-b9ad-48b6-b64f-03270ad9fdc8"), "Greate Company", "Mumbai", 15, 8, 1, "Java Developer" },
                    { new Guid("9658e3a8-b9ad-48b6-b64f-03270ad9fdc8"), new DateTimeOffset(new DateTime(2026, 12, 24, 8, 54, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("5658e3a8-b9ad-48b6-b64f-03270ad9fdc8"), "Greate Company", "Pune", 5, 3, 1, ".Net Developer" }
                });
        }
    }
}
