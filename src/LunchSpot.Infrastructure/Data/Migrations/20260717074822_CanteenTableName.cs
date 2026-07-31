using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LunchSpot.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class CanteenTableName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Name",
                table: "CameraSettings");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "CanteenTables",
                type: "TEXT",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DeviceName",
                table: "CameraSettings",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DevicePath",
                table: "CameraSettings",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Name",
                table: "CanteenTables");

            migrationBuilder.DropColumn(
                name: "DeviceName",
                table: "CameraSettings");

            migrationBuilder.DropColumn(
                name: "DevicePath",
                table: "CameraSettings");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "CameraSettings",
                type: "TEXT",
                maxLength: 100,
                nullable: false,
                defaultValue: "");
        }
    }
}
