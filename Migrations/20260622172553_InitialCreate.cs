using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Back_end_clases.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("CREATE EXTENSION IF NOT EXISTS \"uuid-ossp\";");

            migrationBuilder.CreateTable(
                name: "dimensiones_cie",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "text", nullable: false),
                    color_hex = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_dimensiones_cie", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "ref_niveles_educativos",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ref_niveles_educativos", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "tipos_material",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "text", nullable: false),
                    descripcion = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tipos_material", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "indicadores_cie",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    dimension_id = table.Column<int>(type: "integer", nullable: false),
                    codigo = table.Column<string>(type: "text", nullable: false),
                    nombre = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_indicadores_cie", x => x.id);
                    table.ForeignKey(
                        name: "fk_indicadores_cie_dimensiones_cie_dimension_id",
                        column: x => x.dimension_id,
                        principalTable: "dimensiones_cie",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "materiales",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "text", nullable: false),
                    descripcion = table.Column<string>(type: "text", nullable: false),
                    tipo_id = table.Column<int>(type: "integer", nullable: false),
                    nivel_id = table.Column<int>(type: "integer", nullable: false),
                    grado_minimo = table.Column<int>(type: "integer", nullable: false),
                    grado_maximo = table.Column<int>(type: "integer", nullable: false),
                    dimension_id = table.Column<int>(type: "integer", nullable: true),
                    creador_id = table.Column<Guid>(type: "uuid", nullable: false),
                    archivo_url = table.Column<string>(type: "text", nullable: true),
                    archivo_r2key = table.Column<string>(type: "text", nullable: true),
                    contenido_json = table.Column<string>(type: "jsonb", nullable: true),
                    criterios_json = table.Column<string>(type: "jsonb", nullable: true),
                    publicado = table.Column<bool>(type: "boolean", nullable: false),
                    evaluacion_auto = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_materiales", x => x.id);
                    table.CheckConstraint("CK_Material_Grado", "grado_minimo >= 1 AND grado_maximo <= 6");
                    table.ForeignKey(
                        name: "fk_materiales_dimensiones_cie_dimension_id",
                        column: x => x.dimension_id,
                        principalTable: "dimensiones_cie",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_materiales_ref_niveles_educativos_nivel_id",
                        column: x => x.nivel_id,
                        principalTable: "ref_niveles_educativos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_materiales_tipos_material_tipo_id",
                        column: x => x.tipo_id,
                        principalTable: "tipos_material",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "subindicadores_cie",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    indicador_id = table.Column<int>(type: "integer", nullable: false),
                    codigo = table.Column<string>(type: "text", nullable: false),
                    nombre = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_subindicadores_cie", x => x.id);
                    table.ForeignKey(
                        name: "fk_subindicadores_cie_indicadores_cie_indicador_id",
                        column: x => x.indicador_id,
                        principalTable: "indicadores_cie",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "asignaciones",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    material_id = table.Column<int>(type: "integer", nullable: false),
                    asignado_por = table.Column<Guid>(type: "uuid", nullable: false),
                    ciclo_id = table.Column<int>(type: "integer", nullable: false),
                    fecha_limite = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    instrucciones = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_asignaciones", x => x.id);
                    table.ForeignKey(
                        name: "fk_asignaciones_materiales_material_id",
                        column: x => x.material_id,
                        principalTable: "materiales",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "dialogos",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    material_id = table.Column<int>(type: "integer", nullable: false),
                    personaje_json = table.Column<string>(type: "jsonb", nullable: false),
                    escenas_json = table.Column<string>(type: "jsonb", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_dialogos", x => x.id);
                    table.ForeignKey(
                        name: "fk_dialogos_materiales_material_id",
                        column: x => x.material_id,
                        principalTable: "materiales",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "material_tags",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    material_id = table.Column<int>(type: "integer", nullable: false),
                    tag = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_material_tags", x => x.id);
                    table.ForeignKey(
                        name: "fk_material_tags_materiales_material_id",
                        column: x => x.material_id,
                        principalTable: "materiales",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "asignacion_alumnos",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    asignacion_id = table.Column<int>(type: "integer", nullable: false),
                    alumno_id = table.Column<Guid>(type: "uuid", nullable: false),
                    estado = table.Column<string>(type: "text", nullable: false),
                    respuesta_json = table.Column<string>(type: "jsonb", nullable: true),
                    evidencia_urls = table.Column<List<string>>(type: "text[]", nullable: false),
                    evaluacion_auto_json = table.Column<string>(type: "jsonb", nullable: true),
                    calificacion_manual = table.Column<string>(type: "jsonb", nullable: true),
                    retroalimentacion = table.Column<string>(type: "text", nullable: true),
                    evaluado_por = table.Column<Guid>(type: "uuid", nullable: true),
                    fecha_evaluacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_asignacion_alumnos", x => x.id);
                    table.ForeignKey(
                        name: "fk_asignacion_alumnos_asignaciones_asignacion_id",
                        column: x => x.asignacion_id,
                        principalTable: "asignaciones",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "dialogo_progreso",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    dialogo_id = table.Column<int>(type: "integer", nullable: false),
                    alumno_id = table.Column<Guid>(type: "uuid", nullable: false),
                    escena_actual = table.Column<int>(type: "integer", nullable: false),
                    respuestas_json = table.Column<string>(type: "jsonb", nullable: false),
                    puntaje = table.Column<decimal>(type: "numeric", nullable: true),
                    completado = table.Column<bool>(type: "boolean", nullable: false),
                    fecha_fin = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_dialogo_progreso", x => x.id);
                    table.ForeignKey(
                        name: "fk_dialogo_progreso_dialogos_dialogo_id",
                        column: x => x.dialogo_id,
                        principalTable: "dialogos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "ref_niveles_educativos",
                columns: new[] { "id", "nombre" },
                values: new object[,]
                {
                    { 1, "PREESCOLAR" },
                    { 2, "PRIMARIA" },
                    { 3, "SECUNDARIA" },
                    { 4, "CAM" }
                });

            migrationBuilder.CreateIndex(
                name: "ix_asignacion_alumnos_asignacion_id",
                table: "asignacion_alumnos",
                column: "asignacion_id");

            migrationBuilder.CreateIndex(
                name: "ix_asignaciones_material_id",
                table: "asignaciones",
                column: "material_id");

            migrationBuilder.CreateIndex(
                name: "ix_dialogo_progreso_dialogo_id",
                table: "dialogo_progreso",
                column: "dialogo_id");

            migrationBuilder.CreateIndex(
                name: "ix_dialogos_material_id",
                table: "dialogos",
                column: "material_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_indicadores_cie_dimension_id",
                table: "indicadores_cie",
                column: "dimension_id");

            migrationBuilder.CreateIndex(
                name: "ix_material_tags_material_id",
                table: "material_tags",
                column: "material_id");

            migrationBuilder.CreateIndex(
                name: "ix_materiales_dimension_id",
                table: "materiales",
                column: "dimension_id");

            migrationBuilder.CreateIndex(
                name: "ix_materiales_nivel_id",
                table: "materiales",
                column: "nivel_id");

            migrationBuilder.CreateIndex(
                name: "ix_materiales_tipo_id",
                table: "materiales",
                column: "tipo_id");

            migrationBuilder.CreateIndex(
                name: "ix_subindicadores_cie_indicador_id",
                table: "subindicadores_cie",
                column: "indicador_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "asignacion_alumnos");

            migrationBuilder.DropTable(
                name: "dialogo_progreso");

            migrationBuilder.DropTable(
                name: "material_tags");

            migrationBuilder.DropTable(
                name: "subindicadores_cie");

            migrationBuilder.DropTable(
                name: "asignaciones");

            migrationBuilder.DropTable(
                name: "dialogos");

            migrationBuilder.DropTable(
                name: "indicadores_cie");

            migrationBuilder.DropTable(
                name: "materiales");

            migrationBuilder.DropTable(
                name: "dimensiones_cie");

            migrationBuilder.DropTable(
                name: "ref_niveles_educativos");

            migrationBuilder.DropTable(
                name: "tipos_material");
        }
    }
}
