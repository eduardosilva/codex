using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace codex.infrastructure.databases.migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "market-places",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(150)", unicode: false, maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_market_places", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "products",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    title = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    image_link = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_products", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    email = table.Column<string>(type: "character varying(350)", unicode: false, maxLength: 350, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_users", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "market-products",
                columns: table => new
                {
                    market_place_id = table.Column<int>(type: "integer", nullable: false),
                    product_id = table.Column<int>(type: "integer", nullable: false),
                    link = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: false),
                    price = table.Column<decimal>(type: "numeric", nullable: true),
                    create_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_market_products", x => new { x.market_place_id, x.product_id });
                    table.ForeignKey(
                        name: "fk_market_products_market_places_market_place_id",
                        column: x => x.market_place_id,
                        principalTable: "market-places",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_market_products_products_product_id",
                        column: x => x.product_id,
                        principalTable: "products",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "scheduled-orders",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    user_id = table.Column<int>(type: "integer", nullable: false),
                    scheduler_type = table.Column<int>(type: "integer", nullable: false),
                    base_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_scheduled_orders", x => x.id);
                    table.ForeignKey(
                        name: "fk_scheduled_orders_user_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "market-products-history",
                columns: table => new
                {
                    product_id = table.Column<int>(type: "integer", nullable: false),
                    market_place_id = table.Column<int>(type: "integer", nullable: false),
                    create_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    price = table.Column<decimal>(type: "numeric", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_market_products_history", x => new { x.market_place_id, x.product_id, x.create_date });
                    table.ForeignKey(
                        name: "fk_market_products_history_market_places_market_place_id",
                        column: x => x.market_place_id,
                        principalTable: "market-places",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_market_products_history_market_products_market_place_id_pro",
                        columns: x => new { x.market_place_id, x.product_id },
                        principalTable: "market-products",
                        principalColumns: new[] { "market_place_id", "product_id" },
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_market_products_history_products_product_id",
                        column: x => x.product_id,
                        principalTable: "products",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "baskets",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    scheduled_order_id = table.Column<int>(type: "integer", nullable: false),
                    market_product_market_place_id = table.Column<int>(type: "integer", nullable: true),
                    market_product_product_id = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_baskets", x => x.id);
                    table.ForeignKey(
                        name: "fk_baskets_market_product_market_product_temp_id",
                        columns: x => new { x.market_product_market_place_id, x.market_product_product_id },
                        principalTable: "market-products",
                        principalColumns: new[] { "market_place_id", "product_id" });
                    table.ForeignKey(
                        name: "fk_baskets_scheduled_order_scheduled_order_id",
                        column: x => x.scheduled_order_id,
                        principalTable: "scheduled-orders",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "orders",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    create_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    scheduled_order_id = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_orders", x => x.id);
                    table.ForeignKey(
                        name: "fk_orders_scheduled_order_scheduled_order_id",
                        column: x => x.scheduled_order_id,
                        principalTable: "scheduled-orders",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "basket-items",
                columns: table => new
                {
                    basket_id = table.Column<int>(type: "integer", nullable: false),
                    market_place_id = table.Column<int>(type: "integer", nullable: false),
                    product_id = table.Column<int>(type: "integer", nullable: false),
                    amount = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_basket_items", x => new { x.basket_id, x.market_place_id, x.product_id });
                    table.ForeignKey(
                        name: "fk_basket_items_baskets_basket_id",
                        column: x => x.basket_id,
                        principalTable: "baskets",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_basket_items_market_product_product_id",
                        columns: x => new { x.market_place_id, x.product_id },
                        principalTable: "market-products",
                        principalColumns: new[] { "market_place_id", "product_id" },
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "market-places",
                columns: new[] { "id", "name" },
                values: new object[,]
                {
                    { 1, "Amazon" },
                    { 2, "Magalu" }
                });

            migrationBuilder.InsertData(
                table: "products",
                columns: new[] { "id", "description", "image_link", "title" },
                values: new object[] { 1, null, null, "Natura Sabonete em Barra Puro Vegetal Ameixa e Flor de Baunilha Tododia - 5un de 90g" });

            migrationBuilder.InsertData(
                table: "users",
                columns: new[] { "id", "email" },
                values: new object[] { 1, "eduardo.lour.silva@gmail.com" });

            migrationBuilder.InsertData(
                table: "market-products",
                columns: new[] { "market_place_id", "product_id", "create_date", "link", "price" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2023, 9, 1, 19, 37, 45, 629, DateTimeKind.Utc).AddTicks(7011), "https://www.amazon.com.br/Natura-Sabonete-Vegetal-Baunilha-Tododia/dp/B0979M79M1/ref=sr_1_1?keywords=sabonete+natura+todo+dia&qid=1691507034&sprefix=sabonete+natura+to%2Caps%2C282&sr=8-1", null },
                    { 2, 1, new DateTime(2023, 9, 1, 19, 37, 45, 629, DateTimeKind.Utc).AddTicks(7031), "https://www.magazineluiza.com.br/sabonete-em-barra-puro-vegetal-tododia-ameixa-e-flor-de-baunilha-5-un-de-90-g-cada-natura/p/hj6kh04b1f/me/saeb/?seller_id=janjanvariedades", null }
                });

            migrationBuilder.InsertData(
                table: "scheduled-orders",
                columns: new[] { "id", "base_date", "scheduler_type", "user_id" },
                values: new object[] { 1, new DateTime(2023, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, 1 });

            migrationBuilder.CreateIndex(
                name: "ix_basket_items_market_place_id_product_id",
                table: "basket-items",
                columns: new[] { "market_place_id", "product_id" });

            migrationBuilder.CreateIndex(
                name: "ix_baskets_market_product_market_place_id_market_product_produ",
                table: "baskets",
                columns: new[] { "market_product_market_place_id", "market_product_product_id" });

            migrationBuilder.CreateIndex(
                name: "ix_baskets_scheduled_order_id",
                table: "baskets",
                column: "scheduled_order_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_market_places_name",
                table: "market-places",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_market_products_price",
                table: "market-products",
                column: "price");

            migrationBuilder.CreateIndex(
                name: "ix_market_products_product_id",
                table: "market-products",
                column: "product_id");

            migrationBuilder.CreateIndex(
                name: "ix_market_products_history_product_id",
                table: "market-products-history",
                column: "product_id");

            migrationBuilder.CreateIndex(
                name: "ix_orders_create_date",
                table: "orders",
                column: "create_date");

            migrationBuilder.CreateIndex(
                name: "ix_orders_scheduled_order_id",
                table: "orders",
                column: "scheduled_order_id");

            migrationBuilder.CreateIndex(
                name: "ix_products_title",
                table: "products",
                column: "title",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_scheduled_orders_base_date",
                table: "scheduled-orders",
                column: "base_date");

            migrationBuilder.CreateIndex(
                name: "ix_scheduled_orders_user_id",
                table: "scheduled-orders",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_users_email",
                table: "users",
                column: "email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "basket-items");

            migrationBuilder.DropTable(
                name: "market-products-history");

            migrationBuilder.DropTable(
                name: "orders");

            migrationBuilder.DropTable(
                name: "baskets");

            migrationBuilder.DropTable(
                name: "market-products");

            migrationBuilder.DropTable(
                name: "scheduled-orders");

            migrationBuilder.DropTable(
                name: "market-places");

            migrationBuilder.DropTable(
                name: "products");

            migrationBuilder.DropTable(
                name: "users");
        }
    }
}
