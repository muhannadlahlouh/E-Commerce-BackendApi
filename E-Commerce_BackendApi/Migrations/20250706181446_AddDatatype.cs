using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace E_Commerce_BackendApi.Migrations
{
    /// <inheritdoc />
    public partial class AddDatatype : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "27625743-31c3-4852-aae3-47162ea75517");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "ad5d8cdf-b86c-4d16-af05-466c3ad0c5a2");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "1ec053e8-d88a-49e6-9790-cfa4df2e8a87", "1", "Admin", "Admin" },
                    { "2203a6e8-466a-4dd6-bd86-e00261b757d1", "2", "User", "User" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1ec053e8-d88a-49e6-9790-cfa4df2e8a87");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2203a6e8-466a-4dd6-bd86-e00261b757d1");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "27625743-31c3-4852-aae3-47162ea75517", "2", "User", "User" },
                    { "ad5d8cdf-b86c-4d16-af05-466c3ad0c5a2", "1", "Admin", "Admin" }
                });
        }
    }
}
