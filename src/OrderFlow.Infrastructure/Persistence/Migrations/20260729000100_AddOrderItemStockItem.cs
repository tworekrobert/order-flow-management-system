using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace OrderFlow.Infrastructure.Persistence.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20260729000100_AddOrderItemStockItem")]
public partial class AddOrderItemStockItem : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(
            name: "StockItemId",
            table: "OrderItems",
            type: "uuid",
            nullable: true);

        migrationBuilder.Sql("""
            UPDATE "OrderItems" AS oi
            SET "StockItemId" = (
                SELECT s."Id"
                FROM "StockItems" AS s
                WHERE s."ProductId" = oi."ProductId"
                ORDER BY s."AvailableQuantity" DESC, s."Id"
                LIMIT 1
            )
            WHERE oi."StockItemId" IS NULL;
            """);

        migrationBuilder.AlterColumn<Guid>(
            name: "StockItemId",
            table: "OrderItems",
            type: "uuid",
            nullable: false,
            oldClrType: typeof(Guid),
            oldType: "uuid",
            oldNullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_OrderItems_StockItemId",
            table: "OrderItems",
            column: "StockItemId");

        migrationBuilder.AddForeignKey(
            name: "FK_OrderItems_StockItems_StockItemId",
            table: "OrderItems",
            column: "StockItemId",
            principalTable: "StockItems",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_OrderItems_StockItems_StockItemId",
            table: "OrderItems");

        migrationBuilder.DropIndex(
            name: "IX_OrderItems_StockItemId",
            table: "OrderItems");

        migrationBuilder.DropColumn(
            name: "StockItemId",
            table: "OrderItems");
    }
}
