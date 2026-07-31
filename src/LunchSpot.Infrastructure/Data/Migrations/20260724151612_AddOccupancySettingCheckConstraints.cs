using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LunchSpot.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddOccupancySettingCheckConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddCheckConstraint(
                name: "CK_OccupancySettings_ChairEnterThresholdSeconds",
                table: "OccupancySettings",
                sql: "ChairEnterThresholdSeconds >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_OccupancySettings_ChairExitThresholdSeconds",
                table: "OccupancySettings",
                sql: "ChairExitThresholdSeconds >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_OccupancySettings_MinimumOverlapThreshold",
                table: "OccupancySettings",
                sql: "MinimumOverlapThreshold > 0 AND MinimumOverlapThreshold < 1");

            migrationBuilder.AddCheckConstraint(
                name: "CK_OccupancySettings_PersonEnterThresholdSeconds",
                table: "OccupancySettings",
                sql: "PersonEnterThresholdSeconds >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_OccupancySettings_PersonExitThresholdSeconds",
                table: "OccupancySettings",
                sql: "PersonExitThresholdSeconds >= 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_OccupancySettings_ChairEnterThresholdSeconds",
                table: "OccupancySettings");

            migrationBuilder.DropCheckConstraint(
                name: "CK_OccupancySettings_ChairExitThresholdSeconds",
                table: "OccupancySettings");

            migrationBuilder.DropCheckConstraint(
                name: "CK_OccupancySettings_MinimumOverlapThreshold",
                table: "OccupancySettings");

            migrationBuilder.DropCheckConstraint(
                name: "CK_OccupancySettings_PersonEnterThresholdSeconds",
                table: "OccupancySettings");

            migrationBuilder.DropCheckConstraint(
                name: "CK_OccupancySettings_PersonExitThresholdSeconds",
                table: "OccupancySettings");
        }
    }
}
