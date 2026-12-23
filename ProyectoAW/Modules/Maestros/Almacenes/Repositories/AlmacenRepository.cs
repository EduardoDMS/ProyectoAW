using Microsoft.EntityFrameworkCore;
using ProyectoAW.Infrastructure.Data;
using ProyectoAW.Modules.Maestros.Almacenes.Entities;
//using ProyectoAW.Infrastructure.Errors;
using ProyectoAW.Modules.Maestros.Ubicaciones.Entities;

namespace ProyectoAW.Modules.Maestros.Almacenes.Repositories
{
    public class AlmacenRepository : IAlmacenRepository
    {
        private readonly AppDbContext _context;

        public AlmacenRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task ActualizarAlmacenAsync(Almacen almacen)
        {
            _context.Entry(almacen).State = EntityState.Modified;
            return _context.SaveChangesAsync();
        }

        public async Task<Almacen?> ObtenerAlmacenPorIdAsync(int id) // metodo duplicado ia
        {
            return await _context.Almacenes.AsNoTracking().FirstOrDefaultAsync(a => a.IdAlmacen == id);
        }

        public async Task CrearAlmacenAsync(Almacen almacen)
        {
            await _context.Almacenes.AddAsync(almacen);
            await _context.SaveChangesAsync();
        }

        public async Task<Almacen?> ObtenerAlmacenPorCodigoAsync(string codigo)
        {
            return await _context.Almacenes.AsNoTracking().FirstOrDefaultAsync(a => a.Codigo == codigo);
        }

        public async Task<List<Almacen>> ObtenerAlmacenesAsync()
        {
            return await _context.Almacenes.AsNoTracking().ToListAsync();
        }

        public async Task ActualizarAsync(Almacen almacen)
        {
            _context.Almacenes.Update(almacen);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarAlmacenAsync(Almacen almacen)
        {
            _context.Almacenes.Remove(almacen);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> TieneUbicacionesAsociadasAsync(int idAlmacen)
        {
            return await _context.Ubicaciones
                                 .AnyAsync(a => a.IdAlmacen == idAlmacen);
        }

        public async Task<Almacen?> ObtenerAlmacenParaActualizarAsync(int id) // metodo duplicado 
        {
            return await _context.Almacenes.FirstOrDefaultAsync(almacen => almacen.IdAlmacen == id);
        }

        //public async Task<Almacen?> ListarValoresDeUnAlmacen(int idAlmacen)
        //{
        //    return await _context.Almacenes.AsNoTracking()
        //                                   .Include(m => m.MovimientoStock)
        //                                   .Include(m => m.)
        //}
    }
}
