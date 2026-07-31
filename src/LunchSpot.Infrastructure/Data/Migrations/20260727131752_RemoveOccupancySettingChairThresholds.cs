using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LunchSpot.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class RemoveOccupancySettingChairThresholds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_OccupancySettings_ChairEnterThresholdSeconds",
                table: "OccupancySettings");

            migrationBuilder.DropCheckConstraint(
                name: "CK_OccupancySettings_ChairExitThresholdSeconds",
                table: "OccupancySettings");

            migrationBuilder.DropColumn(
                name: "ChairEnterThresholdSeconds",
                table: "OccupancySettings");

            migrationBuilder.DropColumn(
                name: "ChairExitThresholdSeconds",
                table: "OccupancySettings");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "ChairEnterThresholdSeconds",
                table: "OccupancySettings",
                type: "REAL",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "ChairExitThresholdSeconds",
                table: "OccupancySettings",
                type: "REAL",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddCheckConstraint(
                name: "CK_OccupancySettings_ChairEnterThresholdSeconds",
                table: "OccupancySettings",
                sql: "ChairEnterThresholdSeconds >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_OccupancySettings_ChairExitThresholdSeconds",
                table: "OccupancySettings",
                sql: "ChairExitThresholdSeconds >= 0");
        }
    }
}
