using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DreamDayWeddingPlanner.Migrations
{
    /// <inheritdoc />
    public partial class sssssssdsadasd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "CreatedAt", "PasswordHash", "SecurityStamp" },
                values: new object[] { "7118738a-4e4a-4934-a17c-3feae55bd496", new DateTime(2025, 5, 5, 8, 20, 22, 359, DateTimeKind.Utc).AddTicks(1945), "AQAAAAIAAYagAAAAEB6hXnrxHNtQ4F/RqAUR7dHDyY3FxAzxB7aczUzJiOC7Htjt9zRpa1XnZHnZyWDWbA==", "dae9a1c7-f480-4e42-adca-cd107e93c57d" });

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 5, 8, 20, 22, 437, DateTimeKind.Utc).AddTicks(134));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 5, 8, 20, 22, 437, DateTimeKind.Utc).AddTicks(137));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 5, 8, 20, 22, 437, DateTimeKind.Utc).AddTicks(139));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "CreatedAt", "PasswordHash", "SecurityStamp" },
                values: new object[] { "ed24177c-6f8f-4a59-8498-720e6dbb763b", new DateTime(2025, 5, 5, 4, 12, 44, 166, DateTimeKind.Utc).AddTicks(883), "AQAAAAIAAYagAAAAENETgWPdNLvfscgbxfbBiiE0OKuLpqRtFkxlLskPWneHFMdXQ/gUHLxlYjGDErHXfw==", "379b2051-b9d3-4b90-9f18-37685e42e534" });

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 5, 4, 12, 44, 240, DateTimeKind.Utc).AddTicks(4606));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 5, 4, 12, 44, 240, DateTimeKind.Utc).AddTicks(4610));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 5, 4, 12, 44, 240, DateTimeKind.Utc).AddTicks(4613));
        }
    }
}
