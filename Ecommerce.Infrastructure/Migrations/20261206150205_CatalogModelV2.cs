using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ecommerce.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CatalogModelV2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ProductItems_ProductId",
                schema: "ecom",
                table: "ProductItems");

            migrationBuilder.DropIndex(
                name: "IX_ProductImages_ProductId",
                schema: "ecom",
                table: "ProductImages");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "ecom",
                table: "Products",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<string>(
                name: "Image",
                schema: "ecom",
                table: "ProductItems",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255);

            migrationBuilder.AddColumn<string>(
                name: "AltText",
                schema: "ecom",
                table: "ProductImages",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsPrimary",
                schema: "ecom",
                table: "ProductImages",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<long>(
                name: "ProductItemId",
                schema: "ecom",
                table: "ProductImages",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SortOrder",
                schema: "ecom",
                table: "ProductImages",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "ProductCategories",
                schema: "ecom",
                columns: table => new
                {
                    ProductId = table.Column<long>(type: "bigint", nullable: false),
                    CategoryId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductCategories", x => new { x.ProductId, x.CategoryId });
                    table.ForeignKey(
                        name: "FK_ProductCategories_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalSchema: "ecom",
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductCategories_Products_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "ecom",
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            // Move the comma-separated category ids into the join table before dropping the column.
            // Ids that do not match an existing category are skipped (the old column had no FK).
            migrationBuilder.Sql(@"
INSERT INTO [ecom].[ProductCategories] ([ProductId], [CategoryId])
SELECT DISTINCT p.[Id], c.[Id]
FROM [ecom].[Products] p
CROSS APPLY STRING_SPLIT(p.[CategoriesId], ',') s
INNER JOIN [ecom].[Categories] c ON c.[Id] = TRY_CAST(LTRIM(RTRIM(s.[value])) AS bigint)
WHERE p.[CategoriesId] IS NOT NULL AND p.[CategoriesId] <> '';");

            migrationBuilder.DropColumn(
                name: "CategoriesId",
                schema: "ecom",
                table: "Products");

            migrationBuilder.CreateIndex(
                name: "IX_Products_StoreId_IsActive_IsDeleted",
                schema: "ecom",
                table: "Products",
                columns: new[] { "StoreId", "IsActive", "IsDeleted" });

            migrationBuilder.CreateIndex(
                name: "IX_ProductItems_ProductId_Price",
                schema: "ecom",
                table: "ProductItems",
                columns: new[] { "ProductId", "Price" });

            migrationBuilder.CreateIndex(
                name: "IX_ProductItems_SKU",
                schema: "ecom",
                table: "ProductItems",
                column: "SKU",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductImages_ProductId_SortOrder",
                schema: "ecom",
                table: "ProductImages",
                columns: new[] { "ProductId", "SortOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_ProductImages_ProductItemId",
                schema: "ecom",
                table: "ProductImages",
                column: "ProductItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductConfirms_InvarientOptionId",
                schema: "ecom",
                table: "ProductConfirms",
                column: "InvarientOptionId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductConfirms_ProductItemId_InvarientOptionId",
                schema: "ecom",
                table: "ProductConfirms",
                columns: new[] { "ProductItemId", "InvarientOptionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductCategories_CategoryId",
                schema: "ecom",
                table: "ProductCategories",
                column: "CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductConfirms_InvarientOptions_InvarientOptionId",
                schema: "ecom",
                table: "ProductConfirms",
                column: "InvarientOptionId",
                principalSchema: "ecom",
                principalTable: "InvarientOptions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductConfirms_ProductItems_ProductItemId",
                schema: "ecom",
                table: "ProductConfirms",
                column: "ProductItemId",
                principalSchema: "ecom",
                principalTable: "ProductItems",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductImages_ProductItems_ProductItemId",
                schema: "ecom",
                table: "ProductImages",
                column: "ProductItemId",
                principalSchema: "ecom",
                principalTable: "ProductItems",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductConfirms_InvarientOptions_InvarientOptionId",
                schema: "ecom",
                table: "ProductConfirms");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductConfirms_ProductItems_ProductItemId",
                schema: "ecom",
                table: "ProductConfirms");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductImages_ProductItems_ProductItemId",
                schema: "ecom",
                table: "ProductImages");

            migrationBuilder.DropIndex(
                name: "IX_Products_StoreId_IsActive_IsDeleted",
                schema: "ecom",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_ProductItems_ProductId_Price",
                schema: "ecom",
                table: "ProductItems");

            migrationBuilder.DropIndex(
                name: "IX_ProductItems_SKU",
                schema: "ecom",
                table: "ProductItems");

            migrationBuilder.DropIndex(
                name: "IX_ProductImages_ProductId_SortOrder",
                schema: "ecom",
                table: "ProductImages");

            migrationBuilder.DropIndex(
                name: "IX_ProductImages_ProductItemId",
                schema: "ecom",
                table: "ProductImages");

            migrationBuilder.DropIndex(
                name: "IX_ProductConfirms_InvarientOptionId",
                schema: "ecom",
                table: "ProductConfirms");

            migrationBuilder.DropIndex(
                name: "IX_ProductConfirms_ProductItemId_InvarientOptionId",
                schema: "ecom",
                table: "ProductConfirms");

            migrationBuilder.DropColumn(
                name: "AltText",
                schema: "ecom",
                table: "ProductImages");

            migrationBuilder.DropColumn(
                name: "IsPrimary",
                schema: "ecom",
                table: "ProductImages");

            migrationBuilder.DropColumn(
                name: "ProductItemId",
                schema: "ecom",
                table: "ProductImages");

            migrationBuilder.DropColumn(
                name: "SortOrder",
                schema: "ecom",
                table: "ProductImages");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "ecom",
                table: "Products",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(4000)",
                oldMaxLength: 4000);

            migrationBuilder.AddColumn<string>(
                name: "CategoriesId",
                schema: "ecom",
                table: "Products",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql(@"
UPDATE p SET p.[CategoriesId] = x.[Ids]
FROM [ecom].[Products] p
INNER JOIN (
    SELECT [ProductId], STRING_AGG(CAST([CategoryId] AS nvarchar(20)), ',') AS [Ids]
    FROM [ecom].[ProductCategories]
    GROUP BY [ProductId]
) x ON x.[ProductId] = p.[Id];");

            migrationBuilder.DropTable(
                name: "ProductCategories",
                schema: "ecom");

            migrationBuilder.Sql("UPDATE [ecom].[ProductItems] SET [Image] = N'' WHERE [Image] IS NULL;");

            migrationBuilder.AlterColumn<string>(
                name: "Image",
                schema: "ecom",
                table: "ProductItems",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductItems_ProductId",
                schema: "ecom",
                table: "ProductItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductImages_ProductId",
                schema: "ecom",
                table: "ProductImages",
                column: "ProductId");
        }
    }
}
