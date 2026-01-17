using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DreamDayWeddingPlanner.Migrations
{
    /// <inheritdoc />
    public partial class AddTimelineE : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "CreatedAt", "PasswordHash", "SecurityStamp" },
                values: new object[] { "b67cc559-66b8-4100-abd8-babbd699a663", new DateTime(2025, 5, 9, 4, 31, 52, 866, DateTimeKind.Utc).AddTicks(663), "AQAAAAIAAYagAAAAEOGh0DYzF0FI54Od7hQmO79V+mbpyohqpHWNAtuxOawSxG+gExLKgsq6EUjamHsQ6g==", "8c1b8361-9208-4a51-8e3d-8e207d45cc71" });

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 9, 4, 31, 52, 947, DateTimeKind.Utc).AddTicks(8682));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 9, 4, 31, 52, 947, DateTimeKind.Utc).AddTicks(8684));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 9, 4, 31, 52, 947, DateTimeKind.Utc).AddTicks(8687));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "CreatedAt", "PasswordHash", "SecurityStamp" },
                values: new object[] { "dc34464b-cb62-407e-a69b-ed47364764af", new DateTime(2025, 5, 9, 4, 27, 8, 990, DateTimeKind.Utc).AddTicks(6915), "AQAAAAIAAYagAAAAEJYmycTu2Fs01L5ASGZW15zAvmIwWiBPd5CawC7A8OlTiuzXkhkk5qRcc7BqPbC51w==", "256258b4-89f0-4c6e-9f8b-58e86dba18e0" });

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 9, 4, 27, 9, 74, DateTimeKind.Utc).AddTicks(5608));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 9, 4, 27, 9, 74, DateTimeKind.Utc).AddTicks(5611));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 9, 4, 27, 9, 74, DateTimeKind.Utc).AddTicks(5613));
        }
    }
}
