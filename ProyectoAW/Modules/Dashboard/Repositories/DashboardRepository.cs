using Microsoft.EntityFrameworkCore;
using ProyectoAW.Infrastructure.Data;
using ProyectoAW.Modules.Guias.Entities;
using ProyectoAW.Modules.Maestros.Almacenes.DTOs.Responses;
using ProyectoAW.Modules.Maestros.Estados.Entities;
using ProyectoAW.Modules.Maestros.Operaciones.Entities;

namespace ProyectoAW.Modules.Dashboard.Repositories
{
    public class DashboardRepository : IDashboardRepository
    {
        private readonly AppDbContext _context;

        public DashboardRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task<List<AlmacenItemDto>> ListarAlmacenesActivosAsync()
        {
            return _context.Almacenes.AsNoTracking()
                                     .Where(a => a.Activo)
                                     .OrderBy(a => a.Nombre)
                                     .Select(a => new AlmacenItemDto
                                     {
                                         IdAlmacen = a.IdAlmacen,
                                         Codigo = a.Codigo,
                                         Nombre = a.Nombre ?? string.Empty
                                     }).ToListAsync();
        }

        public Task<AlmacenItemDto?> ObtenerAlmacenActivoAsync(int idAlmacen)
        {
            return _context.Almacenes.AsNoTracking()
                                     .Where(a => a.IdAlmacen == idAlmacen && a.Activo)
                                     .Select(a => new AlmacenItemDto
                                     {
                                         IdAlmacen = a.IdAlmacen,
                                         Codigo = a.Codigo,
                                         Nombre = a.Nombre ?? string.Empty
                                     }).FirstOrDefaultAsync();
        }

        public Task<List<UbicacionAlmacenDto>> ListarUbicacionesActivasAsync(int idAlmacen)
        {
            return _context.Ubicaciones.AsNoTracking()
                                       .Where(u => u.IdAlmacen == idAlmacen && u.Activo)
                                       .OrderBy(u => u.Codigo)
                                       .Select(u => new UbicacionAlmacenDto
                                       {
                                           IdUbicacion = u.IdUbicacion,
                                           Codigo = u.Codigo,
                                           Nombre = u.Nombre
                                       }).ToListAsync();
        }

        public Task<List<StockProductoAlmacenDto>> ListarStockProductosAsync(int idAlmacen)
        {
            return _context.StockAlmacen.AsNoTracking()
                                        .Where(s => s.IdAlmacen == idAlmacen)
                                        .OrderBy(s => s.Producto!.Nombre)
                                        .Select(s => new StockProductoAlmacenDto
                                        {
                                            IdProducto = s.IdProducto,
                                            CodProducto = s.Producto!.Codigo,
                                            Producto = s.Producto.Nombre,
                                            StockActual = s.StockActual,
                                            StockComprometido = s.StockComprometido,
                                            StockDisponible = s.StockDisponible
                                        }).ToListAsync();

        }

        public Task<Dictionary<int,int>> ContarGuiasAtendidasPorTipoAsync(int idAlmacen)
        {
            return _context.Guias.AsNoTracking()
                                 .Where(g => g.IdEstadoGuia == EstadoGuiasIds.Atendida && ((g.IdTipoOperacionGuia == TipoOperacionGuiaIds.Entrada && g.IdAlmacenDestino == idAlmacen) ||
                                                                                           (g.IdTipoOperacionGuia == TipoOperacionGuiaIds.Salida && g.IdAlmacenOrigen == idAlmacen)))
                                 .GroupBy(g => g.IdTipoOperacionGuia)
                                 .Select(grupo => new
                                 {
                                     Tipo = grupo.Key,
                                     Total = grupo.Count()
                                 })
                                 .ToDictionaryAsync(x => x.Tipo, x => x.Total);
        }

        public async Task<List<Guia>> ListarGuiasEstancadasAsync(string limite)
        {
            return await _context.Guias.AsNoTracking()
                                       .Include(g => g.TipoOperacion)
                                       .Include(g => g.AlmacenOrigen)
                                       .Include(g => g.AlmacenDestino)
                                       .Where(g => g.IdEstadoGuia == EstadoGuiasIds.EnProceso && g.FechaActualizada != null && string.Compare(g.FechaActualizada, limite) < 0)
                                       .OrderBy(g => g.FechaActualizada)
                                       .ToListAsync();
        }

        public async Task<Dictionary<int, string>> ObtenerNombresUsuariosAsync(List<int> ids)
        {
            return await _context.Usuarios.AsNoTracking()
                                          .Where(u => ids.Contains(u.IdUsuario))
                                          .Select(u => new
                                          {
                                              u.IdUsuario,
                                              u.Nombre,
                                              u.Apellido
                                          })
                                          .ToDictionaryAsync(u => u.IdUsuario, u => $"{u.Nombre} {u.Apellido}".Trim());
        }

        public async Task<List<MovimientoDiaDto>> ListarMovimientoPorDiaAsync(string desde, int? idAlmacen)
        {
            var query = _context.MovimientoStock.AsNoTracking()
                .Where(m => string.Compare(m.FchMovimiento, desde) >= 0);

            if (idAlmacen.HasValue)
                query = query.Where(m => m.IdAlmacen == idAlmacen.Value);

            return await query
                .GroupBy(m => m.FchMovimiento.Substring(0, 10))
                .Select(g => new MovimientoDiaDto
                {
                    Fecha = g.Key,
                    Entradas = g.Sum(m => m.IdTipoOperacion == TipoOperacionGuiaIds.Entrada ? m.Cantidad : 0),
                    Salidas = g.Sum(m => m.IdTipoOperacion == TipoOperacionGuiaIds.Salida ? m.Cantidad : 0)
                })
                .ToListAsync();
        }

        public async Task<int> ContarGuiasVencidasAsync(string inicioHoy)
        {
            return await _context.Guias.AsNoTracking()
                .CountAsync(g => g.IdEstadoGuia == EstadoGuiasIds.Pendiente &&
                                 string.Compare(g.FechaProgramada, inicioHoy) < 0);
        }

        public async Task<List<Guia>> ListarUltimasGuiasAlmacenAsync(int idAlmacen, int idEstadoGuia, int top)
        {
            return await GuiasDelAlmacen(idAlmacen, idEstadoGuia)
                .Include(g => g.TipoOperacion)
                .Include(g => g.Motivo)
                .Include(g => g.Estado)
                .Include(g => g.Detalles).ThenInclude(d => d.Producto)
                .OrderByDescending(g => g.IdGuia)
                .Take(top)
                .ToListAsync();
        }

        public async Task<List<Guia>> ListarGuiasVencidasAsync(string inicioHoy, int top)
        {
            return await _context.Guias.AsNoTracking()
                                       .Include(g => g.TipoOperacion)
                                       .Include(g => g.Motivo)
                                       .Include(g => g.AlmacenOrigen)
                                       .Include(g => g.AlmacenDestino)
                                       .Where(g => g.IdEstadoGuia == EstadoGuiasIds.Pendiente &&
                                            string.Compare(g.FechaProgramada, inicioHoy) < 0)
                                       .OrderBy(g => g.FechaProgramada)      // las más atrasadas primero
                                       .Take(top)
                                       .ToListAsync();
        }

        public async Task<List<ProductoPlanificadoDto>> ListarProductosPlanificadosAlmacenAsync(int idAlmacen, int idEstadoGuia)
        {
            return await GuiasDelAlmacen(idAlmacen, idEstadoGuia)
                .SelectMany(g => g.Detalles.Select(d => new
                {
                    g.IdTipoOperacionGuia,
                    d.IdProducto,
                    d.Producto.Codigo,
                    d.Producto.Nombre,
                    d.Cantidad
                }))
                .GroupBy(x => new { x.IdProducto, x.Codigo, x.Nombre })
                .Select(grupo => new ProductoPlanificadoDto
                {
                    IdProducto = grupo.Key.IdProducto,
                    CodProducto = grupo.Key.Codigo,
                    Producto = grupo.Key.Nombre,
                    CantidadEntrada = grupo.Sum(x => x.IdTipoOperacionGuia == TipoOperacionGuiaIds.Entrada ? x.Cantidad : 0),
                    CantidadSalida = grupo.Sum(x => x.IdTipoOperacionGuia == TipoOperacionGuiaIds.Salida ? x.Cantidad : 0)
                })
                .OrderBy(p => p.Producto)
                .ToListAsync();
        }




        private IQueryable<Guia> GuiasDelAlmacen(int idAlmacen, int idEstadoGuia) =>
            _context.Guias.AsNoTracking()
                .Where(g => g.IdEstadoGuia == idEstadoGuia &&
                    ((g.IdTipoOperacionGuia == TipoOperacionGuiaIds.Entrada && g.IdAlmacenDestino == idAlmacen) ||
                     (g.IdTipoOperacionGuia == TipoOperacionGuiaIds.Salida && g.IdAlmacenOrigen == idAlmacen)));

       
    }
}
