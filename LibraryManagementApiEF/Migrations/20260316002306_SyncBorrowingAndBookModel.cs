using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LibraryManagementApiEF.Migrations
{
    /// <inheritdoc />
    public partial class SyncBorrowingAndBookModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsAvailableForBorrowing",
                table: "Books");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsAvailableForBorrowing",
                table: "Books",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);
        }
    }
}
