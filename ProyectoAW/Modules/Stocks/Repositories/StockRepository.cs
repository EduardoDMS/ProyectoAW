using Microsoft.EntityFrameworkCore;
using ProyectoAW.Infrastructure.Data;
using ProyectoAW.Modules.Stocks.Entities;
using ProyectoAW.Modules.Stocks.Dtos.Response;

namespace ProyectoAW.Modules.Stocks.Repositories
{
    public class StockRepository : IStockRepository
    {
        private readonly AppDbContext _context;

        public StockRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<ExistenciaDto>> ListarAsync(int? idAlmacen = null, int? idProducto = null, string? codigoUbicacion = null)
        {
            if (!idAlmacen.HasValue && !idProducto.HasValue && string.IsNullOrWhiteSpace(codigoUbicacion))
                return Array.Empty<ExistenciaDto>();

            return await ConstruirConsultaExistencias(idAlmacen, idProducto, codigoUbicacion).ToListAsync();
        }

        internal IQueryable<ExistenciaDto> ConstruirConsultaExistencias(
            int? idAlmacen, int? idProducto, string? codigoUbicacion)
        {
            var query = _context.StockUbicacion.AsNoTracking()
                .Where(s => s.Ubicacion != null && s.Ubicacion.Activo &&
                            s.Producto != null && s.Producto.Activo);

            if (idAlmacen.HasValue)
                query = query.Where(s => s.Ubicacion!.IdAlmacen == idAlmacen.Value);

            if (idProducto.HasValue)
                query = query.Where(s => s.IdProducto == idProducto.Value);

            if (!string.IsNullOrWhiteSpace(codigoUbicacion))
            {
                var codigo = codigoUbicacion.Trim();
                query = query.Where(s => s.Ubicacion!.Codigo == codigo);
            }

            var saldosUbicados = _context.StockUbicacion.AsNoTracking();
            if (idAlmacen.HasValue)
                saldosUbicados = saldosUbicados.Where(s => s.Ubicacion!.IdAlmacen == idAlmacen.Value);
            if (idProducto.HasValue)
                saldosUbicados = saldosUbicados.Where(s => s.IdProducto == idProducto.Value);

            // El total del almacén incluye todas sus ubicaciones, aunque el listado filtre por una sola.
            var totales = from s in saldosUbicados
                          group s by new { s.Ubicacion!.IdAlmacen, s.IdProducto } into grupo
                          select new
                          {
                              grupo.Key.IdAlmacen,
                              grupo.Key.IdProducto,
                              Cantidad = grupo.Sum(s => (long)s.CantidadActual)
                          };

            var existencias = from ubicacion in query
                             join total in totales
                                 on new { IdAlmacen = ubicacion.Ubicacion!.IdAlmacen, ubicacion.IdProducto }
                                 equals new { total.IdAlmacen, total.IdProducto }
                             join almacen in _context.StockAlmacen.AsNoTracking()
                                 on new { IdAlmacen = ubicacion.Ubicacion!.IdAlmacen, ubicacion.IdProducto }
                                 equals new { almacen.IdAlmacen, almacen.IdProducto } into saldos
                             from almacen in saldos.DefaultIfEmpty()
                             select new ExistenciaDto
                             {
                                 IdAlmacen = ubicacion.Ubicacion!.IdAlmacen,
                                 IdProducto = ubicacion.IdProducto,
                                 CodigoProducto = ubicacion.Producto!.Codigo,
                                 NombreProducto = ubicacion.Producto.Nombre,
                                 IdUbicacion = ubicacion.IdUbicacion,
                                 CodigoUbicacion = ubicacion.Ubicacion.Codigo,
                                 UnidadMedida = ubicacion.Producto.UnidadMedida != null
                                     ? ubicacion.Producto.UnidadMedida.Nombre : string.Empty,
                                 CantidadUbicacion = ubicacion.CantidadActual,
                                 StockActual = (int)total.Cantidad,
                                 StockComprometido = almacen != null ? almacen.StockComprometido : 0,
                                 StockDisponible = (int)total.Cantidad - (almacen != null ? almacen.StockComprometido : 0),
                                 FechaUltimoRegistro = (ubicacion.FechaUltimoRegistro ?? string.Empty).Trim()
                             };

            return existencias.OrderBy(s => s.CodigoProducto).ThenBy(s => s.CodigoUbicacion);
        }

        public async Task<IReadOnlyList<StockAlmacen>> ListarStockAlmacenAsync(int? idAlmacen = null, int? idProducto = null)
        {
            if (!idAlmacen.HasValue && !idProducto.HasValue)
                return Array.Empty<StockAlmacen>();

            var query = _context.StockAlmacen.AsNoTracking()
                .Include(s => s.Almacen)
                .Include(s => s.Producto)
                    .ThenInclude(p => p!.UnidadMedida)
                .Where(s => s.Producto != null && s.Producto.Activo);

            if (idAlmacen.HasValue)
                query = query.Where(s => s.IdAlmacen == idAlmacen.Value);

            if (idProducto.HasValue)
                query = query.Where(s => s.IdProducto == idProducto.Value);

            return await query.OrderBy(s => s.Producto!.Codigo)
                .ThenBy(s => s.IdAlmacen)
                .ToListAsync();
        }

        public async Task<IReadOnlyDictionary<int, long>> ObtenerDisponibilidadAsync(
            int idAlmacen, IReadOnlyCollection<int> idsProductos)
        {
            if (idsProductos.Count == 0)
                return new Dictionary<int, long>();

            return await _context.StockAlmacen.AsNoTracking()
                .Where(s => s.IdAlmacen == idAlmacen && idsProductos.Contains(s.IdProducto))
                .ToDictionaryAsync(s => s.IdProducto, s => (long)s.StockDisponible);
        }
    }
}
