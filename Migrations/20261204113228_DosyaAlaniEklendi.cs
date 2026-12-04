using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BelgeKasa.Migrations
{
    /// <inheritdoc />
    public partial class DosyaAlaniEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DosyaAdi",
                table: "Belgeler",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DosyaYolu",
                table: "Belgeler",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DosyaAdi",
                table: "Belgeler");

            migrationBuilder.DropColumn(
                name: "DosyaYolu",
                table: "Belgeler");
        }
    }
}
