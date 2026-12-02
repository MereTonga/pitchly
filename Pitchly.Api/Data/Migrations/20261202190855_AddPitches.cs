using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pitchly.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddPitches : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "pitches",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    is_indoor = table.Column<bool>(type: "boolean", nullable: false),
                    players_per_side = table.Column<int>(type: "integer", nullable: false),
                    hourly_price = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    open_time = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    close_time = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    facility_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_pitches", x => x.id);
                    table.CheckConstraint("ck_pitches_close_time_full_hour", "EXTRACT(MINUTE FROM close_time) = 0 AND EXTRACT(SECOND FROM close_time) = 0");
                    table.CheckConstraint("ck_pitches_hourly_price", "hourly_price > 0");
                    table.CheckConstraint("ck_pitches_open_close_differ", "open_time <> close_time");
                    table.CheckConstraint("ck_pitches_open_time_full_hour", "EXTRACT(MINUTE FROM open_time) = 0 AND EXTRACT(SECOND FROM open_time) = 0");
                    table.CheckConstraint("ck_pitches_players_per_side", "players_per_side BETWEEN 5 AND 11");
                    table.ForeignKey(
                        name: "fk_pitches_facilities_facility_id",
                        column: x => x.facility_id,
                        principalTable: "facilities",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_pitches_facility_id_name",
                table: "pitches",
                columns: new[] { "facility_id", "name" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "pitches");
        }
    }
}
