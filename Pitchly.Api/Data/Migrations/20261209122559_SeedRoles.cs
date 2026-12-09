using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Pitchly.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "roles",
                columns: new[] { "id", "concurrency_stamp", "name", "normalized_name" },
                values: new object[,]
                {
                    { new Guid("879128fb-800f-4bb5-afa9-72adda241f0d"), "admin-role-v1", "Admin", "ADMIN" },
                    { new Guid("a73a10d4-766b-460a-a22e-3fbd9cc14a08"), "owner-role-v1", "Owner", "OWNER" },
                    { new Guid("c51720e5-6a93-4e43-89ba-a1ac42ccff9a"), "player-role-v1", "Player", "PLAYER" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "roles",
                keyColumn: "id",
                keyValue: new Guid("879128fb-800f-4bb5-afa9-72adda241f0d"));

            migrationBuilder.DeleteData(
                table: "roles",
                keyColumn: "id",
                keyValue: new Guid("a73a10d4-766b-460a-a22e-3fbd9cc14a08"));

            migrationBuilder.DeleteData(
                table: "roles",
                keyColumn: "id",
                keyValue: new Guid("c51720e5-6a93-4e43-89ba-a1ac42ccff9a"));
        }
    }
}
