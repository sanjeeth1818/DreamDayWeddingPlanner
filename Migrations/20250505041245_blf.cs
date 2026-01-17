using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DreamDayWeddingPlanner.Migrations
{
    /// <inheritdoc />
    public partial class blf : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
    }
}
