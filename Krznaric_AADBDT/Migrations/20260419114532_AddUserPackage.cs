using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Krznaric_AADBDT.Migrations
{
    /// <inheritdoc />
    public partial class AddUserPackage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Package",
                table: "AspNetUsers",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Package",
                table: "AspNetUsers");
        }
    }
}
