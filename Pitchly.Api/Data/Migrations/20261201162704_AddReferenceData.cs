using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Pitchly.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddReferenceData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "amenities",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false),
                    name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_amenities", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "districts",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false),
                    name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_districts", x => x.id);
                });

            migrationBuilder.InsertData(
                table: "amenities",
                columns: new[] { "id", "name" },
                values: new object[,]
                {
                    { 1, "Duş" },
                    { 2, "Soyunma odası" },
                    { 3, "Tuvalet" },
                    { 4, "Otopark" },
                    { 5, "Krampon kiralama" },
                    { 6, "Kafeterya" }
                });

            migrationBuilder.InsertData(
                table: "districts",
                columns: new[] { "id", "name" },
                values: new object[,]
                {
                    { 1, "Adalar" },
                    { 2, "Arnavutköy" },
                    { 3, "Ataşehir" },
                    { 4, "Avcılar" },
                    { 5, "Bağcılar" },
                    { 6, "Bahçelievler" },
                    { 7, "Bakırköy" },
                    { 8, "Başakşehir" },
                    { 9, "Bayrampaşa" },
                    { 10, "Beşiktaş" },
                    { 11, "Beykoz" },
                    { 12, "Beylikdüzü" },
                    { 13, "Beyoğlu" },
                    { 14, "Büyükçekmece" },
                    { 15, "Çatalca" },
                    { 16, "Çekmeköy" },
                    { 17, "Esenler" },
                    { 18, "Esenyurt" },
                    { 19, "Eyüpsultan" },
                    { 20, "Fatih" },
                    { 21, "Gaziosmanpaşa" },
                    { 22, "Güngören" },
                    { 23, "Kadıköy" },
                    { 24, "Kağıthane" },
                    { 25, "Kartal" },
                    { 26, "Küçükçekmece" },
                    { 27, "Maltepe" },
                    { 28, "Pendik" },
                    { 29, "Sancaktepe" },
                    { 30, "Sarıyer" },
                    { 31, "Silivri" },
                    { 32, "Sultanbeyli" },
                    { 33, "Sultangazi" },
                    { 34, "Şile" },
                    { 35, "Şişli" },
                    { 36, "Tuzla" },
                    { 37, "Ümraniye" },
                    { 38, "Üsküdar" },
                    { 39, "Zeytinburnu" }
                });

            migrationBuilder.CreateIndex(
                name: "ix_amenities_name",
                table: "amenities",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_districts_name",
                table: "districts",
                column: "name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "amenities");

            migrationBuilder.DropTable(
                name: "districts");
        }
    }
}
