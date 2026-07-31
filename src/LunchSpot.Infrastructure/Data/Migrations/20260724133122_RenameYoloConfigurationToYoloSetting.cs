using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LunchSpot.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class RenameYoloConfigurationToYoloSetting : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "YoloConfigurations",
                newName: "YoloSettings");

            migrationBuilder.DropPrimaryKey(
                name: "PK_YoloConfigurations",
                table: "YoloSettings");

            migrationBuilder.DropCheckConstraint(
                name: "CK_YoloConfigurations_ConfidenceThreshold",
                table: "YoloSettings");

            migrationBuilder.DropCheckConstraint(
                name: "CK_YoloConfigurations_IouThreshold",
                table: "YoloSettings");

            migrationBuilder.AddPrimaryKey(
                name: "PK_YoloSettings",
                table: "YoloSettings",
                column: "Id");

            migrationBuilder.AddCheckConstraint(
                name: "CK_YoloSettings_ConfidenceThreshold",
                table: "YoloSettings",
                sql: "ConfidenceThreshold > 0 AND ConfidenceThreshold < 1");

            migrationBuilder.AddCheckConstraint(
                name: "CK_YoloSettings_IouThreshold",
                table: "YoloSettings",
                sql: "IouThreshold > 0 AND IouThreshold < 1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_YoloSettings",
                table: "YoloSettings");

            migrationBuilder.DropCheckConstraint(
                name: "CK_YoloSettings_ConfidenceThreshold",
                table: "YoloSettings");

            migrationBuilder.DropCheckConstraint(
                name: "CK_YoloSettings_IouThreshold",
                table: "YoloSettings");

            migrationBuilder.AddPrimaryKey(
                name: "PK_YoloConfigurations",
                table: "YoloSettings",
                column: "Id");

            migrationBuilder.AddCheckConstraint(
                name: "CK_YoloConfigurations_ConfidenceThreshold",
                table: "YoloSettings",
                sql: "ConfidenceThreshold > 0 AND ConfidenceThreshold < 1");

            migrationBuilder.AddCheckConstraint(
                name: "CK_YoloConfigurations_IouThreshold",
                table: "YoloSettings",
                sql: "IouThreshold > 0 AND IouThreshold < 1");

            migrationBuilder.RenameTable(
                name: "YoloSettings",
                newName: "YoloConfigurations");
        }
    }
}
