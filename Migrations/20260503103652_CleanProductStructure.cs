using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace nyatproje.Migrations
{
    /// <inheritdoc />
    public partial class CleanProductStructure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "StateName",
                table: "Orders",
                newName: "Status");

            migrationBuilder.AlterColumn<string>(
                name: "ProductType",
                table: "Products",
                type: "character varying(13)",
                maxLength: 13,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(8)",
                oldMaxLength: 8);

            migrationBuilder.AddColumn<int>(
                name: "CompositeProductId",
                table: "Products",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_CompositeProductId",
                table: "Products",
                column: "CompositeProductId");

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Products_CompositeProductId",
                table: "Products",
                column: "CompositeProductId",
                principalTable: "Products",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Products_Products_CompositeProductId",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Products_CompositeProductId",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "CompositeProductId",
                table: "Products");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "Orders",
                newName: "StateName");

            migrationBuilder.AlterColumn<string>(
                name: "ProductType",
                table: "Products",
                type: "character varying(8)",
                maxLength: 8,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(13)",
                oldMaxLength: 13);
        }
    }
}
