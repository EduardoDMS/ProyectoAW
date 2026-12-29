using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProyectoAW.Migrations
{
    /// <inheritdoc />
    public partial class TrasladoEntreUbicaciones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MovimientoStock_IdGuia_IdProducto",
                table: "MovimientoStock");

            migrationBuilder.AlterColumn<int>(
                name: "IdTipoOperacion",
                table: "MovimientoStock",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "IdGuia",
                table: "MovimientoStock",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "ClaseMovimiento",
                table: "MovimientoStock",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "IdSolicitudTraslado",
                table: "MovimientoStock",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MovimientoStock_IdGuia_IdProducto",
                table: "MovimientoStock",
                columns: new[] { "IdGuia", "IdProducto" },
                unique: true,
                filter: "[IdGuia] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_MovimientoStock_IdSolicitudTraslado",
                table: "MovimientoStock",
                column: "IdSolicitudTraslado",
                unique: true,
                filter: "[IdSolicitudTraslado] IS NOT NULL");

            migrationBuilder.AddCheckConstraint(
                name: "CK_MovimientoStock_Clase",
                table: "MovimientoStock",
                sql: "([ClaseMovimiento] = 0 AND [IdGuia] IS NOT NULL AND [IdTipoOperacion] IS NOT NULL AND [IdSolicitudTraslado] IS NULL)\r\nOR ([ClaseMovimiento] = 1 AND [IdGuia] IS NULL AND [IdTipoOperacion] IS NULL\r\nAND [IdSolicitudTraslado] IS NOT NULL AND [Cantidad] > 0\r\nAND [IdUbicacionOrigen] IS NOT NULL AND [IdUbicacionDestino] IS NOT NULL\r\nAND [IdUbicacionOrigen] <> [IdUbicacionDestino])");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF EXISTS (SELECT 1 FROM MovimientoStock WHERE ClaseMovimiento = 1)
                    THROW 51000, 'No se puede revertir la migración mientras existan traslados entre ubicaciones.', 1;
                """);

            migrationBuilder.DropIndex(
                name: "IX_MovimientoStock_IdGuia_IdProducto",
                table: "MovimientoStock");

            migrationBuilder.DropIndex(
                name: "IX_MovimientoStock_IdSolicitudTraslado",
                table: "MovimientoStock");

            migrationBuilder.DropCheckConstraint(
                name: "CK_MovimientoStock_Clase",
                table: "MovimientoStock");

            migrationBuilder.DropColumn(
                name: "ClaseMovimiento",
                table: "MovimientoStock");

            migrationBuilder.DropColumn(
                name: "IdSolicitudTraslado",
                table: "MovimientoStock");

            migrationBuilder.AlterColumn<int>(
                name: "IdTipoOperacion",
                table: "MovimientoStock",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "IdGuia",
                table: "MovimientoStock",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MovimientoStock_IdGuia_IdProducto",
                table: "MovimientoStock",
                columns: new[] { "IdGuia", "IdProducto" },
                unique: true);
        }
    }
}
