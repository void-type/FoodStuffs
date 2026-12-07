using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodStuffs.Model.Migrations
{
    /// <inheritdoc />
    public partial class AddGroceryItemImages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "RecipeId",
                table: "Image",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "GroceryItemId",
                table: "Image",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PinnedImageId",
                table: "GroceryItem",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Image_GroceryItemId",
                table: "Image",
                column: "GroceryItemId");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Image_ExactlyOneOwner",
                table: "Image",
                sql: "([RecipeId] IS NULL AND [GroceryItemId] IS NOT NULL) OR ([RecipeId] IS NOT NULL AND [GroceryItemId] IS NULL)");

            migrationBuilder.CreateIndex(
                name: "IX_GroceryItem_PinnedImageId",
                table: "GroceryItem",
                column: "PinnedImageId");

            migrationBuilder.AddForeignKey(
                name: "FK_GroceryItem_Image_PinnedImageId",
                table: "GroceryItem",
                column: "PinnedImageId",
                principalTable: "Image",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Image_GroceryItem_GroceryItemId",
                table: "Image",
                column: "GroceryItemId",
                principalTable: "GroceryItem",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Grocery item images can't exist without the new columns, so they are discarded.
            migrationBuilder.Sql("UPDATE [GroceryItem] SET [PinnedImageId] = NULL WHERE [PinnedImageId] IS NOT NULL");
            migrationBuilder.Sql("DELETE FROM [Image] WHERE [RecipeId] IS NULL");

            migrationBuilder.DropForeignKey(
                name: "FK_GroceryItem_Image_PinnedImageId",
                table: "GroceryItem");

            migrationBuilder.DropForeignKey(
                name: "FK_Image_GroceryItem_GroceryItemId",
                table: "Image");

            migrationBuilder.DropIndex(
                name: "IX_Image_GroceryItemId",
                table: "Image");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Image_ExactlyOneOwner",
                table: "Image");

            migrationBuilder.DropIndex(
                name: "IX_GroceryItem_PinnedImageId",
                table: "GroceryItem");

            migrationBuilder.DropColumn(
                name: "GroceryItemId",
                table: "Image");

            migrationBuilder.DropColumn(
                name: "PinnedImageId",
                table: "GroceryItem");

            migrationBuilder.AlterColumn<int>(
                name: "RecipeId",
                table: "Image",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
