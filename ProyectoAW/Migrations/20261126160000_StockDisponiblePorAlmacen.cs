using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using ProyectoAW.Infrastructure.Data;

#nullable disable

namespace ProyectoAW.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261126160000_StockDisponiblePorAlmacen")]
public partial class StockDisponiblePorAlmacen : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropCheckConstraint(
            name: "CK_StockAlmacen_CantidadActual",
            table: "StockAlmacen");

        migrationBuilder.RenameColumn(
            name: "CantidadActual",
            table: "StockAlmacen",
            newName: "StockActual");

        migrationBuilder.AddColumn<int>(
            name: "StockComprometido",
            table: "StockAlmacen",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<int>(
            name: "StockDisponible",
            table: "StockAlmacen",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.Sql(@"
IF EXISTS (
    SELECT 1
    FROM [Guias] AS g
    INNER JOIN [DetalleGuia] AS d ON d.[IdGuia] = g.[IdGuia]
    LEFT JOIN [StockAlmacen] AS s
        ON s.[IdAlmacen] = g.[IdAlmacenOrigen]
       AND s.[IdProducto] = d.[IdProducto]
    WHERE g.[IdTipoOperacionGuia] = 2
      AND g.[IdEstadoGuia] IN (1, 2)
      AND g.[IdAlmacenOrigen] IS NOT NULL
    GROUP BY g.[IdAlmacenOrigen], d.[IdProducto], s.[StockActual]
    HAVING s.[StockActual] IS NULL
        OR SUM(d.[Cantidad]) > s.[StockActual]
        OR SUM(d.[Cantidad]) <> FLOOR(SUM(d.[Cantidad]))
)
BEGIN
    ;THROW 51000, 'No se puede inicializar StockComprometido: existen guias de salida activas con stock insuficiente, saldo faltante o cantidades fraccionarias.', 1;
END;

WITH [Compromisos] AS (
    SELECT g.[IdAlmacenOrigen] AS [IdAlmacen],
           d.[IdProducto],
           SUM(CONVERT(int, d.[Cantidad])) AS [Cantidad]
    FROM [Guias] AS g
    INNER JOIN [DetalleGuia] AS d ON d.[IdGuia] = g.[IdGuia]
    WHERE g.[IdTipoOperacionGuia] = 2
      AND g.[IdEstadoGuia] IN (1, 2)
      AND g.[IdAlmacenOrigen] IS NOT NULL
    GROUP BY g.[IdAlmacenOrigen], d.[IdProducto]
)
UPDATE s
SET s.[StockComprometido] = COALESCE(c.[Cantidad], 0),
    s.[StockDisponible] = s.[StockActual] - COALESCE(c.[Cantidad], 0)
FROM [StockAlmacen] AS s
LEFT JOIN [Compromisos] AS c
  ON c.[IdAlmacen] = s.[IdAlmacen]
 AND c.[IdProducto] = s.[IdProducto];");

        migrationBuilder.AddCheckConstraint(
            name: "CK_StockAlmacen_StockActual_NoNegativo",
            table: "StockAlmacen",
            sql: "StockActual >= 0");

        migrationBuilder.AddCheckConstraint(
            name: "CK_StockAlmacen_StockComprometido_NoNegativo",
            table: "StockAlmacen",
            sql: "StockComprometido >= 0");

        migrationBuilder.AddCheckConstraint(
            name: "CK_StockAlmacen_StockDisponible_NoNegativo",
            table: "StockAlmacen",
            sql: "StockDisponible >= 0");

        migrationBuilder.AddCheckConstraint(
            name: "CK_StockAlmacen_StockDisponible_Calculado",
            table: "StockAlmacen",
            sql: "StockDisponible = StockActual - StockComprometido");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropCheckConstraint("CK_StockAlmacen_StockActual_NoNegativo", "StockAlmacen");
        migrationBuilder.DropCheckConstraint("CK_StockAlmacen_StockComprometido_NoNegativo", "StockAlmacen");
        migrationBuilder.DropCheckConstraint("CK_StockAlmacen_StockDisponible_NoNegativo", "StockAlmacen");
        migrationBuilder.DropCheckConstraint("CK_StockAlmacen_StockDisponible_Calculado", "StockAlmacen");

        migrationBuilder.DropColumn(name: "StockComprometido", table: "StockAlmacen");
        migrationBuilder.DropColumn(name: "StockDisponible", table: "StockAlmacen");

        migrationBuilder.RenameColumn(
            name: "StockActual",
            table: "StockAlmacen",
            newName: "CantidadActual");

        migrationBuilder.AddCheckConstraint(
            name: "CK_StockAlmacen_CantidadActual",
            table: "StockAlmacen",
            sql: "CantidadActual >= 0");
    }
}
