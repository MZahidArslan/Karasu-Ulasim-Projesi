using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace uluşaım_sitesi.Migrations
{
    /// <inheritdoc />
    public partial class AddHatSeferSaatleri : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HatSeferSaatleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    HatId = table.Column<int>(type: "INTEGER", nullable: false),
                    KalkisNoktasi = table.Column<string>(type: "TEXT", nullable: false),
                    HaftaIci = table.Column<string>(type: "TEXT", nullable: true),
                    Cumartesi = table.Column<string>(type: "TEXT", nullable: true),
                    Pazar = table.Column<string>(type: "TEXT", nullable: true),
                    SiraNo = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HatSeferSaatleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HatSeferSaatleri_Hatlar_HatId",
                        column: x => x.HatId,
                        principalTable: "Hatlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HatSeferSaatleri_HatId",
                table: "HatSeferSaatleri",
                column: "HatId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HatSeferSaatleri");
        }
    }
}
