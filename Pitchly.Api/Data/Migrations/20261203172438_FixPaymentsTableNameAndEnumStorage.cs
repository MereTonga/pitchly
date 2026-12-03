using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pitchly.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class FixPaymentsTableNameAndEnumStorage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_payment_reservations_reservation_id",
                table: "payment");

            migrationBuilder.DropPrimaryKey(
                name: "pk_payment",
                table: "payment");

            migrationBuilder.RenameTable(
                name: "payment",
                newName: "payments");

            migrationBuilder.RenameIndex(
                name: "ix_payment_reservation_id",
                table: "payments",
                newName: "ix_payments_reservation_id");

            migrationBuilder.RenameIndex(
                name: "ix_payment_provider_provider_reference",
                table: "payments",
                newName: "ix_payments_provider_provider_reference");

            migrationBuilder.AlterColumn<string>(
                name: "type",
                table: "payments",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "payments",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldMaxLength: 20);

            migrationBuilder.AddPrimaryKey(
                name: "pk_payments",
                table: "payments",
                column: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_payments_reservations_reservation_id",
                table: "payments",
                column: "reservation_id",
                principalTable: "reservations",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_payments_reservations_reservation_id",
                table: "payments");

            migrationBuilder.DropPrimaryKey(
                name: "pk_payments",
                table: "payments");

            migrationBuilder.RenameTable(
                name: "payments",
                newName: "payment");

            migrationBuilder.RenameIndex(
                name: "ix_payments_reservation_id",
                table: "payment",
                newName: "ix_payment_reservation_id");

            migrationBuilder.RenameIndex(
                name: "ix_payments_provider_provider_reference",
                table: "payment",
                newName: "ix_payment_provider_provider_reference");

            migrationBuilder.AlterColumn<int>(
                name: "type",
                table: "payment",
                type: "integer",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<int>(
                name: "status",
                table: "payment",
                type: "integer",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20);

            migrationBuilder.AddPrimaryKey(
                name: "pk_payment",
                table: "payment",
                column: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_payment_reservations_reservation_id",
                table: "payment",
                column: "reservation_id",
                principalTable: "reservations",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
