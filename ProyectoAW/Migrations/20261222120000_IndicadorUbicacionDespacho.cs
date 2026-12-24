using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProyectoAW.Migrations
{
    public partial class IndicadorUbicacionDespacho : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "EsUbicacionDespacho", table: "Ubicaciones",
                type: "bit", nullable: false, defaultValue: false);

            migrationBuilder.Sql("""
                IF EXISTS (
                    SELECT 1 FROM UbicacionesDespacho d
                    INNER JOIN Ubicaciones u ON u.IdUbicacion = d.IdUbicacion
                    WHERE d.IdAlmacen <> u.IdAlmacen)
                    THROW 51000, 'Existen ubicaciones de despacho asociadas a otro almacen. Corrija las asociaciones antes de migrar.', 1;
                UPDATE u SET EsUbicacionDespacho = 1
                FROM Ubicaciones u
                WHERE EXISTS (SELECT 1 FROM UbicacionesDespacho d
                    WHERE d.IdUbicacion = u.IdUbicacion AND d.IdAlmacen = u.IdAlmacen);
                """);

            migrationBuilder.DropTable(name: "UbicacionesDespacho");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UbicacionesDespacho",
                columns: table => new
                {
                    IdAlmacen = table.Column<int>(type: "int", nullable: false),
                    IdUbicacion = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UbicacionesDespacho", x => new { x.IdAlmacen, x.IdUbicacion });
                    table.ForeignKey("FK_UbicacionesDespacho_Almacenes_IdAlmacen", x => x.IdAlmacen,
                        "Almacenes", "IdAlmacen", onDelete: ReferentialAction.Cascade);
                    table.ForeignKey("FK_UbicacionesDespacho_Ubicaciones_IdUbicacion", x => x.IdUbicacion,
                        "Ubicaciones", "IdUbicacion", onDelete: ReferentialAction.Cascade);
                });
            migrationBuilder.CreateIndex(name: "IX_UbicacionesDespacho_IdUbicacion",
                table: "UbicacionesDespacho", column: "IdUbicacion");
            migrationBuilder.Sql("""
                INSERT INTO UbicacionesDespacho (IdAlmacen, IdUbicacion)
                SELECT IdAlmacen, IdUbicacion FROM Ubicaciones WHERE EsUbicacionDespacho = 1;
                """);
            migrationBuilder.DropColumn(name: "EsUbicacionDespacho", table: "Ubicaciones");
        }
    }
}
