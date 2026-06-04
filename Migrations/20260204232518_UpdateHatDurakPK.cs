using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace uluşaım_sitesi.Migrations
{
    /// <inheritdoc />
    public partial class UpdateHatDurakPK : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_HatDuraklar",
                table: "HatDuraklar");

            migrationBuilder.AddPrimaryKey(
                name: "PK_HatDuraklar",
                table: "HatDuraklar",
                columns: new[] { "HatId", "DurakId", "DonusMu" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_HatDuraklar",
                table: "HatDuraklar");

            migrationBuilder.AddPrimaryKey(
                name: "PK_HatDuraklar",
                table: "HatDuraklar",
                columns: new[] { "HatId", "DurakId" });
        }
    }
}
