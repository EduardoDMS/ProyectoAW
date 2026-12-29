using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProyectoAW.Migrations
{
    /// <inheritdoc />
    public partial class PreparacionTrasladoUbicacion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PreparacionesTrasladoUbicacion",
                columns: table => new
                {
                    IdSolicitud = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdUsuarioOperador = table.Column<int>(type: "int", nullable: false),
                    IdAlmacen = table.Column<int>(type: "int", nullable: false),
                    IdProducto = table.Column<int>(type: "int", nullable: false),
                    IdUbicacionOrigen = table.Column<int>(type: "int", nullable: false),
                    IdUbicacionDestino = table.Column<int>(type: "int", nullable: true),
                    Cantidad = table.Column<int>(type: "int", nullable: false),
                    IdMovimientoStock = table.Column<int>(type: "int", nullable: true),
                    FechaRegistro = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PreparacionesTrasladoUbicacion", x => x.IdSolicitud);
                    table.CheckConstraint("CK_PreparacionTraslado_Cantidad", "Cantidad > 0");
                    table.ForeignKey(
                        name: "FK_PreparacionesTrasladoUbicacion_Almacenes_IdAlmacen",
                        column: x => x.IdAlmacen,
                        principalTable: "Almacenes",
                        principalColumn: "IdAlmacen",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PreparacionesTrasladoUbicacion_MovimientoStock_IdMovimientoStock",
                        column: x => x.IdMovimientoStock,
                        principalTable: "MovimientoStock",
                        principalColumn: "IdMovimientoStock",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PreparacionesTrasladoUbicacion_Productos_IdProducto",
                        column: x => x.IdProducto,
                        principalTable: "Productos",
                        principalColumn: "IdProducto",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PreparacionesTrasladoUbicacion_Ubicaciones_IdUbicacionDestino",
                        column: x => x.IdUbicacionDestino,
                        principalTable: "Ubicaciones",
                        principalColumn: "IdUbicacion",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PreparacionesTrasladoUbicacion_Ubicaciones_IdUbicacionOrigen",
                        column: x => x.IdUbicacionOrigen,
                        principalTable: "Ubicaciones",
                        principalColumn: "IdUbicacion",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PreparacionesTrasladoUbicacion_IdAlmacen",
                table: "PreparacionesTrasladoUbicacion",
                column: "IdAlmacen");

            migrationBuilder.CreateIndex(
                name: "IX_PreparacionesTrasladoUbicacion_IdMovimientoStock",
                table: "PreparacionesTrasladoUbicacion",
                column: "IdMovimientoStock");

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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PreparacionesTrasladoUbicacion");
        }
    }
}
