using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Testing.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCategoryModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "status",
                table: "Category",
                newName: "Status");

            migrationBuilder.RenameColumn(
                name: "isActive",
                table: "Category",
                newName: "IsActive");

            migrationBuilder.RenameColumn(
                name: "description",
                table: "Category",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "categoryId",
                table: "Category",
                newName: "CategoryId");

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "Category",
                type: "bit",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Category",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Status",
                table: "Category",
                newName: "status");

            migrationBuilder.RenameColumn(
                name: "IsActive",
                table: "Category",
                newName: "isActive");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "Category",
                newName: "description");

            migrationBuilder.RenameColumn(
                name: "CategoryId",
                table: "Category",
                newName: "categoryId");

            migrationBuilder.AlterColumn<string>(
                name: "isActive",
                table: "Category",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<string>(
                name: "description",
                table: "Category",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }
    }
}
