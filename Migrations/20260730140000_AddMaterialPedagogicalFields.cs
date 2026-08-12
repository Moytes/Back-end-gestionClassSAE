using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Back_end_clases.Migrations
{
    /// <inheritdoc />
    public partial class AddMaterialPedagogicalFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<short>(
                name: "duracion_estimada_min",
                table: "materiales",
                type: "smallint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "instrucciones_aplicacion",
                table: "materiales",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "materiales_necesarios",
                table: "materiales",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "perfil_recomendado",
                table: "materiales",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "duracion_estimada_min",
                table: "materiales");

            migrationBuilder.DropColumn(
                name: "instrucciones_aplicacion",
                table: "materiales");

            migrationBuilder.DropColumn(
                name: "materiales_necesarios",
                table: "materiales");

            migrationBuilder.DropColumn(
                name: "perfil_recomendado",
                table: "materiales");
        }
    }
}
