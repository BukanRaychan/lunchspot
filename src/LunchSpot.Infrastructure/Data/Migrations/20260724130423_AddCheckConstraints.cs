using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LunchSpot.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCheckConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddCheckConstraint(
                name: "CK_YoloConfigurations_ConfidenceThreshold",
                table: "YoloConfigurations",
                sql: "ConfidenceThreshold > 0 AND ConfidenceThreshold < 1");

            migrationBuilder.AddCheckConstraint(
                name: "CK_YoloConfigurations_IouThreshold",
                table: "YoloConfigurations",
                sql: "IouThreshold > 0 AND IouThreshold < 1");

            migrationBuilder.AddCheckConstraint(
                name: "CK_CameraSettings_DelayedIntervalSeconds",
                table: "CameraSettings",
                sql: "DelayedIntervalSeconds > 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_YoloConfigurations_ConfidenceThreshold",
                table: "YoloConfigurations");

            migrationBuilder.DropCheckConstraint(
                name: "CK_YoloConfigurations_IouThreshold",
                table: "YoloConfigurations");

            migrationBuilder.DropCheckConstraint(
                name: "CK_CameraSettings_DelayedIntervalSeconds",
                table: "CameraSettings");
        }
    }
}
