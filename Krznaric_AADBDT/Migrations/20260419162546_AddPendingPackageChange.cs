using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Krznaric_AADBDT.Migrations
{
    /// <inheritdoc />
    public partial class AddPendingPackageChange : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "PackageChangeEffectiveDate",
                table: "AspNetUsers",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PendingPackage",
                table: "AspNetUsers",
                type: "INTEGER",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PackageChangeEffectiveDate",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "PendingPackage",
                table: "AspNetUsers");
        }
    }
}
