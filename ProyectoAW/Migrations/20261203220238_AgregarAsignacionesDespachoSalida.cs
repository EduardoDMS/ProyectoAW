using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProyectoAW.Migrations
{
    /// <inheritdoc />
    public partial class AgregarAsignacionesDespachoSalida : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AsignacionDespachoSalidaGuia",
                columns: table => new
                {
                    IdAsignacionDespachoSalidaGuia = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdLecturaGuia = table.Column<long>(type: "bigint", nullable: false),
                    IdUbicacionDespacho = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AsignacionDespachoSalidaGuia", x => x.IdAsignacionDespachoSalidaGuia);
                    table.CheckConstraint("CK_AsignacionDespachoSalidaGuia_Cantidad", "Cantidad > 0");
                    table.ForeignKey(
                        name: "FK_AsignacionDespachoSalidaGuia_LecturaGuia_IdLecturaGuia",
                        column: x => x.IdLecturaGuia,
                        principalTable: "LecturaGuia",
                        principalColumn: "IdLecturaGuia",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AsignacionDespachoSalidaGuia_Ubicaciones_IdUbicacionDespacho",
                        column: x => x.IdUbicacionDespacho,
                        principalTable: "Ubicaciones",
                        principalColumn: "IdUbicacion",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AsignacionDespachoSalidaGuia_IdLecturaGuia_IdUbicacionDespacho",
                table: "AsignacionDespachoSalidaGuia",
                columns: new[] { "IdLecturaGuia", "IdUbicacionDespacho" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AsignacionDespachoSalidaGuia_IdUbicacionDespacho",
                table: "AsignacionDespachoSalidaGuia",
                column: "IdUbicacionDespacho");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AsignacionDespachoSalidaGuia");
        }
    }
}
