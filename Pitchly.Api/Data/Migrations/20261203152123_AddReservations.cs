using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pitchly.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddReservations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:PostgresExtension:btree_gist", ",,");

            migrationBuilder.CreateTable(
                name: "reservations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    pitch_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    starts_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ends_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    hold_expires_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    total_price = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    deposit_amount = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    cancelled_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    cancelled_by = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    cancellation_reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_reservations", x => x.id);
                    table.CheckConstraint("ck_reservations_cancelled_has_details", "status <> 'Cancelled' OR (cancelled_at IS NOT NULL AND cancelled_by IS NOT NULL)");
                    table.CheckConstraint("ck_reservations_pending_has_hold", "status <> 'PendingPayment' OR hold_expires_at IS NOT NULL");
                    table.CheckConstraint("ck_reservations_prices", "total_price >= 0 AND deposit_amount >= 0 AND deposit_amount <= total_price");
                    table.CheckConstraint("ck_reservations_time_range", "ends_at > starts_at");
                    table.ForeignKey(
                        name: "fk_reservations_pitches_pitch_id",
                        column: x => x.pitch_id,
                        principalTable: "pitches",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_reservations_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_reservations_pitch_id_starts_at",
                table: "reservations",
                columns: new[] { "pitch_id", "starts_at" });

            migrationBuilder.CreateIndex(
                name: "ix_reservations_user_id_starts_at",
                table: "reservations",
                columns: new[] { "user_id", "starts_at" });

            migrationBuilder.CreateIndex(
                name: "ux_reservations_user_pending_hold",
                table: "reservations",
                column: "user_id",
                unique: true,
                filter: "status = 'PendingPayment'");

            migrationBuilder.Sql("""
                ALTER TABLE reservations
                ADD CONSTRAINT ex_reservations_no_overlap
                EXCLUDE USING gist (
                    pitch_id WITH =,
                    tstzrange(starts_at, ends_at, '[)') WITH &&
                )
                WHERE (status IN ('PendingPayment', 'Confirmed'));
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "reservations");

            migrationBuilder.AlterDatabase()
                .OldAnnotation("Npgsql:PostgresExtension:btree_gist", ",,");
        }
    }
}
