using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DreamDayWeddingPlanner.Migrations
{
    /// <inheritdoc />
    public partial class AddPlannerWeddingModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "CreatedAt", "PasswordHash", "SecurityStamp" },
                values: new object[] { "20d87032-01eb-473d-ab97-68de249d2623", new DateTime(2025, 5, 9, 4, 47, 37, 906, DateTimeKind.Utc).AddTicks(90), "AQAAAAIAAYagAAAAEA+eKFbAANBH6CBe+wcx1PWEXYsWchz6aX+4nqFcnwafIu422IPRrVSUVTu0JBLeOA==", "e140a1fc-06d9-402a-ad98-6f1ccbc71574" });

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 9, 4, 47, 37, 986, DateTimeKind.Utc).AddTicks(61));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 9, 4, 47, 37, 986, DateTimeKind.Utc).AddTicks(64));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 9, 4, 47, 37, 986, DateTimeKind.Utc).AddTicks(66));
        }
    }
}
