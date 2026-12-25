using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RMS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class seeding_data_job : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Jobs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DepartmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MinimumExperience = table.Column<int>(type: "int", nullable: false),
                    MaximumExperience = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Jobs", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Jobs",
                columns: new[] { "Id", "CreatedAt", "DepartmentId", "Description", "Location", "MaximumExperience", "MinimumExperience", "Status", "Title" },
                values: new object[,]
                {
                    { new Guid("1658e3a8-b9ad-48b6-b64f-03270ad9fdc8"), new DateTime(2026, 12, 24, 8, 52, 31, 402, DateTimeKind.Utc).AddTicks(7082), new Guid("5658e3a8-b9ad-48b6-b64f-03270ad9fdc8"), "Greate Company", "Mumbai", 15, 8, 1, "Java Developer" },
                    { new Guid("9658e3a8-b9ad-48b6-b64f-03270ad9fdc8"), new DateTime(2026, 12, 24, 8, 52, 31, 402, DateTimeKind.Utc).AddTicks(6780), new Guid("5658e3a8-b9ad-48b6-b64f-03270ad9fdc8"), "Greate Company", "Pune", 5, 3, 1, ".Net Developer" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Jobs");
        }
    }
}
