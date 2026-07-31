using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LunchSpot.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddOccupancySettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OccupancySettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PersonEnterThresholdSeconds = table.Column<double>(type: "REAL", nullable: false),
                    ChairEnterThresholdSeconds = table.Column<double>(type: "REAL", nullable: false),
                    PersonExitThresholdSeconds = table.Column<double>(type: "REAL", nullable: false),
                    ChairExitThresholdSeconds = table.Column<double>(type: "REAL", nullable: false),
                    MinimumOverlapThreshold = table.Column<double>(type: "REAL", nullable: false),
                    CacheDuration = table.Column<TimeSpan>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OccupancySettings", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OccupancySettings");
        }
    }
}
