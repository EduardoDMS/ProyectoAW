using Microsoft.EntityFrameworkCore;
using ProyectoAW.Infrastructure.Data;
using ProyectoAW.Modules.Maestros.Estados.Entities;
using ProyectoAW.Modules.Maestros.Ubicaciones.Entities;

namespace ProyectoAW.Modules.Maestros.Ubicaciones.Repositories
{
    public class UbicacionRepository : IUbicacionRepository
    {
        private readonly AppDbContext _context;

        public UbicacionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task ActualizarUbicacionAsync(Ubicacion ubicacion)
        {
            _context.Ubicaciones.Update(ubicacion);
            await _context.SaveChangesAsync();
        }

        public async Task<Ubicacion?> ComprobarUbicacionPerteneceAlmacenAsync(string codUbicacion, int idAlmacen)
        {
            return await _context.Ubicaciones.AsNoTracking()
                .FirstOrDefaultAsync(u => u.Codigo == codUbicacion && u.IdAlmacen == idAlmacen);
        }

        public async Task CrearUbicacionAsync(Ubicacion ubicacion)
        {
            await _context.Ubicaciones.AddAsync(ubicacion);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Ubicacion>> ListarUbicacionesAsync()
        {
            return await _context.Ubicaciones
                .AsNoTracking()
                .Include(u => u.Almacen) // ahora trae toda la propiedad de almacen ya en el service solitas oslolo que necestas pasar al json 
                .ToListAsync();
        }

        //public Task<List<Ubicacion>> ListarUbicacionesAsync(int? idAlmacen, bool soloActivas)
        //{
        //    var query = _context.Ubicaciones.AsNoTracking().AsQueryable();
        //    if (idAlmacen.HasValue) query = query.Where(u => u.IdAlmacen == idAlmacen.Value);
        //    if (soloActivas) query = query.Where(u => u.Activo);
        //    return query.OrderBy(u => u.Codigo).ToListAsync();
        //}

        public async Task<Ubicacion?> ObtenerUbicacionPorCodigoAsync(string codigo)
        {
            return await _context.Ubicaciones.AsNoTracking().Include(u => u.Almacen).FirstOrDefaultAsync(u => u.Codigo == codigo);
        }

        public async Task<Ubicacion?> ObtenerUbicacionPorIdAsync(int id)
        {
            return await _context.Ubicaciones.AsNoTracking().FirstOrDefaultAsync(u => u.IdUbicacion == id);
        }

        public Task<bool> TieneDespachosEnCursoAsync(int idUbicacion)
        {
            return _context.AsignacionesDespachoSalidaGuia.AsNoTracking()
                .AnyAsync(asignacion => asignacion.IdUbicacionDespacho == idUbicacion &&
                    asignacion.Lectura != null && asignacion.Lectura.Guia != null &&
                    (asignacion.Lectura.Guia.IdEstadoGuia == EstadoGuiasIds.Pendiente ||
                     asignacion.Lectura.Guia.IdEstadoGuia == EstadoGuiasIds.EnProceso));
        }

        public Task<bool> TieneGuiaAsignadaAsync(int idUbicacion)
        {
            return _context.LecturasGuia
                .AsNoTracking()
                .AnyAsync(lectura =>
                    (lectura.IdUbicacionOrigen == idUbicacion || lectura.IdUbicacionDestino == idUbicacion) &&
                    lectura.Guia != null &&
                    (lectura.Guia.IdEstadoGuia == EstadoGuiasIds.Pendiente || lectura.Guia.IdEstadoGuia == EstadoGuiasIds.EnProceso));
        }

        public Task<List<ProyectoAW.Modules.Stocks.Entities.StockUbicacion>> ListarStockPorUbicacionAsync(int idUbicacion)
        {
            return _context.StockUbicacion
                .AsNoTracking()
                .Include(stock => stock.Producto)
                .Where(stock => stock.IdUbicacion == idUbicacion
                    && stock.CantidadActual > 0
                    && stock.Producto!.Activo)
                .OrderBy(stock => stock.Producto!.Nombre)
                .ToListAsync();
        }
        public async Task UbicacionEliminarAsync(Ubicacion ubicacion)
        {
            _context.Ubicaciones.Remove(ubicacion);
            await _context.SaveChangesAsync();
        }
    }
}

