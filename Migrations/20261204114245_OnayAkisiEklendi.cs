using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BelgeKasa.Migrations
{
    /// <inheritdoc />
    public partial class OnayAkisiEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OnayDurumu",
                table: "Belgeler",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "OnaylayanKisi",
                table: "Belgeler",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OnayDurumu",
                table: "Belgeler");

            migrationBuilder.DropColumn(
                name: "OnaylayanKisi",
                table: "Belgeler");
        }
    }
}
