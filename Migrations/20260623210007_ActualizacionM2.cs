using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Back_end_clases.Migrations
{
    /// <inheritdoc />
    public partial class ActualizacionM2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_indicadores_cie_dimensiones_cie_dimension_id",
                table: "indicadores_cie");

            migrationBuilder.DropForeignKey(
                name: "fk_materiales_tipos_material_tipo_id",
                table: "materiales");

            migrationBuilder.DropForeignKey(
                name: "fk_materiales_dimensiones_cie_dimension_id",
                table: "materiales");

            migrationBuilder.DropForeignKey(
                name: "fk_materiales_ref_niveles_educativos_nivel_id",
                table: "materiales");

            migrationBuilder.DropForeignKey(
                name: "fk_subindicadores_cie_indicadores_cie_indicador_id",
                table: "subindicadores_cie");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Material_Grado",
                table: "materiales");

            migrationBuilder.DropIndex(
                name: "ix_asignacion_alumnos_asignacion_id",
                table: "asignacion_alumnos");

            migrationBuilder.DropPrimaryKey(
                name: "pk_tipos_material",
                table: "tipos_material");

            migrationBuilder.DropPrimaryKey(
                name: "pk_subindicadores_cie",
                table: "subindicadores_cie");

            migrationBuilder.DropPrimaryKey(
                name: "pk_indicadores_cie",
                table: "indicadores_cie");

            migrationBuilder.DropPrimaryKey(
                name: "pk_dimensiones_cie",
                table: "dimensiones_cie");

            migrationBuilder.DropColumn(
                name: "grado_maximo",
                table: "materiales");

            migrationBuilder.DropColumn(
                name: "grado_minimo",
                table: "materiales");

            migrationBuilder.DropColumn(
                name: "created_at",
                table: "dialogo_progreso");

            migrationBuilder.DropColumn(
                name: "created_at",
                table: "asignacion_alumnos");

            migrationBuilder.DropColumn(
                name: "updated_at",
                table: "asignacion_alumnos");

            migrationBuilder.RenameTable(
                name: "tipos_material",
                newName: "cat_tipo_material");

            migrationBuilder.RenameTable(
                name: "subindicadores_cie",
                newName: "cie_subindicadores");

            migrationBuilder.RenameTable(
                name: "indicadores_cie",
                newName: "cie_indicadores");

            migrationBuilder.RenameTable(
                name: "dimensiones_cie",
                newName: "cie_dimensiones");

            migrationBuilder.RenameColumn(
                name: "nombre",
                table: "materiales",
                newName: "titulo");

            migrationBuilder.RenameColumn(
                name: "updated_at",
                table: "dialogo_progreso",
                newName: "fecha_inicio");

            migrationBuilder.RenameColumn(
                name: "created_at",
                table: "asignaciones",
                newName: "fecha_asignacion");

            migrationBuilder.RenameIndex(
                name: "ix_subindicadores_cie_indicador_id",
                table: "cie_subindicadores",
                newName: "ix_cie_subindicadores_indicador_id");

            migrationBuilder.RenameIndex(
                name: "ix_indicadores_cie_dimension_id",
                table: "cie_indicadores",
                newName: "ix_cie_indicadores_dimension_id");

            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:PostgresExtension:uuid-ossp", ",,");

            migrationBuilder.AddColumn<string>(
                name: "clave",
                table: "ref_niveles_educativos",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<int>(
                name: "nivel_id",
                table: "materiales",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<string>(
                name: "descripcion",
                table: "materiales",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddColumn<string>(
                name: "archivo_mime",
                table: "materiales",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "archivo_size",
                table: "materiales",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<short>(
                name: "grado_max",
                table: "materiales",
                type: "smallint",
                nullable: true);

            migrationBuilder.AddColumn<short>(
                name: "grado_min",
                table: "materiales",
                type: "smallint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "thumbnail_r2key",
                table: "materiales",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "thumbnail_url",
                table: "materiales",
                type: "text",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "personaje_json",
                table: "dialogos",
                type: "jsonb",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "jsonb");

            migrationBuilder.AlterColumn<string>(
                name: "escenas_json",
                table: "dialogos",
                type: "jsonb",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "jsonb");

            migrationBuilder.AddColumn<string>(
                name: "descripcion",
                table: "dialogos",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<short>(
                name: "duracion_estimada_min",
                table: "dialogos",
                type: "smallint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "titulo",
                table: "dialogos",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "respuestas_json",
                table: "dialogo_progreso",
                type: "jsonb",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "jsonb");

            migrationBuilder.AlterColumn<short>(
                name: "escena_actual",
                table: "dialogo_progreso",
                type: "smallint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddColumn<bool>(
                name: "activa",
                table: "asignaciones",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "suscripcion_academia_id",
                table: "asignaciones",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "fecha_completado",
                table: "asignacion_alumnos",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "fecha_inicio",
                table: "asignacion_alumnos",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "descripcion",
                table: "cat_tipo_material",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddColumn<string>(
                name: "clave",
                table: "cat_tipo_material",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "codigo",
                table: "cie_subindicadores",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddColumn<string>(
                name: "descripcion",
                table: "cie_subindicadores",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<short>(
                name: "orden",
                table: "cie_subindicadores",
                type: "smallint",
                nullable: false,
                defaultValue: (short)0);

            migrationBuilder.AlterColumn<string>(
                name: "codigo",
                table: "cie_indicadores",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddColumn<string>(
                name: "descripcion",
                table: "cie_indicadores",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<short>(
                name: "orden",
                table: "cie_indicadores",
                type: "smallint",
                nullable: false,
                defaultValue: (short)0);

            migrationBuilder.AlterColumn<string>(
                name: "color_hex",
                table: "cie_dimensiones",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddColumn<string>(
                name: "clave",
                table: "cie_dimensiones",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "descripcion",
                table: "cie_dimensiones",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<short>(
                name: "orden",
                table: "cie_dimensiones",
                type: "smallint",
                nullable: false,
                defaultValue: (short)0);

            migrationBuilder.AddPrimaryKey(
                name: "pk_cat_tipo_material",
                table: "cat_tipo_material",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_cie_subindicadores",
                table: "cie_subindicadores",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_cie_indicadores",
                table: "cie_indicadores",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_cie_dimensiones",
                table: "cie_dimensiones",
                column: "id");

            migrationBuilder.CreateTable(
                name: "cat_tea_indicadores",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    dominio = table.Column<string>(type: "text", nullable: false),
                    codigo = table.Column<string>(type: "text", nullable: false),
                    descripcion = table.Column<string>(type: "text", nullable: false),
                    rango_edad_min = table.Column<short>(type: "smallint", nullable: true),
                    rango_edad_max = table.Column<short>(type: "smallint", nullable: true),
                    orden = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_cat_tea_indicadores", x => x.id);
                });

            migrationBuilder.InsertData(
                table: "cat_tea_indicadores",
                columns: new[] { "id", "codigo", "descripcion", "dominio", "orden", "rango_edad_max", "rango_edad_min" },
                values: new object[,]
                {
                    { 1, "TEA_CS_01", "Dificultad para iniciar o mantener conversaciones", "COMUNICACION_SOCIAL", (short)1, (short)144, (short)72 },
                    { 2, "TEA_CS_02", "Respuestas inusuales en interacciones sociales", "COMUNICACION_SOCIAL", (short)2, (short)144, (short)72 },
                    { 3, "TEA_CS_03", "Contacto visual limitado o atípico", "COMUNICACION_SOCIAL", (short)3, (short)144, (short)72 },
                    { 4, "TEA_CS_04", "Dificultad para comprender lenguaje no literal (ironía, chistes)", "COMUNICACION_SOCIAL", (short)4, (short)144, (short)72 },
                    { 5, "TEA_CS_05", "Dificultad para hacer amigos o mantener relaciones", "COMUNICACION_SOCIAL", (short)5, (short)144, (short)72 },
                    { 6, "TEA_CS_06", "Expresión emocional limitada o inadecuada al contexto", "COMUNICACION_SOCIAL", (short)6, (short)144, (short)72 },
                    { 7, "TEA_CS_07", "Dificultad para tomar turnos en la conversación", "COMUNICACION_SOCIAL", (short)7, (short)144, (short)72 },
                    { 8, "TEA_CS_08", "Prosodia inusual (tono monótono, volumen inadecuado)", "COMUNICACION_SOCIAL", (short)8, (short)144, (short)72 },
                    { 9, "TEA_CR_01", "Intereses intensos y restringidos", "CONDUCTA_REPETITIVA", (short)1, (short)144, (short)72 },
                    { 10, "TEA_CR_02", "Inflexibilidad ante cambios de rutina", "CONDUCTA_REPETITIVA", (short)2, (short)144, (short)72 },
                    { 11, "TEA_CR_03", "Movimientos repetitivos o estereotipados", "CONDUCTA_REPETITIVA", (short)3, (short)144, (short)72 },
                    { 12, "TEA_CR_04", "Hiper o hipo reactividad sensorial", "CONDUCTA_REPETITIVA", (short)4, (short)144, (short)72 },
                    { 13, "TEA_CR_05", "Adherencia excesiva a reglas o patrones", "CONDUCTA_REPETITIVA", (short)5, (short)144, (short)72 }
                });

            migrationBuilder.InsertData(
                table: "cat_tipo_material",
                columns: new[] { "id", "clave", "descripcion", "nombre" },
                values: new object[,]
                {
                    { 1, "DIALOGO_ANIMADO", null, "Diálogo animado interactivo" },
                    { 2, "ACTIVIDAD", null, "Actividad didáctica" },
                    { 3, "JUEGO_DIGITAL", null, "Juego digital educativo" },
                    { 4, "IMAGEN", null, "Material visual / imagen" },
                    { 5, "AUDIO", null, "Material de audio" },
                    { 6, "VIDEO", null, "Video educativo" },
                    { 7, "DOCUMENTO", null, "Documento / ficha de trabajo" }
                });

            migrationBuilder.InsertData(
                table: "cie_dimensiones",
                columns: new[] { "id", "clave", "color_hex", "descripcion", "nombre", "orden" },
                values: new object[,]
                {
                    { 1, "FONOLOGIA", "#FF6B6B", null, "Fonología", (short)1 },
                    { 2, "SEMANTICA", "#4ECDC4", null, "Semántica (Contenido)", (short)2 },
                    { 3, "PRAGMATICA", "#45B7D1", null, "Pragmática (Uso)", (short)3 },
                    { 4, "MORFOSINTAXIS", "#96CEB4", null, "Morfosintaxis (Forma)", (short)4 },
                    { 5, "DISCURSO_ORAL", "#FFEAA7", null, "Discursos Orales", (short)5 },
                    { 6, "JUEGO", "#DDA0DD", null, "Juego", (short)6 }
                });

            migrationBuilder.UpdateData(
                table: "ref_niveles_educativos",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "clave", "nombre" },
                values: new object[] { "PREESCOLAR", "Preescolar" });

            migrationBuilder.UpdateData(
                table: "ref_niveles_educativos",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "clave", "nombre" },
                values: new object[] { "PRIMARIA", "Primaria" });

            migrationBuilder.UpdateData(
                table: "ref_niveles_educativos",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "clave", "nombre" },
                values: new object[] { "SECUNDARIA", "Secundaria" });

            migrationBuilder.UpdateData(
                table: "ref_niveles_educativos",
                keyColumn: "id",
                keyValue: 4,
                columns: new[] { "clave", "nombre" },
                values: new object[] { "PREPARATORIA", "Preparatoria" });

            migrationBuilder.InsertData(
                table: "cie_indicadores",
                columns: new[] { "id", "codigo", "descripcion", "dimension_id", "nombre", "orden" },
                values: new object[,]
                {
                    { 1, "FON_VOC", null, 1, "Realiza vocalizaciones", (short)1 },
                    { 2, "FON_PAL", null, 1, "Produce palabras con:", (short)2 },
                    { 3, "FON_PTO", null, 1, "Punto de articulación", (short)3 },
                    { 4, "FON_SIT", null, 1, "Situación fonológica", (short)4 },
                    { 5, "FON_APA", null, 1, "Aparato fonoarticulador", (short)5 }
                });

            migrationBuilder.InsertData(
                table: "cie_subindicadores",
                columns: new[] { "id", "codigo", "descripcion", "indicador_id", "nombre", "orden" },
                values: new object[,]
                {
                    { 1, "FON_VOC_A", null, 1, "Con intención comunicativa", (short)1 },
                    { 2, "FON_PAL_A", null, 2, "Una sílaba", (short)1 },
                    { 3, "FON_PAL_B", null, 2, "Dos sílabas", (short)2 },
                    { 4, "FON_PAL_C", null, 2, "Heterosilábicas", (short)3 },
                    { 5, "FON_PAL_D", null, 2, "Homosilábicas: /r/: tr, br, kr, gr; /l/: bl, pl, kl, fl", (short)4 },
                    { 6, "FON_PAL_E", null, 2, "Combinaciones: /mbr/, /str/", (short)5 },
                    { 7, "FON_PAL_F", null, 2, "Diptongos", (short)6 },
                    { 8, "FON_PTO_A", null, 3, "Vocales (SI al producir 3/5 o más)", (short)1 },
                    { 9, "FON_PTO_B", null, 3, "Velares /k/, /g/, /j/", (short)2 },
                    { 10, "FON_PTO_C", null, 3, "Bilabiales /p/, /b/, /m/", (short)3 },
                    { 11, "FON_PTO_D", null, 3, "Alveolares /s/, /l/, /r/, /n/", (short)4 },
                    { 12, "FON_PTO_E", null, 3, "Palatales /ch/, /ll/, /ñ/", (short)5 },
                    { 13, "FON_PTO_F", null, 3, "Dentales /d/, /t/", (short)6 },
                    { 14, "FON_PTO_G", null, 3, "Labiodentales /f/", (short)7 },
                    { 15, "FON_PTO_H", null, 3, "Laterales /l/", (short)8 },
                    { 16, "FON_PTO_I", null, 3, "Vibrantes /r/, /ṝ/", (short)9 },
                    { 17, "FON_SIT_A", null, 4, "Habla sin omisiones", (short)1 },
                    { 18, "FON_SIT_B", null, 4, "Habla sin adiciones", (short)2 },
                    { 19, "FON_SIT_C", null, 4, "Habla sin sustituciones", (short)3 },
                    { 20, "FON_SIT_D", null, 4, "Habla sin distorsiones", (short)4 },
                    { 21, "FON_SIT_E", null, 4, "Habla sin alteraciones globales", (short)5 },
                    { 22, "FON_SIT_F", null, 4, "Habla sin reducción silábica", (short)6 },
                    { 23, "FON_APA_LENGUA", null, 5, "Lengua", (short)1 },
                    { 24, "FON_APA_FRENILLO", null, 5, "Frenillo lingual", (short)2 },
                    { 25, "FON_APA_LABIOS", null, 5, "Labios", (short)3 },
                    { 26, "FON_APA_MANDIBULA", null, 5, "Mandíbula", (short)4 },
                    { 27, "FON_APA_MEJILLAS", null, 5, "Mejillas", (short)5 },
                    { 28, "FON_APA_DIENTES", null, 5, "Dientes", (short)6 },
                    { 29, "FON_APA_PALADAR", null, 5, "Paladar duro y velo", (short)7 }
                });

            migrationBuilder.CreateIndex(
                name: "ix_ref_niveles_educativos_clave",
                table: "ref_niveles_educativos",
                column: "clave",
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Material_Grado",
                table: "materiales",
                sql: "grado_min BETWEEN 1 AND 6 AND grado_max BETWEEN 1 AND 6");

            migrationBuilder.CreateIndex(
                name: "ix_asignacion_alumnos_asignacion_id_alumno_id",
                table: "asignacion_alumnos",
                columns: new[] { "asignacion_id", "alumno_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_cat_tipo_material_clave",
                table: "cat_tipo_material",
                column: "clave",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_cie_dimensiones_clave",
                table: "cie_dimensiones",
                column: "clave",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_cat_tea_indicadores_codigo",
                table: "cat_tea_indicadores",
                column: "codigo",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "fk_cie_indicadores_cie_dimensiones_dimension_id",
                table: "cie_indicadores",
                column: "dimension_id",
                principalTable: "cie_dimensiones",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_cie_subindicadores_cie_indicadores_indicador_id",
                table: "cie_subindicadores",
                column: "indicador_id",
                principalTable: "cie_indicadores",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_materiales_ref_niveles_educativos_nivel_id",
                table: "materiales",
                column: "nivel_id",
                principalTable: "ref_niveles_educativos",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_materiales_cat_tipo_material_tipo_id",
                table: "materiales",
                column: "tipo_id",
                principalTable: "cat_tipo_material",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_materiales_cie_dimensiones_dimension_id",
                table: "materiales",
                column: "dimension_id",
                principalTable: "cie_dimensiones",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_cie_indicadores_cie_dimensiones_dimension_id",
                table: "cie_indicadores");

            migrationBuilder.DropForeignKey(
                name: "fk_cie_subindicadores_cie_indicadores_indicador_id",
                table: "cie_subindicadores");

            migrationBuilder.DropForeignKey(
                name: "fk_materiales_ref_niveles_educativos_nivel_id",
                table: "materiales");

            migrationBuilder.DropForeignKey(
                name: "fk_materiales_cat_tipo_material_tipo_id",
                table: "materiales");

            migrationBuilder.DropForeignKey(
                name: "fk_materiales_cie_dimensiones_dimension_id",
                table: "materiales");

            migrationBuilder.DropTable(
                name: "cat_tea_indicadores");

            migrationBuilder.DropIndex(
                name: "ix_ref_niveles_educativos_clave",
                table: "ref_niveles_educativos");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Material_Grado",
                table: "materiales");

            migrationBuilder.DropIndex(
                name: "ix_asignacion_alumnos_asignacion_id_alumno_id",
                table: "asignacion_alumnos");

            migrationBuilder.DropPrimaryKey(
                name: "pk_cie_subindicadores",
                table: "cie_subindicadores");

            migrationBuilder.DropPrimaryKey(
                name: "pk_cie_indicadores",
                table: "cie_indicadores");

            migrationBuilder.DropPrimaryKey(
                name: "pk_cie_dimensiones",
                table: "cie_dimensiones");

            migrationBuilder.DropIndex(
                name: "ix_cie_dimensiones_clave",
                table: "cie_dimensiones");

            migrationBuilder.DropPrimaryKey(
                name: "pk_cat_tipo_material",
                table: "cat_tipo_material");

            migrationBuilder.DropIndex(
                name: "ix_cat_tipo_material_clave",
                table: "cat_tipo_material");

            migrationBuilder.DeleteData(
                table: "cat_tipo_material",
                keyColumn: "id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "cat_tipo_material",
                keyColumn: "id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "cat_tipo_material",
                keyColumn: "id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "cat_tipo_material",
                keyColumn: "id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "cat_tipo_material",
                keyColumn: "id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "cat_tipo_material",
                keyColumn: "id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "cat_tipo_material",
                keyColumn: "id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "cie_dimensiones",
                keyColumn: "id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "cie_dimensiones",
                keyColumn: "id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "cie_dimensiones",
                keyColumn: "id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "cie_dimensiones",
                keyColumn: "id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "cie_dimensiones",
                keyColumn: "id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "cie_subindicadores",
                keyColumn: "id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "cie_subindicadores",
                keyColumn: "id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "cie_subindicadores",
                keyColumn: "id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "cie_subindicadores",
                keyColumn: "id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "cie_subindicadores",
                keyColumn: "id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "cie_subindicadores",
                keyColumn: "id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "cie_subindicadores",
                keyColumn: "id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "cie_subindicadores",
                keyColumn: "id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "cie_subindicadores",
                keyColumn: "id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "cie_subindicadores",
                keyColumn: "id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "cie_subindicadores",
                keyColumn: "id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "cie_subindicadores",
                keyColumn: "id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "cie_subindicadores",
                keyColumn: "id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "cie_subindicadores",
                keyColumn: "id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "cie_subindicadores",
                keyColumn: "id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "cie_subindicadores",
                keyColumn: "id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "cie_subindicadores",
                keyColumn: "id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "cie_subindicadores",
                keyColumn: "id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "cie_subindicadores",
                keyColumn: "id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "cie_subindicadores",
                keyColumn: "id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "cie_subindicadores",
                keyColumn: "id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "cie_subindicadores",
                keyColumn: "id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "cie_subindicadores",
                keyColumn: "id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "cie_subindicadores",
                keyColumn: "id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "cie_subindicadores",
                keyColumn: "id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "cie_subindicadores",
                keyColumn: "id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "cie_subindicadores",
                keyColumn: "id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "cie_subindicadores",
                keyColumn: "id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "cie_subindicadores",
                keyColumn: "id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "cie_indicadores",
                keyColumn: "id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "cie_indicadores",
                keyColumn: "id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "cie_indicadores",
                keyColumn: "id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "cie_indicadores",
                keyColumn: "id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "cie_indicadores",
                keyColumn: "id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "cie_dimensiones",
                keyColumn: "id",
                keyValue: 1);

            migrationBuilder.DropColumn(
                name: "clave",
                table: "ref_niveles_educativos");

            migrationBuilder.DropColumn(
                name: "archivo_mime",
                table: "materiales");

            migrationBuilder.DropColumn(
                name: "archivo_size",
                table: "materiales");

            migrationBuilder.DropColumn(
                name: "grado_max",
                table: "materiales");

            migrationBuilder.DropColumn(
                name: "grado_min",
                table: "materiales");

            migrationBuilder.DropColumn(
                name: "thumbnail_r2key",
                table: "materiales");

            migrationBuilder.DropColumn(
                name: "thumbnail_url",
                table: "materiales");

            migrationBuilder.DropColumn(
                name: "descripcion",
                table: "dialogos");

            migrationBuilder.DropColumn(
                name: "duracion_estimada_min",
                table: "dialogos");

            migrationBuilder.DropColumn(
                name: "titulo",
                table: "dialogos");

            migrationBuilder.DropColumn(
                name: "activa",
                table: "asignaciones");

            migrationBuilder.DropColumn(
                name: "suscripcion_academia_id",
                table: "asignaciones");

            migrationBuilder.DropColumn(
                name: "fecha_completado",
                table: "asignacion_alumnos");

            migrationBuilder.DropColumn(
                name: "fecha_inicio",
                table: "asignacion_alumnos");

            migrationBuilder.DropColumn(
                name: "descripcion",
                table: "cie_subindicadores");

            migrationBuilder.DropColumn(
                name: "orden",
                table: "cie_subindicadores");

            migrationBuilder.DropColumn(
                name: "descripcion",
                table: "cie_indicadores");

            migrationBuilder.DropColumn(
                name: "orden",
                table: "cie_indicadores");

            migrationBuilder.DropColumn(
                name: "clave",
                table: "cie_dimensiones");

            migrationBuilder.DropColumn(
                name: "descripcion",
                table: "cie_dimensiones");

            migrationBuilder.DropColumn(
                name: "orden",
                table: "cie_dimensiones");

            migrationBuilder.DropColumn(
                name: "clave",
                table: "cat_tipo_material");

            migrationBuilder.RenameTable(
                name: "cie_subindicadores",
                newName: "subindicadores_cie");

            migrationBuilder.RenameTable(
                name: "cie_indicadores",
                newName: "indicadores_cie");

            migrationBuilder.RenameTable(
                name: "cie_dimensiones",
                newName: "dimensiones_cie");

            migrationBuilder.RenameTable(
                name: "cat_tipo_material",
                newName: "tipos_material");

            migrationBuilder.RenameColumn(
                name: "titulo",
                table: "materiales",
                newName: "nombre");

            migrationBuilder.RenameColumn(
                name: "fecha_inicio",
                table: "dialogo_progreso",
                newName: "updated_at");

            migrationBuilder.RenameColumn(
                name: "fecha_asignacion",
                table: "asignaciones",
                newName: "created_at");

            migrationBuilder.RenameIndex(
                name: "ix_cie_subindicadores_indicador_id",
                table: "subindicadores_cie",
                newName: "ix_subindicadores_cie_indicador_id");

            migrationBuilder.RenameIndex(
                name: "ix_cie_indicadores_dimension_id",
                table: "indicadores_cie",
                newName: "ix_indicadores_cie_dimension_id");

            migrationBuilder.AlterDatabase()
                .OldAnnotation("Npgsql:PostgresExtension:uuid-ossp", ",,");

            migrationBuilder.AlterColumn<int>(
                name: "nivel_id",
                table: "materiales",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "descripcion",
                table: "materiales",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "grado_maximo",
                table: "materiales",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "grado_minimo",
                table: "materiales",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "personaje_json",
                table: "dialogos",
                type: "jsonb",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "jsonb",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "escenas_json",
                table: "dialogos",
                type: "jsonb",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "jsonb",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "respuestas_json",
                table: "dialogo_progreso",
                type: "jsonb",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "jsonb",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "escena_actual",
                table: "dialogo_progreso",
                type: "integer",
                nullable: false,
                oldClrType: typeof(short),
                oldType: "smallint");

            migrationBuilder.AddColumn<DateTime>(
                name: "created_at",
                table: "dialogo_progreso",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "created_at",
                table: "asignacion_alumnos",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "updated_at",
                table: "asignacion_alumnos",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AlterColumn<string>(
                name: "codigo",
                table: "subindicadores_cie",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "codigo",
                table: "indicadores_cie",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "color_hex",
                table: "dimensiones_cie",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "descripcion",
                table: "tipos_material",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "pk_subindicadores_cie",
                table: "subindicadores_cie",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_indicadores_cie",
                table: "indicadores_cie",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_dimensiones_cie",
                table: "dimensiones_cie",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_tipos_material",
                table: "tipos_material",
                column: "id");

            migrationBuilder.UpdateData(
                table: "ref_niveles_educativos",
                keyColumn: "id",
                keyValue: 1,
                column: "nombre",
                value: "PREESCOLAR");

            migrationBuilder.UpdateData(
                table: "ref_niveles_educativos",
                keyColumn: "id",
                keyValue: 2,
                column: "nombre",
                value: "PRIMARIA");

            migrationBuilder.UpdateData(
                table: "ref_niveles_educativos",
                keyColumn: "id",
                keyValue: 3,
                column: "nombre",
                value: "SECUNDARIA");

            migrationBuilder.UpdateData(
                table: "ref_niveles_educativos",
                keyColumn: "id",
                keyValue: 4,
                column: "nombre",
                value: "CAM");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Material_Grado",
                table: "materiales",
                sql: "grado_minimo >= 1 AND grado_maximo <= 6");

            migrationBuilder.CreateIndex(
                name: "ix_asignacion_alumnos_asignacion_id",
                table: "asignacion_alumnos",
                column: "asignacion_id");

            migrationBuilder.AddForeignKey(
                name: "fk_indicadores_cie_dimensiones_cie_dimension_id",
                table: "indicadores_cie",
                column: "dimension_id",
                principalTable: "dimensiones_cie",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_materiales_ref_niveles_educativos_nivel_id",
                table: "materiales",
                column: "nivel_id",
                principalTable: "ref_niveles_educativos",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_materiales_tipos_material_tipo_id",
                table: "materiales",
                column: "tipo_id",
                principalTable: "tipos_material",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_materiales_dimensiones_cie_dimension_id",
                table: "materiales",
                column: "dimension_id",
                principalTable: "dimensiones_cie",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_subindicadores_cie_indicadores_cie_indicador_id",
                table: "subindicadores_cie",
                column: "indicador_id",
                principalTable: "indicadores_cie",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
