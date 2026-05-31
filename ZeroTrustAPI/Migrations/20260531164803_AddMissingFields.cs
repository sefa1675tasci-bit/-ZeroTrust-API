using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZeroTrustAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddMissingFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "NetworkResources",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 31, 19, 48, 2, 531, DateTimeKind.Local).AddTicks(9822));

            migrationBuilder.UpdateData(
                table: "NetworkResources",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 31, 19, 48, 2, 531, DateTimeKind.Local).AddTicks(9851));

            migrationBuilder.UpdateData(
                table: "NetworkResources",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 31, 19, 48, 2, 531, DateTimeKind.Local).AddTicks(9853));

            migrationBuilder.UpdateData(
                table: "NetworkResources",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 31, 19, 48, 2, 531, DateTimeKind.Local).AddTicks(9854));

            migrationBuilder.UpdateData(
                table: "NetworkResources",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 31, 19, 48, 2, 531, DateTimeKind.Local).AddTicks(9855));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "NetworkResources",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 31, 19, 19, 28, 666, DateTimeKind.Local).AddTicks(8786));

            migrationBuilder.UpdateData(
                table: "NetworkResources",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 31, 19, 19, 28, 666, DateTimeKind.Local).AddTicks(8816));

            migrationBuilder.UpdateData(
                table: "NetworkResources",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 31, 19, 19, 28, 666, DateTimeKind.Local).AddTicks(8818));

            migrationBuilder.UpdateData(
                table: "NetworkResources",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 31, 19, 19, 28, 666, DateTimeKind.Local).AddTicks(8820));

            migrationBuilder.UpdateData(
                table: "NetworkResources",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 31, 19, 19, 28, 666, DateTimeKind.Local).AddTicks(8821));
        }
    }
}
