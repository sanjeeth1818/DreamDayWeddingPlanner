using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DreamDayWeddingPlanner.Migrations
{
    /// <inheritdoc />
    public partial class bl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GuestCount",
                table: "Weddings",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "Weddings",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Venue",
                table: "Weddings",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<bool>(
                name: "IsConfirmed",
                table: "GuestLists",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "MealPreference",
                table: "GuestLists",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<bool>(
                name: "PlusOne",
                table: "GuestLists",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "Cost",
                table: "Checklists",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "Priority",
                table: "Checklists",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GuestCount",
                table: "Weddings");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Weddings");

            migrationBuilder.DropColumn(
                name: "Venue",
                table: "Weddings");

            migrationBuilder.DropColumn(
                name: "IsConfirmed",
                table: "GuestLists");

            migrationBuilder.DropColumn(
                name: "MealPreference",
                table: "GuestLists");

            migrationBuilder.DropColumn(
                name: "PlusOne",
                table: "GuestLists");

            migrationBuilder.DropColumn(
                name: "Cost",
                table: "Checklists");

            migrationBuilder.DropColumn(
                name: "Priority",
                table: "Checklists");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "CreatedAt", "PasswordHash", "SecurityStamp" },
                values: new object[] { "4f9be2a6-42ad-48bd-b72b-6f445963a3e6", new DateTime(2025, 5, 4, 13, 17, 27, 304, DateTimeKind.Utc).AddTicks(3260), "AQAAAAIAAYagAAAAEGbXjnKshCa40u3GRf+OySwhnrBzmCui9vu+xy/BPF84+iHGbcszF1w+09nruDWWUg==", "20e65ee9-f127-4a13-8780-ebd659af7ceb" });

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 4, 13, 17, 27, 388, DateTimeKind.Utc).AddTicks(4793));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 4, 13, 17, 27, 388, DateTimeKind.Utc).AddTicks(4796));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 4, 13, 17, 27, 388, DateTimeKind.Utc).AddTicks(4798));
        }
    }
}
