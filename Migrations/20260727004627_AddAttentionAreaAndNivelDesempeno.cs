using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Back_end_clases.Migrations
{
    /// <inheritdoc />
    public partial class AddAttentionAreaAndNivelDesempeno : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "attention_area_id",
                table: "materiales",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "nivel_desempeno",
                table: "materiales",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "attention_area_id",
                table: "materiales");

            migrationBuilder.DropColumn(
                name: "nivel_desempeno",
                table: "materiales");
        }
    }
}
