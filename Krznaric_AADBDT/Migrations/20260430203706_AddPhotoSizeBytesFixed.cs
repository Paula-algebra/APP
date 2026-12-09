using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Krznaric_AADBDT.Migrations
{
    /// <inheritdoc />
    public partial class AddPhotoSizeBytesFixed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "SizeBytes",
                table: "Photos",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0L);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SizeBytes",
                table: "Photos");
        }
    }
}
