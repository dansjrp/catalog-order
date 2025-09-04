using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CatalogOrder.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "customers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Document = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_customers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "products",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Sku = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Price = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    stock_qty = table.Column<int>(type: "integer", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_products", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "orders",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    customer_id = table.Column<Guid>(type: "uuid", nullable: false),
                    total_amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    Status = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_orders_customers_customer_id",
                        column: x => x.customer_id,
                        principalTable: "customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "order_items",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    order_id = table.Column<Guid>(type: "uuid", nullable: false),
                    product_id = table.Column<Guid>(type: "uuid", nullable: false),
                    unit_price = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    Quantity = table.Column<int>(type: "integer", nullable: false),
                    line_total = table.Column<decimal>(type: "numeric(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_order_items", x => x.Id);
                    table.ForeignKey(
                        name: "FK_order_items_orders_order_id",
                        column: x => x.order_id,
                        principalTable: "orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_order_items_products_product_id",
                        column: x => x.product_id,
                        principalTable: "products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "customers",
                columns: new[] { "Id", "created_at", "Document", "Email", "Name" },
                values: new object[,]
                {
                    { new Guid("22222222-2222-2222-2222-000000000001"), new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), "DOC00000001", "john.smith@example.com", "John Smith" },
                    { new Guid("22222222-2222-2222-2222-000000000002"), new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), "DOC00000002", "maria.garcia@example.com", "Maria Garcia" },
                    { new Guid("22222222-2222-2222-2222-000000000003"), new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), "DOC00000003", "david.johnson@example.com", "David Johnson" },
                    { new Guid("22222222-2222-2222-2222-000000000004"), new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), "DOC00000004", "sarah.brown@example.com", "Sarah Brown" },
                    { new Guid("22222222-2222-2222-2222-000000000005"), new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), "DOC00000005", "michael.lee@example.com", "Michael Lee" },
                    { new Guid("22222222-2222-2222-2222-000000000006"), new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), "DOC00000006", "emma.wilson@example.com", "Emma Wilson" },
                    { new Guid("22222222-2222-2222-2222-000000000007"), new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), "DOC00000007", "james.taylor@example.com", "James Taylor" },
                    { new Guid("22222222-2222-2222-2222-000000000008"), new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), "DOC00000008", "laura.martinez@example.com", "Laura Martinez" },
                    { new Guid("22222222-2222-2222-2222-000000000009"), new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), "DOC00000009", "robert.anderson@example.com", "Robert Anderson" },
                    { new Guid("22222222-2222-2222-2222-000000000010"), new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), "DOC00000010", "patricia.moore@example.com", "Patricia Moore" }
                });

            migrationBuilder.InsertData(
                table: "products",
                columns: new[] { "Id", "created_at", "is_active", "Name", "Price", "Sku", "stock_qty" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-000000000001"), new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "Smart TV 55\"", 100.00m, "SKU-00001", 100 },
                    { new Guid("11111111-1111-1111-1111-000000000002"), new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "Laptop Pro", 150.00m, "SKU-00002", 105 },
                    { new Guid("11111111-1111-1111-1111-000000000003"), new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "Gaming Console", 200.00m, "SKU-00003", 110 },
                    { new Guid("11111111-1111-1111-1111-000000000004"), new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "Wireless Headphones", 250.00m, "SKU-00004", 115 },
                    { new Guid("11111111-1111-1111-1111-000000000005"), new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "Smartphone X", 300.00m, "SKU-00005", 120 },
                    { new Guid("11111111-1111-1111-1111-000000000006"), new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "Tablet Air", 350.00m, "SKU-00006", 125 },
                    { new Guid("11111111-1111-1111-1111-000000000007"), new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "Smartwatch Pro", 400.00m, "SKU-00007", 130 },
                    { new Guid("11111111-1111-1111-1111-000000000008"), new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "Digital Camera", 450.00m, "SKU-00008", 135 },
                    { new Guid("11111111-1111-1111-1111-000000000009"), new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "Bluetooth Speaker", 500.00m, "SKU-00009", 140 },
                    { new Guid("11111111-1111-1111-1111-000000000010"), new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "Coffee Maker", 550.00m, "SKU-00010", 145 },
                    { new Guid("11111111-1111-1111-1111-000000000011"), new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "Robot Vacuum", 600.00m, "SKU-00011", 150 },
                    { new Guid("11111111-1111-1111-1111-000000000012"), new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "Air Purifier", 650.00m, "SKU-00012", 155 },
                    { new Guid("11111111-1111-1111-1111-000000000013"), new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "Microwave Oven", 700.00m, "SKU-00013", 160 },
                    { new Guid("11111111-1111-1111-1111-000000000014"), new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "Refrigerator", 750.00m, "SKU-00014", 165 },
                    { new Guid("11111111-1111-1111-1111-000000000015"), new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "Washing Machine", 800.00m, "SKU-00015", 170 },
                    { new Guid("11111111-1111-1111-1111-000000000016"), new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "Dishwasher", 850.00m, "SKU-00016", 175 },
                    { new Guid("11111111-1111-1111-1111-000000000017"), new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "Air Conditioner", 900.00m, "SKU-00017", 180 },
                    { new Guid("11111111-1111-1111-1111-000000000018"), new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "Electric Kettle", 950.00m, "SKU-00018", 185 },
                    { new Guid("11111111-1111-1111-1111-000000000019"), new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "Blender Pro", 1000.00m, "SKU-00019", 190 },
                    { new Guid("11111111-1111-1111-1111-000000000020"), new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "Food Processor", 1050.00m, "SKU-00020", 195 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_order_items_order_id",
                table: "order_items",
                column: "order_id");

            migrationBuilder.CreateIndex(
                name: "IX_order_items_product_id",
                table: "order_items",
                column: "product_id");

            migrationBuilder.CreateIndex(
                name: "IX_orders_customer_id",
                table: "orders",
                column: "customer_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "order_items");

            migrationBuilder.DropTable(
                name: "orders");

            migrationBuilder.DropTable(
                name: "products");

            migrationBuilder.DropTable(
                name: "customers");
        }
    }
}
