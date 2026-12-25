using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RMS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class seeding_data_job1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: new Guid("1658e3a8-b9ad-48b6-b64f-03270ad9fdc8"),
                column: "CreatedAt",
                value: new DateTime(2026, 12, 24, 9, 54, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: new Guid("9658e3a8-b9ad-48b6-b64f-03270ad9fdc8"),
                column: "CreatedAt",
                value: new DateTime(2026, 12, 24, 8, 54, 0, 0, DateTimeKind.Utc));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: new Guid("1658e3a8-b9ad-48b6-b64f-03270ad9fdc8"),
                column: "CreatedAt",
                value: new DateTime(2026, 12, 24, 8, 52, 31, 402, DateTimeKind.Utc).AddTicks(7082));

            migrationBuilder.UpdateData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: new Guid("9658e3a8-b9ad-48b6-b64f-03270ad9fdc8"),
                column: "CreatedAt",
                value: new DateTime(2026, 12, 24, 8, 52, 31, 402, DateTimeKind.Utc).AddTicks(6780));
        }
    }
}
