using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace E_Commerce_BackendApi.Migrations
{
    /// <inheritdoc />
    public partial class bridgeTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_products_orders_orderId",
                table: "products");

            migrationBuilder.DropIndex(
                name: "IX_products_orderId",
                table: "products");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1ec053e8-d88a-49e6-9790-cfa4df2e8a87");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2203a6e8-466a-4dd6-bd86-e00261b757d1");

            migrationBuilder.DropColumn(
                name: "orderId",
                table: "products");

            migrationBuilder.CreateTable(
                name: "ordersItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Quntity = table.Column<int>(type: "int", nullable: false),
                    price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    orderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ordersItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ordersItems_orders_orderId",
                        column: x => x.orderId,
                        principalTable: "orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ordersItems_products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "05967369-7cba-4613-bab6-c61984f9a366", "1", "Admin", "Admin" },
                    { "c0ddbdde-c49a-4f96-b85c-83f03042c8b2", "2", "User", "User" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ordersItems_orderId",
                table: "ordersItems",
                column: "orderId");

            migrationBuilder.CreateIndex(
                name: "IX_ordersItems_ProductId",
                table: "ordersItems",
                column: "ProductId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ordersItems");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "05967369-7cba-4613-bab6-c61984f9a366");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "c0ddbdde-c49a-4f96-b85c-83f03042c8b2");

            migrationBuilder.AddColumn<int>(
                name: "orderId",
                table: "products",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "1ec053e8-d88a-49e6-9790-cfa4df2e8a87", "1", "Admin", "Admin" },
                    { "2203a6e8-466a-4dd6-bd86-e00261b757d1", "2", "User", "User" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_products_orderId",
                table: "products",
                column: "orderId");

            migrationBuilder.AddForeignKey(
                name: "FK_products_orders_orderId",
                table: "products",
                column: "orderId",
                principalTable: "orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
