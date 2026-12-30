using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProyectoAW.Migrations
{
    /// <inheritdoc />
    public partial class DetallesTrasladoUbicacion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PreparacionesTrasladoUbicacion_MovimientoStock_IdMovimientoStock",
                table: "PreparacionesTrasladoUbicacion");

            migrationBuilder.DropForeignKey(
                name: "FK_PreparacionesTrasladoUbicacion_Productos_IdProducto",
                table: "PreparacionesTrasladoUbicacion");

            migrationBuilder.DropForeignKey(
                name: "FK_PreparacionesTrasladoUbicacion_Ubicaciones_IdUbicacionDestino",
                table: "PreparacionesTrasladoUbicacion");

            migrationBuilder.DropForeignKey(
                name: "FK_PreparacionesTrasladoUbicacion_Ubicaciones_IdUbicacionOrigen",
                table: "PreparacionesTrasladoUbicacion");

            migrationBuilder.DropIndex(
                name: "IX_PreparacionesTrasladoUbicacion_IdMovimientoStock",
                table: "PreparacionesTrasladoUbicacion");

            migrationBuilder.DropIndex(
                name: "IX_PreparacionesTrasladoUbicacion_IdProducto",
                table: "PreparacionesTrasladoUbicacion");

            migrationBuilder.DropIndex(
                name: "IX_PreparacionesTrasladoUbicacion_IdUbicacionDestino",
                table: "PreparacionesTrasladoUbicacion");

            migrationBuilder.DropIndex(
                name: "IX_PreparacionesTrasladoUbicacion_IdUbicacionOrigen",
                table: "PreparacionesTrasladoUbicacion");

            migrationBuilder.DropCheckConstraint(
                name: "CK_PreparacionTraslado_Cantidad",
                table: "PreparacionesTrasladoUbicacion");

            migrationBuilder.DropCheckConstraint(
                name: "CK_PreparacionTraslado_Estado",
                table: "PreparacionesTrasladoUbicacion");

            migrationBuilder.AddColumn<int>(
                name: "IdPreparacionTraslado",
                table: "MovimientoStock",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "DetallesTrasladoUbicacion",
                columns: table => new
                {
                    IdDetalleTraslado = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdPreparacionTraslado = table.Column<int>(type: "int", nullable: false),
                    IdProducto = table.Column<int>(type: "int", nullable: false),
                    IdUbicacionOrigen = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetallesTrasladoUbicacion", x => x.IdDetalleTraslado);
                    table.CheckConstraint("CK_DetalleTraslado_Cantidad", "[Cantidad] > 0");
                    table.ForeignKey(
                        name: "FK_DetallesTrasladoUbicacion_PreparacionesTrasladoUbicacion_IdPreparacionTraslado",
                        column: x => x.IdPreparacionTraslado,
                        principalTable: "PreparacionesTrasladoUbicacion",
                        principalColumn: "IdPreparacionTraslado",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DetallesTrasladoUbicacion_Productos_IdProducto",
                        column: x => x.IdProducto,
                        principalTable: "Productos",
                        principalColumn: "IdProducto",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DetallesTrasladoUbicacion_Ubicaciones_IdUbicacionOrigen",
                        column: x => x.IdUbicacionOrigen,
                        principalTable: "Ubicaciones",
                        principalColumn: "IdUbicacion",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DestinosTrasladoUbicacion",
                columns: table => new
                {
                    IdDestinoTraslado = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdDetalleTraslado = table.Column<int>(type: "int", nullable: false),
                    IdUbicacionDestino = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DestinosTrasladoUbicacion", x => x.IdDestinoTraslado);
                    table.CheckConstraint("CK_DestinoTraslado_Cantidad", "[Cantidad] > 0");
                    table.ForeignKey(
                        name: "FK_DestinosTrasladoUbicacion_DetallesTrasladoUbicacion_IdDetalleTraslado",
                        column: x => x.IdDetalleTraslado,
                        principalTable: "DetallesTrasladoUbicacion",
                        principalColumn: "IdDetalleTraslado",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DestinosTrasladoUbicacion_Ubicaciones_IdUbicacionDestino",
                        column: x => x.IdUbicacionDestino,
                        principalTable: "Ubicaciones",
                        principalColumn: "IdUbicacion",
                        onDelete: ReferentialAction.Restrict);
                });

            // Trasladar los datos del formato anterior antes de retirar sus columnas.
            migrationBuilder.Sql("""
                EXEC(N'
                    IF EXISTS (
                        SELECT 1 FROM PreparacionesTrasladoUbicacion
                        WHERE (IdProducto IS NOT NULL OR IdUbicacionOrigen IS NOT NULL OR Cantidad IS NOT NULL)
                          AND (IdProducto IS NULL OR IdUbicacionOrigen IS NULL OR Cantidad IS NULL OR Cantidad <= 0)
                    )
                        THROW 51000, ''Hay preparaciones incompletas. Revise los datos antes de migrar.'', 1;

                    INSERT INTO DetallesTrasladoUbicacion
                        (IdPreparacionTraslado, IdProducto, IdUbicacionOrigen, Cantidad)
                    SELECT IdPreparacionTraslado, IdProducto, IdUbicacionOrigen, Cantidad
                    FROM PreparacionesTrasladoUbicacion WHERE IdProducto IS NOT NULL;

                    INSERT INTO DestinosTrasladoUbicacion (IdDetalleTraslado, IdUbicacionDestino, Cantidad)
                    SELECT d.IdDetalleTraslado, p.IdUbicacionDestino, p.Cantidad
                    FROM PreparacionesTrasladoUbicacion p
                    JOIN DetallesTrasladoUbicacion d ON d.IdPreparacionTraslado = p.IdPreparacionTraslado
                    WHERE p.IdUbicacionDestino IS NOT NULL;

                    UPDATE m SET IdPreparacionTraslado = p.IdPreparacionTraslado
                    FROM MovimientoStock m
                    JOIN PreparacionesTrasladoUbicacion p ON p.IdMovimientoStock = m.IdMovimientoStock;
                ');
                """);
            migrationBuilder.DropColumn(
                name: "Cantidad",
                table: "PreparacionesTrasladoUbicacion");

            migrationBuilder.DropColumn(
                name: "IdMovimientoStock",
                table: "PreparacionesTrasladoUbicacion");

            migrationBuilder.DropColumn(
                name: "IdProducto",
                table: "PreparacionesTrasladoUbicacion");

            migrationBuilder.DropColumn(
                name: "IdUbicacionDestino",
                table: "PreparacionesTrasladoUbicacion");

            migrationBuilder.DropColumn(
                name: "IdUbicacionOrigen",
                table: "PreparacionesTrasladoUbicacion");

            migrationBuilder.AddCheckConstraint(
                name: "CK_PreparacionTraslado_Estado",
                table: "PreparacionesTrasladoUbicacion",
                sql: "[Estado] IN (1, 2, 3)");

            migrationBuilder.CreateIndex(
                name: "IX_MovimientoStock_IdPreparacionTraslado",
                table: "MovimientoStock",
                column: "IdPreparacionTraslado");

            migrationBuilder.CreateIndex(
                name: "IX_DestinosTrasladoUbicacion_IdDetalleTraslado_IdUbicacionDestino",
                table: "DestinosTrasladoUbicacion",
                columns: new[] { "IdDetalleTraslado", "IdUbicacionDestino" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DestinosTrasladoUbicacion_IdUbicacionDestino",
                table: "DestinosTrasladoUbicacion",
                column: "IdUbicacionDestino");

            migrationBuilder.CreateIndex(
                name: "IX_DetallesTrasladoUbicacion_IdPreparacionTraslado_IdProducto_IdUbicacionOrigen",
                table: "DetallesTrasladoUbicacion",
                columns: new[] { "IdPreparacionTraslado", "IdProducto", "IdUbicacionOrigen" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DetallesTrasladoUbicacion_IdProducto",
                table: "DetallesTrasladoUbicacion",
                column: "IdProducto");

            migrationBuilder.CreateIndex(
                name: "IX_DetallesTrasladoUbicacion_IdUbicacionOrigen",
                table: "DetallesTrasladoUbicacion",
                column: "IdUbicacionOrigen");

            migrationBuilder.AddForeignKey(
                name: "FK_MovimientoStock_PreparacionesTrasladoUbicacion_IdPreparacionTraslado",
                table: "MovimientoStock",
                column: "IdPreparacionTraslado",
                principalTable: "PreparacionesTrasladoUbicacion",
                principalColumn: "IdPreparacionTraslado",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF EXISTS (SELECT 1 FROM DetallesTrasladoUbicacion)
                    OR EXISTS (SELECT 1 FROM MovimientoStock WHERE IdPreparacionTraslado IS NOT NULL)
                    THROW 51000, 'No se puede revertir sin perder detalles de traslado.', 1;
                """);
            migrationBuilder.DropForeignKey(
                name: "FK_MovimientoStock_PreparacionesTrasladoUbicacion_IdPreparacionTraslado",
                table: "MovimientoStock");

            migrationBuilder.DropTable(
                name: "DestinosTrasladoUbicacion");

            migrationBuilder.DropTable(
                name: "DetallesTrasladoUbicacion");

            migrationBuilder.DropCheckConstraint(
                name: "CK_PreparacionTraslado_Estado",
                table: "PreparacionesTrasladoUbicacion");

            migrationBuilder.DropIndex(
                name: "IX_MovimientoStock_IdPreparacionTraslado",
                table: "MovimientoStock");

            migrationBuilder.DropColumn(
                name: "IdPreparacionTraslado",
                table: "MovimientoStock");

            migrationBuilder.AddColumn<int>(
                name: "Cantidad",
                table: "PreparacionesTrasladoUbicacion",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdMovimientoStock",
                table: "PreparacionesTrasladoUbicacion",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdProducto",
                table: "PreparacionesTrasladoUbicacion",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUbicacionDestino",
                table: "PreparacionesTrasladoUbicacion",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUbicacionOrigen",
                table: "PreparacionesTrasladoUbicacion",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PreparacionesTrasladoUbicacion_IdMovimientoStock",
                table: "PreparacionesTrasladoUbicacion",
                column: "IdMovimientoStock",
                unique: true,
                filter: "[IdMovimientoStock] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PreparacionesTrasladoUbicacion_IdProducto",
                table: "PreparacionesTrasladoUbicacion",
                column: "IdProducto");

            migrationBuilder.CreateIndex(
                name: "IX_PreparacionesTrasladoUbicacion_IdUbicacionDestino",
                table: "PreparacionesTrasladoUbicacion",
                column: "IdUbicacionDestino");

            migrationBuilder.CreateIndex(
                name: "IX_PreparacionesTrasladoUbicacion_IdUbicacionOrigen",
                table: "PreparacionesTrasladoUbicacion",
                column: "IdUbicacionOrigen");

            migrationBuilder.AddCheckConstraint(
                name: "CK_PreparacionTraslado_Cantidad",
                table: "PreparacionesTrasladoUbicacion",
                sql: "[Cantidad] IS NULL OR [Cantidad] > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_PreparacionTraslado_Estado",
                table: "PreparacionesTrasladoUbicacion",
                sql: "[Estado] IN (1, 2, 3) AND\n(([Estado] = 2 AND [IdMovimientoStock] IS NOT NULL) OR\n ([Estado] <> 2 AND [IdMovimientoStock] IS NULL))");

            migrationBuilder.AddForeignKey(
                name: "FK_PreparacionesTrasladoUbicacion_MovimientoStock_IdMovimientoStock",
                table: "PreparacionesTrasladoUbicacion",
                column: "IdMovimientoStock",
                principalTable: "MovimientoStock",
                principalColumn: "IdMovimientoStock",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PreparacionesTrasladoUbicacion_Productos_IdProducto",
                table: "PreparacionesTrasladoUbicacion",
                column: "IdProducto",
                principalTable: "Productos",
                principalColumn: "IdProducto",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PreparacionesTrasladoUbicacion_Ubicaciones_IdUbicacionDestino",
                table: "PreparacionesTrasladoUbicacion",
                column: "IdUbicacionDestino",
                principalTable: "Ubicaciones",
                principalColumn: "IdUbicacion",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PreparacionesTrasladoUbicacion_Ubicaciones_IdUbicacionOrigen",
                table: "PreparacionesTrasladoUbicacion",
                column: "IdUbicacionOrigen",
                principalTable: "Ubicaciones",
                principalColumn: "IdUbicacion",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
