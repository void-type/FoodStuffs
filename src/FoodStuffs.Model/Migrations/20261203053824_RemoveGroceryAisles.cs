using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodStuffs.Model.Migrations
{
    /// <inheritdoc />
    public partial class RemoveGroceryAisles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GroceryItem_GroceryAisle_GroceryAisleId",
                table: "GroceryItem");

            migrationBuilder.DropTable(
                name: "GroceryAisle");

            migrationBuilder.DropIndex(
                name: "IX_GroceryItem_GroceryAisleId",
                table: "GroceryItem");

            migrationBuilder.DropColumn(
                name: "GroceryAisleId",
                table: "GroceryItem");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GroceryAisleId",
                table: "GroceryItem",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "GroceryAisle",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Order = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GroceryAisle", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GroceryItem_GroceryAisleId",
                table: "GroceryItem",
                column: "GroceryAisleId");

            migrationBuilder.CreateIndex(
                name: "IX_GroceryAisle_Name",
                table: "GroceryAisle",
                column: "Name",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_GroceryItem_GroceryAisle_GroceryAisleId",
                table: "GroceryItem",
                column: "GroceryAisleId",
                principalTable: "GroceryAisle",
                principalColumn: "Id");
        }
    }
}
