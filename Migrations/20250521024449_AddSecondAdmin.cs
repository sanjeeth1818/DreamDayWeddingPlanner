using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DreamDayWeddingPlanner.Migrations
{
    /// <inheritdoc />
    public partial class AddSecondAdmin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "CreatedAt", "PasswordHash", "SecurityStamp" },
                values: new object[] { "dae14817-c930-4257-b9d1-75021fdada40", new DateTime(2025, 5, 21, 2, 44, 48, 244, DateTimeKind.Utc).AddTicks(408), "AQAAAAIAAYagAAAAECPfyZJOIXuP+no81Zn9DDnJY1aC04FX7wOulIIVylGsk0Yl9kQY5qf31mcMsbHoag==", "0e5c6e70-3a43-4c93-af97-4045e533636f" });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "CreatedAt", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "Name", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "Role", "SecurityStamp", "TwoFactorEnabled", "UpdatedAt", "UserName" },
                values: new object[] { "2", 0, "84bc67d9-d46d-47b5-8f18-675d380ef939", new DateTime(2025, 5, 21, 2, 44, 48, 326, DateTimeKind.Utc).AddTicks(1278), "admin2@dreamday.com", true, false, null, "Secondary Administrator", null, null, "AQAAAAIAAYagAAAAEFqykxIWJX6ZPqc0VFlySBvy/4WvAYmmjlNJhJO4vETfRj3g5w2vrMu9Y16UgFOvKA==", null, false, "Admin", "5e683886-7b3f-45f7-8aee-ebdd218ada12", false, null, "admin2@dreamday.com" });

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 21, 2, 44, 48, 413, DateTimeKind.Utc).AddTicks(1967));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 21, 2, 44, 48, 413, DateTimeKind.Utc).AddTicks(1972));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 21, 2, 44, 48, 413, DateTimeKind.Utc).AddTicks(1975));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "CreatedAt", "PasswordHash", "SecurityStamp" },
                values: new object[] { "9c3a91ca-4f29-4955-a291-74208138f746", new DateTime(2025, 5, 9, 4, 50, 56, 2, DateTimeKind.Utc).AddTicks(9548), "AQAAAAIAAYagAAAAEGhrHMLnd/hh1M8HGL/n5KrDDz6iaEXJcqjMMVi0g1Fc3J0Xvp5jlLZxMe8MMDcQQw==", "2543fece-e095-4301-bb96-b19b5a4867cc" });

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 9, 4, 50, 56, 81, DateTimeKind.Utc).AddTicks(6309));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 9, 4, 50, 56, 81, DateTimeKind.Utc).AddTicks(6311));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 9, 4, 50, 56, 81, DateTimeKind.Utc).AddTicks(6313));
        }
    }
}
