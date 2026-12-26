using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RMS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedJobs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Jobs",
                columns: new[] { "Id", "CreatedAt", "DepartmentId", "Description", "Location", "MaximumExperience", "MinimumExperience", "Status", "Title" },
                values: new object[,]
                {
                    { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2026, 12, 25, 9, 0, 0, 0, DateTimeKind.Utc), new Guid("4658e3a8-b9ad-48b6-b64f-03270ad9fdc8"), "Manage recruitment, onboarding and employee records.", "Pune", 3, 1, 1, "HR Executive" },
                    { new Guid("10000000-0000-0000-0000-000000000002"), new DateTime(2026, 12, 25, 9, 0, 0, 0, DateTimeKind.Utc), new Guid("4658e3a8-b9ad-48b6-b64f-03270ad9fdc8"), "Source candidates and coordinate technical interviews.", "Bangalore", 5, 2, 1, "Talent Acquisition Specialist" },
                    { new Guid("10000000-0000-0000-0000-000000000003"), new DateTime(2026, 12, 25, 9, 0, 0, 0, DateTimeKind.Utc), new Guid("4658e3a8-b9ad-48b6-b64f-03270ad9fdc8"), "Lead HR operations and employee engagement.", "Mumbai", 10, 6, 1, "HR Manager" },
                    { new Guid("10000000-0000-0000-0000-000000000004"), new DateTime(2026, 12, 25, 9, 0, 0, 0, DateTimeKind.Utc), new Guid("5658e3a8-b9ad-48b6-b64f-03270ad9fdc8"), "Develop REST APIs using ASP.NET Core and EF Core.", "Pune", 5, 2, 1, ".NET Backend Developer" },
                    { new Guid("10000000-0000-0000-0000-000000000005"), new DateTime(2026, 12, 25, 9, 0, 0, 0, DateTimeKind.Utc), new Guid("5658e3a8-b9ad-48b6-b64f-03270ad9fdc8"), "Build responsive frontend applications using Angular.", "Bangalore", 4, 2, 1, "Angular Developer" },
                    { new Guid("10000000-0000-0000-0000-000000000006"), new DateTime(2026, 12, 25, 9, 0, 0, 0, DateTimeKind.Utc), new Guid("5658e3a8-b9ad-48b6-b64f-03270ad9fdc8"), "Develop enterprise applications using .NET and Angular.", "Hyderabad", 8, 5, 1, "Senior Full Stack Developer" },
                    { new Guid("10000000-0000-0000-0000-000000000007"), new DateTime(2026, 12, 25, 9, 0, 0, 0, DateTimeKind.Utc), new Guid("6658e3a8-b9ad-48b6-b64f-03270ad9fdc8"), "Assist with product planning and requirement analysis.", "Pune", 3, 1, 1, "Associate Product Manager" },
                    { new Guid("10000000-0000-0000-0000-000000000008"), new DateTime(2026, 12, 25, 9, 0, 0, 0, DateTimeKind.Utc), new Guid("6658e3a8-b9ad-48b6-b64f-03270ad9fdc8"), "Manage product backlog and coordinate Agile teams.", "Bangalore", 7, 4, 1, "Product Owner" },
                    { new Guid("10000000-0000-0000-0000-000000000009"), new DateTime(2026, 12, 25, 9, 0, 0, 0, DateTimeKind.Utc), new Guid("6658e3a8-b9ad-48b6-b64f-03270ad9fdc8"), "Define product strategy and manage delivery roadmaps.", "Mumbai", 12, 7, 1, "Senior Product Manager" },
                    { new Guid("10000000-0000-0000-0000-000000000010"), new DateTime(2026, 12, 25, 9, 0, 0, 0, DateTimeKind.Utc), new Guid("7658e3a8-b9ad-48b6-b64f-03270ad9fdc8"), "Execute test cases and report application defects.", "Pune", 3, 1, 1, "Manual Test Engineer" },
                    { new Guid("10000000-0000-0000-0000-000000000011"), new DateTime(2026, 12, 25, 9, 0, 0, 0, DateTimeKind.Utc), new Guid("7658e3a8-b9ad-48b6-b64f-03270ad9fdc8"), "Develop automated tests using Selenium and C#.", "Hyderabad", 6, 3, 1, "Automation Test Engineer" },
                    { new Guid("10000000-0000-0000-0000-000000000012"), new DateTime(2026, 12, 25, 9, 0, 0, 0, DateTimeKind.Utc), new Guid("7658e3a8-b9ad-48b6-b64f-03270ad9fdc8"), "Lead QA activities and define testing strategies.", "Bangalore", 10, 6, 1, "QA Lead" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000004"));

            migrationBuilder.DeleteData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000005"));

            migrationBuilder.DeleteData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000006"));

            migrationBuilder.DeleteData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000007"));

            migrationBuilder.DeleteData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000008"));

            migrationBuilder.DeleteData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000009"));

            migrationBuilder.DeleteData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000010"));

            migrationBuilder.DeleteData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000011"));

            migrationBuilder.DeleteData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000012"));
        }
    }
}
