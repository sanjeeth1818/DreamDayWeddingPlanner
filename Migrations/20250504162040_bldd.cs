using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DreamDayWeddingPlanner.Migrations
{
    /// <inheritdoc />
    public partial class bldd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "CreatedAt", "PasswordHash", "SecurityStamp" },
                values: new object[] { "76d166fc-20bf-4d41-913d-defb46848e51", new DateTime(2025, 5, 4, 16, 20, 39, 519, DateTimeKind.Utc).AddTicks(6734), "AQAAAAIAAYagAAAAEMIjgy2wnmQoR3D2Sk6uPO/V1lr08von2jb8dzCDRhazT0F80/zhtZukmmrP45nnBQ==", "1a6ccf1f-a0c3-4d76-82d3-f8440631be7f" });

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 4, 16, 20, 39, 596, DateTimeKind.Utc).AddTicks(7237));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 4, 16, 20, 39, 596, DateTimeKind.Utc).AddTicks(7240));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 4, 16, 20, 39, 596, DateTimeKind.Utc).AddTicks(7242));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "CreatedAt", "PasswordHash", "SecurityStamp" },
                values: new object[] { "11c32eb3-f8d7-4aba-90f0-747bf3755f04", new DateTime(2025, 5, 4, 15, 3, 26, 6, DateTimeKind.Utc).AddTicks(3830), "AQAAAAIAAYagAAAAEGcXui/npG+2Rk/mIFtMUmYVFgYjDDeNynnPtOH1QaX6sXBJpafyd7B2O3YLRrw8Dw==", "bac9f9e6-d614-4980-a254-1b00e72aaa6a" });

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 4, 15, 3, 26, 84, DateTimeKind.Utc).AddTicks(1304));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 4, 15, 3, 26, 84, DateTimeKind.Utc).AddTicks(1306));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 4, 15, 3, 26, 84, DateTimeKind.Utc).AddTicks(1309));
        }
    }
}
