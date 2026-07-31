using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LunchSpot.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class ChangeCameraSettingCanteenDeleteBehaviorToCascade : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CameraSettings_Canteens_CanteenId",
                table: "CameraSettings");

            migrationBuilder.AddForeignKey(
                name: "FK_CameraSettings_Canteens_CanteenId",
                table: "CameraSettings",
                column: "CanteenId",
                principalTable: "Canteens",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CameraSettings_Canteens_CanteenId",
                table: "CameraSettings");

            migrationBuilder.AddForeignKey(
                name: "FK_CameraSettings_Canteens_CanteenId",
                table: "CameraSettings",
                column: "CanteenId",
                principalTable: "Canteens",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
