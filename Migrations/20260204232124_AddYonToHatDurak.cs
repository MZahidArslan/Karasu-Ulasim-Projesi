using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace uluşaım_sitesi.Migrations
{
    /// <inheritdoc />
    public partial class AddYonToHatDurak : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "DonusMu",
                table: "HatDuraklar",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DonusMu",
                table: "HatDuraklar");
        }
    }
}
