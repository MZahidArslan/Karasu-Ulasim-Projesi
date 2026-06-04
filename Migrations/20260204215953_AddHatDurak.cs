using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace uluşaım_sitesi.Migrations
{
    /// <inheritdoc />
    public partial class AddHatDurak : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HatDuraklar",
                columns: table => new
                {
                    HatId = table.Column<int>(type: "INTEGER", nullable: false),
                    DurakId = table.Column<int>(type: "INTEGER", nullable: false),
                    SiraNo = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HatDuraklar", x => new { x.HatId, x.DurakId });
                    table.ForeignKey(
                        name: "FK_HatDuraklar_Duraklar_DurakId",
                        column: x => x.DurakId,
                        principalTable: "Duraklar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HatDuraklar_Hatlar_HatId",
                        column: x => x.HatId,
                        principalTable: "Hatlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HatDuraklar_DurakId",
                table: "HatDuraklar",
                column: "DurakId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HatDuraklar");
        }
    }
}
