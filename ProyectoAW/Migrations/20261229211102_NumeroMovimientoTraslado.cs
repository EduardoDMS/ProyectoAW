using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProyectoAW.Migrations
{
    /// <inheritdoc />
    public partial class NumeroMovimientoTraslado : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_PreparacionesTrasladoUbicacion",
                table: "PreparacionesTrasladoUbicacion");

            migrationBuilder.DropIndex(
                name: "IX_PreparacionesTrasladoUbicacion_IdMovimientoStock",
                table: "PreparacionesTrasladoUbicacion");

            migrationBuilder.DropCheckConstraint(
                name: "CK_PreparacionTraslado_Cantidad",
                table: "PreparacionesTrasladoUbicacion");

            migrationBuilder.DropIndex(
                name: "IX_MovimientoStock_IdSolicitudTraslado",
                table: "MovimientoStock");

            migrationBuilder.DropCheckConstraint(
                name: "CK_MovimientoStock_Clase",
                table: "MovimientoStock");

            // Conservar los vínculos antiguos antes de retirar los identificadores GUID.
            migrationBuilder.Sql("""
                IF EXISTS (
                    SELECT 1 FROM PreparacionesTrasladoUbicacion p
                    JOIN MovimientoStock m ON m.IdSolicitudTraslado = p.IdSolicitud
                    WHERE p.IdMovimientoStock IS NOT NULL AND p.IdMovimientoStock <> m.IdMovimientoStock
                )
                    THROW 51000, 'Hay vínculos de traslado inconsistentes. Revise los datos antes de migrar.', 1;

                IF EXISTS (
                    SELECT 1 FROM PreparacionesTrasladoUbicacion p
                    JOIN MovimientoStock m ON m.IdMovimientoStock = p.IdMovimientoStock
                    WHERE m.ClaseMovimiento <> 1 OR m.IdSolicitudTraslado <> p.IdSolicitud
                )
                    THROW 51000, 'Una preparación está vinculada a otro movimiento. Revise los datos antes de migrar.', 1;

                UPDATE p SET IdMovimientoStock = m.IdMovimientoStock
                FROM PreparacionesTrasladoUbicacion p
                JOIN MovimientoStock m ON m.IdSolicitudTraslado = p.IdSolicitud
                WHERE p.IdMovimientoStock IS NULL AND m.ClaseMovimiento = 1;

                INSERT INTO PreparacionesTrasladoUbicacion
                    (IdSolicitud, IdUsuarioOperador, IdAlmacen, IdProducto, IdUbicacionOrigen,
                     IdUbicacionDestino, Cantidad, IdMovimientoStock, FechaRegistro)
                SELECT m.IdSolicitudTraslado, m.IdUsuarioOperador, m.IdAlmacen, m.IdProducto,
                       m.IdUbicacionOrigen, m.IdUbicacionDestino, m.Cantidad, m.IdMovimientoStock, m.FchMovimiento
                FROM MovimientoStock m
                WHERE m.ClaseMovimiento = 1 AND NOT EXISTS (
                    SELECT 1 FROM PreparacionesTrasladoUbicacion p WHERE p.IdMovimientoStock = m.IdMovimientoStock
                ) AND NOT EXISTS (
                    SELECT 1 FROM PreparacionesTrasladoUbicacion p WHERE p.IdSolicitud = m.IdSolicitudTraslado
                );
                """);

            migrationBuilder.DropColumn(
                name: "IdSolicitud",
                table: "PreparacionesTrasladoUbicacion");

            migrationBuilder.DropColumn(
                name: "IdSolicitudTraslado",
                table: "MovimientoStock");

            migrationBuilder.AlterColumn<int>(
                name: "IdUbicacionOrigen",
                table: "PreparacionesTrasladoUbicacion",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "IdProducto",
                table: "PreparacionesTrasladoUbicacion",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "IdAlmacen",
                table: "PreparacionesTrasladoUbicacion",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "Cantidad",
                table: "PreparacionesTrasladoUbicacion",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "IdPreparacionTraslado",
                table: "PreparacionesTrasladoUbicacion",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<int>(
                name: "Estado",
                table: "PreparacionesTrasladoUbicacion",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<string>(
                name: "NumeroMovimiento",
                table: "PreparacionesTrasladoUbicacion",
                type: "nvarchar(24)",
                maxLength: 24,
                nullable: false,
                computedColumnSql: "('MOV-'+CASE WHEN [IdPreparacionTraslado] < 100000 THEN RIGHT('00000'+CONVERT(varchar(20),[IdPreparacionTraslado]),5) ELSE CONVERT(varchar(20),[IdPreparacionTraslado]) END)",
                stored: true);

            migrationBuilder.Sql("""
                EXEC(N'UPDATE PreparacionesTrasladoUbicacion SET Estado = 2 WHERE IdMovimientoStock IS NOT NULL');
                """);

            migrationBuilder.AddPrimaryKey(
                name: "PK_PreparacionesTrasladoUbicacion",
                table: "PreparacionesTrasladoUbicacion",
                column: "IdPreparacionTraslado");

            migrationBuilder.CreateIndex(
                name: "IX_PreparacionesTrasladoUbicacion_IdMovimientoStock",
                table: "PreparacionesTrasladoUbicacion",
                column: "IdMovimientoStock",
                unique: true,
                filter: "[IdMovimientoStock] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PreparacionesTrasladoUbicacion_NumeroMovimiento",
                table: "PreparacionesTrasladoUbicacion",
                column: "NumeroMovimiento",
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_PreparacionTraslado_Cantidad",
                table: "PreparacionesTrasladoUbicacion",
                sql: "[Cantidad] IS NULL OR [Cantidad] > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_PreparacionTraslado_Estado",
                table: "PreparacionesTrasladoUbicacion",
                sql: "[Estado] IN (1, 2, 3) AND\n(([Estado] = 2 AND [IdMovimientoStock] IS NOT NULL) OR\n ([Estado] <> 2 AND [IdMovimientoStock] IS NULL))");

            migrationBuilder.AddCheckConstraint(
                name: "CK_MovimientoStock_Clase",
                table: "MovimientoStock",
                sql: "([ClaseMovimiento] = 0 AND [IdGuia] IS NOT NULL AND [IdTipoOperacion] IS NOT NULL)\r\nOR ([ClaseMovimiento] = 1 AND [IdGuia] IS NULL AND [IdTipoOperacion] IS NULL\r\nAND [Cantidad] > 0\r\nAND [IdUbicacionOrigen] IS NOT NULL AND [IdUbicacionDestino] IS NOT NULL\r\nAND [IdUbicacionOrigen] <> [IdUbicacionDestino])");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF EXISTS (SELECT 1 FROM PreparacionesTrasladoUbicacion)
                    OR EXISTS (SELECT 1 FROM MovimientoStock WHERE ClaseMovimiento = 1)
                    THROW 51000, 'No se puede revertir sin perder el seguimiento de traslados existentes.', 1;
                """);
            migrationBuilder.DropPrimaryKey(
                name: "PK_PreparacionesTrasladoUbicacion",
                table: "PreparacionesTrasladoUbicacion");

            migrationBuilder.DropIndex(
                name: "IX_PreparacionesTrasladoUbicacion_IdMovimientoStock",
                table: "PreparacionesTrasladoUbicacion");

            migrationBuilder.DropIndex(
                name: "IX_PreparacionesTrasladoUbicacion_NumeroMovimiento",
                table: "PreparacionesTrasladoUbicacion");

            migrationBuilder.DropCheckConstraint(
                name: "CK_PreparacionTraslado_Cantidad",
                table: "PreparacionesTrasladoUbicacion");

            migrationBuilder.DropCheckConstraint(
                name: "CK_PreparacionTraslado_Estado",
                table: "PreparacionesTrasladoUbicacion");

            migrationBuilder.DropCheckConstraint(
                name: "CK_MovimientoStock_Clase",
                table: "MovimientoStock");

            migrationBuilder.DropColumn(
                name: "NumeroMovimiento",
                table: "PreparacionesTrasladoUbicacion");

            migrationBuilder.DropColumn(
                name: "IdPreparacionTraslado",
                table: "PreparacionesTrasladoUbicacion");

            migrationBuilder.DropColumn(
                name: "Estado",
                table: "PreparacionesTrasladoUbicacion");

            migrationBuilder.AlterColumn<int>(
                name: "IdUbicacionOrigen",
                table: "PreparacionesTrasladoUbicacion",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "IdProducto",
                table: "PreparacionesTrasladoUbicacion",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "IdAlmacen",
                table: "PreparacionesTrasladoUbicacion",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Cantidad",
                table: "PreparacionesTrasladoUbicacion",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "IdSolicitud",
                table: "PreparacionesTrasladoUbicacion",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "IdSolicitudTraslado",
                table: "MovimientoStock",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_PreparacionesTrasladoUbicacion",
                table: "PreparacionesTrasladoUbicacion",
                column: "IdSolicitud");

            migrationBuilder.CreateIndex(
                name: "IX_PreparacionesTrasladoUbicacion_IdMovimientoStock",
                table: "PreparacionesTrasladoUbicacion",
                column: "IdMovimientoStock");

            migrationBuilder.AddCheckConstraint(
                name: "CK_PreparacionTraslado_Cantidad",
                table: "PreparacionesTrasladoUbicacion",
                sql: "Cantidad > 0");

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
    }
}
