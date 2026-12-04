using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BelgeKasa.Migrations
{
    /// <inheritdoc />
    public partial class KvkkAlanlariEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "KvkkHassasVeriIceriyor",
                table: "Belgeler",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "TespitEdilenVeriTurleri",
                table: "Belgeler",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "KvkkHassasVeriIceriyor",
                table: "Belgeler");

            migrationBuilder.DropColumn(
                name: "TespitEdilenVeriTurleri",
                table: "Belgeler");
        }
    }
}
