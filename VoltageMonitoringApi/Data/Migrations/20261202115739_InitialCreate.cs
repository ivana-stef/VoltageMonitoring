using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VoltageMonitoringApi.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "transformers",
                columns: table => new
                {
                    asset_id = table.Column<int>(type: "integer", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    region = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    health = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_transformers", x => x.asset_id);
                    table.CheckConstraint("ck_transformers_health", "health BETWEEN 1 AND 5");
                });

            migrationBuilder.CreateTable(
                name: "voltage_readings",
                columns: table => new
                {
                    asset_id = table.Column<int>(type: "integer", nullable: false),
                    voltage = table.Column<float>(type: "real", nullable: false),
                    timestamp = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_voltage_readings", x => new { x.asset_id, x.timestamp });
                    table.ForeignKey(
                        name: "fk_voltage_readings_transformers_asset_id",
                        column: x => x.asset_id,
                        principalTable: "transformers",
                        principalColumn: "asset_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_transformers_health",
                table: "transformers",
                column: "health");

            migrationBuilder.CreateIndex(
                name: "ix_transformers_name",
                table: "transformers",
                column: "name");

            migrationBuilder.CreateIndex(
                name: "ix_transformers_region",
                table: "transformers",
                column: "region");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "voltage_readings");

            migrationBuilder.DropTable(
                name: "transformers");
        }
    }
}
