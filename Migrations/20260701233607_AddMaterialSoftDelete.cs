using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Back_end_clases.Migrations
{
    /// <inheritdoc />
    public partial class AddMaterialSoftDelete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "deleted_at",
                table: "materiales",
                type: "timestamp with time zone",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "deleted_at",
                table: "materiales");
        }
    }
}
