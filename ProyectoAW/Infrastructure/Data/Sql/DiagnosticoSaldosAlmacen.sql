-- Solo lectura. Compara los saldos por almacén con las cantidades por ubicación.
-- Revisar las diferencias antes de corregir datos históricos.
WITH Ubicado AS
(
    SELECT u.IdAlmacen, s.IdProducto,
           SUM(CAST(s.CantidadActual AS bigint)) AS TotalUbicado
    FROM StockUbicacion s
    INNER JOIN Ubicaciones u ON u.IdUbicacion = s.IdUbicacion
    GROUP BY u.IdAlmacen, s.IdProducto
)
SELECT COALESCE(u.IdAlmacen, a.IdAlmacen) AS IdAlmacen,
       COALESCE(u.IdProducto, a.IdProducto) AS IdProducto,
       u.TotalUbicado,
       a.StockActual AS StockAlmacenActual,
       a.StockComprometido,
       a.StockDisponible,
       CASE WHEN a.IdStockAlmacen IS NULL THEN 'Sin saldo de almacén'
            WHEN u.IdProducto IS NULL THEN 'Sin saldo por ubicación'
            WHEN u.TotalUbicado < a.StockComprometido THEN 'Compromiso superior al total ubicado'
            ELSE 'Saldo diferente' END AS Revision
FROM Ubicado u
FULL OUTER JOIN StockAlmacen a
    ON a.IdAlmacen = u.IdAlmacen AND a.IdProducto = u.IdProducto
WHERE (a.IdStockAlmacen IS NULL AND COALESCE(u.TotalUbicado, 0) <> 0)
   OR (u.IdProducto IS NULL AND COALESCE(a.StockActual, 0) <> 0)
   OR (a.IdStockAlmacen IS NOT NULL AND
       (COALESCE(u.TotalUbicado, 0) <> a.StockActual
        OR a.StockDisponible <> a.StockActual - a.StockComprometido
        OR COALESCE(u.TotalUbicado, 0) < a.StockComprometido))
ORDER BY COALESCE(u.IdAlmacen, a.IdAlmacen), COALESCE(u.IdProducto, a.IdProducto);
