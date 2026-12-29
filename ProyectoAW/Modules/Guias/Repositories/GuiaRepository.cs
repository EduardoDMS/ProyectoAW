using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProyectoAW.Infrastructure.Data;
using ProyectoAW.Modules.Guias.DTOs.Responses;
using ProyectoAW.Modules.Guias.Entities;
using ProyectoAW.Modules.Maestros.Estados.Entities;
using ProyectoAW.Modules.Maestros.Operaciones.Entities;

namespace ProyectoAW.Modules.Guias.Repositories;

public class GuiaRepository : IGuiaRepository
{
    private readonly AppDbContext _context;

    public GuiaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Guia>> ObtenerTodosAsync()
    {
        return await ConsultaGuias()
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Guia?> ObtenerPorIdAsync(int id)
    {
        return await ConsultaGuias()
            .FirstOrDefaultAsync(guia => guia.IdGuia == id);
    }

    public async Task<Guia?> ObtenerGuiaSalida(int id)
    {
        return await ConsultaGuias()
            .AsNoTracking()
            .FirstOrDefaultAsync(guia => guia.IdGuia == id
                && guia.IdTipoOperacionGuia == TipoOperacionGuiaIds.Salida);
    }
    public async Task<string?> ValidarReferenciasAsync(Guia guia)
    {
        if (!await _context.Usuarios.AnyAsync(usuario => usuario.IdUsuario == guia.IdUsuarioRegistro))
            return "No existe el usuario que registra la guía. Vuelve a iniciar sesión.";

        if (guia.IdProveedor.HasValue && !await _context.Proveedores.AnyAsync(proveedor => proveedor.IdProveedor == guia.IdProveedor.Value))
            return $"No existe el proveedor con ID {guia.IdProveedor.Value}.";

        if (guia.IdCliente.HasValue && !await _context.Clientes.AnyAsync(cliente => cliente.IdCliente == guia.IdCliente.Value))
            return $"No existe el cliente con ID {guia.IdCliente.Value}.";

        if (guia.IdAlmacenOrigen.HasValue && !await _context.Almacenes.AnyAsync(almacen => almacen.IdAlmacen == guia.IdAlmacenOrigen.Value))
            return $"No existe el almacén de origen con ID {guia.IdAlmacenOrigen.Value}.";

        if (guia.IdAlmacenDestino.HasValue && !await _context.Almacenes.AnyAsync(almacen => almacen.IdAlmacen == guia.IdAlmacenDestino.Value))
            return $"No existe el almacén de destino con ID {guia.IdAlmacenDestino.Value}.";

        foreach (var idProducto in guia.Detalles.Select(detalle => detalle.IdProducto).Distinct())
        {
            if (!await _context.Productos.AnyAsync(producto => producto.IdProducto == idProducto))
                return $"No existe el producto con ID {idProducto}.";
        }
        return null;
    }

    public async Task CrearAsync(Guia guia)
    {
        await _context.Guias.AddAsync(guia);
        await _context.SaveChangesAsync();
    }

    public async Task ActualizarAsync(Guia guia)
    {
        // ObtenerPorIdAsync devuelve la guía seguida por EF Core; basta con guardar sus cambios.
        await _context.SaveChangesAsync();
    }

    private IQueryable<Guia> ConsultaGuias()
    {
        return _context.Guias
            .Include(guia => guia.GuiaRelacionada) // la guia relacionada para cuando se crea una guia esta es relacionada con la guia en conjunto que lleva 
            .Include(guia => guia.TipoOperacion)
            .Include(guia => guia.Estado)
            .Include(guia => guia.Motivo)
            .Include(guia => guia.Proveedor)
            .Include(guia => guia.Cliente)
            .Include(guia => guia.AlmacenOrigen)
            .Include(guia => guia.AlmacenDestino)
            .Include(guia => guia.UsuarioRegistro)
            .Include(guia => guia.UsuarioOperador)
            .Include(guia => guia.Detalles)
            .ThenInclude(detalle => detalle.Producto);
    }

    public async Task<List<Guia>> ListarGuiasTipoOperacionAsync(int idTipoOperacion)
    {
        return await ConsultaGuias()
                    .Where(g => g.IdTipoOperacionGuia == idTipoOperacion)
                    .AsNoTracking()
                    .ToListAsync();
    }

    public async Task<Dictionary<int, int>> ContarGuiasPorEstadoAsync()
    {
        return await _context.Guias.Where(g => g.IdTipoOperacionGuia == TipoOperacionGuiaIds.Entrada || g.IdTipoOperacionGuia == TipoOperacionGuiaIds.Salida)
                                   .AsNoTracking()
                                   .GroupBy(g => g.IdEstadoGuia)
                                   .Select(grupo => new { Estado = grupo.Key, Total = grupo.Count() })
                                   .ToDictionaryAsync(x => x.Estado, x => x.Total);
    }

    public async Task<Dictionary<int, int>> ContarGuiasOperadorPorEstadoAsync(int idOperador)
    {
        return await _context.Guias
                                   .AsNoTracking()
                                   .Where(g => g.IdUsuarioOperador == idOperador &&
                                               (g.IdTipoOperacionGuia == TipoOperacionGuiaIds.Entrada ||
                                               g.IdTipoOperacionGuia == TipoOperacionGuiaIds.Salida))
                                   .GroupBy(g => g.IdEstadoGuia)
                                   .Select(grupo => new { Estado = grupo.Key, Total = grupo.Count() })
                                   .ToDictionaryAsync(x => x.Estado, x => x.Total);
    }

    public async Task<int> ContarEntradasPendientesAsync()
    {
        return await _context.Guias.AsNoTracking()
                                   .CountAsync(g => g.IdEstadoGuia == EstadoGuiasIds.Pendiente && g.IdTipoOperacionGuia == TipoOperacionGuiaIds.Entrada);
                                   
    }

    public async Task<int> ContarSalidasPendientesAsync()
    {
        return await _context.Guias.AsNoTracking().CountAsync(g => g.IdEstadoGuia == EstadoGuiasIds.Pendiente && g.IdTipoOperacionGuia == TipoOperacionGuiaIds.Salida);
    }

    public async Task<List<Guia>> ListarGuiaEntradaPendiente()
    {
        return await ConsultaGuias().AsNoTracking()
            .Where(g => g.IdEstadoGuia == EstadoGuiasIds.Pendiente && g.IdTipoOperacionGuia == TipoOperacionGuiaIds.Entrada)
            .ToListAsync();
    }

    public Task<List<Guia>> ListarGuiaSalidaPendiente()
    {
        return ConsultaGuias().AsNoTracking()
            .Where(g => g.IdEstadoGuia == EstadoGuiasIds.Pendiente && g.IdTipoOperacionGuia == TipoOperacionGuiaIds.Salida)
            .ToListAsync();
    }

    public async Task<List<Guia>> ListarGuiasEntradaPorOperadorAsync(int idOperador)
    {
        return await ConsultaGuias().AsNoTracking().Where(g => idOperador == g.IdUsuarioOperador && g.IdTipoOperacionGuia == TipoOperacionGuiaIds.Entrada).ToListAsync();
    }

    public async Task<List<Guia>> ListarGuiasSalidaPorOperadorAsync(int idOperador)
    {
        return await ConsultaGuias().AsNoTracking().Where(g => idOperador == g.IdUsuarioOperador && g.IdTipoOperacionGuia == TipoOperacionGuiaIds.Salida).ToListAsync();
    }

    public async Task<ContinuacionGuiaDatos> ObtenerContinuacionGuiaAsync(int idGuia, int idOperador)
    {
        return new ContinuacionGuiaDatos
        {
            Productos = await ObtenerContinuacionRecepcionAsync(idGuia, idOperador),
            Ubicaciones = await ObtenerContinuacionUbicacionAsync(idGuia, idOperador)
        };
    }

    public async Task<List<Guia>> ListarGuiasEnProcesoPorOperadorAsync(int idOperador)
    {
        return await ConsultaGuias().AsNoTracking().Where(g => idOperador == g.IdUsuarioOperador && g.IdEstadoGuia == EstadoGuiasIds.EnProceso).ToListAsync();
    }

    public async Task<List<Guia>> ListarGuiasFinalizadasPorOperadorAsync(int idOperador)
    {
        return await ConsultaGuias().AsNoTracking().Where(g => idOperador == g.IdUsuarioOperador && g.IdEstadoGuia == EstadoGuiasIds.Atendida).ToListAsync();
    }

    public async Task<List<Guia>> ListarLasUltimas10GuiasPasadas()
    {
        string ahora = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"); // pues como no es un date tuve q orientarlo a un string 

        return await ConsultaGuias()
                            .AsNoTracking() // se filtra por fecha
                            .Where(g => g.Estado.IdEstadoGuia == EstadoGuiasIds.Pendiente
                                        && g.FechaProgramada != null 
                                        && g.FechaProgramada.CompareTo(ahora) < 0) 
                            .OrderByDescending(g => g.FechaProgramada)//primero las recientes
                            .Take(10)//aca es el top 10
                            .ToListAsync();
    }

    public async Task<ContinuacionSalidaDatos> ObtenerContinuacionSalidaAsync(int idGuia, int idOperador)
    {
        return new ContinuacionSalidaDatos
        {
            Productos = await ObtenerContinuacionPreparacionSalidaAsync(idGuia, idOperador),
            Despachos = await ObtenerContinuacionDespachoSalidaAsync(idGuia, idOperador)
        };
    }


    public async Task<Guia?> ObtenerGuiaXCodigo(string codigo) => await ConsultaGuias().FirstOrDefaultAsync(g => g.NumeroGuia == codigo);
    



    #region Metodos_Privados
    // En vez de colocar todo en la funcion de repo mejor lo corte en metodos privados :v
    private async Task<List<ContinuacionRecepcionDatos>> ObtenerContinuacionRecepcionAsync(int idGuia, int idOperador)
    {
        var productosSolicitados = await _context.DetallesGuia
            .AsNoTracking()
            .Where(detalle => detalle.IdGuia == idGuia &&
                              detalle.Guia.IdUsuarioOperador == idOperador &&
                              detalle.Guia.IdTipoOperacionGuia == TipoOperacionGuiaIds.Entrada)
            .GroupBy(detalle => new
            {
                detalle.IdProducto,
                CodProducto = detalle.Producto.Codigo,
                NombreProducto = detalle.Producto.Nombre
            })
            .Select(grupo => new
            {
                grupo.Key.IdProducto,
                grupo.Key.CodProducto,
                grupo.Key.NombreProducto,
                CantidadSolicitada = grupo.Sum(detalle => detalle.Cantidad)
            })
            .ToListAsync();

        var cantidadesRegistradas = await _context.RecepcionesProductosGuia
            .AsNoTracking()
            .Where(recepcion => recepcion.IdGuia == idGuia &&
                                recepcion.IdUsuarioOperador == idOperador &&
                                !recepcion.EsProductoExtra)
            .GroupBy(recepcion => recepcion.IdProducto)
            .Select(grupo => new
            {
                IdProducto = grupo.Key,
                CantidadRegistrada = grupo.Sum(recepcion => recepcion.CantidadRecibida)
            })
            .ToDictionaryAsync(item => item.IdProducto, item => (decimal)item.CantidadRegistrada);

        return productosSolicitados
            .Select(producto =>
            {
                var registrada = cantidadesRegistradas.GetValueOrDefault(producto.IdProducto);
                return new ContinuacionRecepcionDatos
                {
                    IdProducto = producto.IdProducto,
                    CodProducto = producto.CodProducto,
                    NombreProducto = producto.NombreProducto,
                    CantidadSolicitada = producto.CantidadSolicitada,
                    CantidadRegistrada = registrada,
                    CantidadPendiente = producto.CantidadSolicitada - registrada
                };
            })
            .ToList();
    }
    private async Task<List<ContinuacionUbicacionDatos>> ObtenerContinuacionUbicacionAsync(int idGuia, int idOperador)
    {
        var productosGuia = await _context.DetallesGuia
            .AsNoTracking()
            .Where(detalle => detalle.IdGuia == idGuia &&
                              detalle.Guia.IdUsuarioOperador == idOperador &&
                              detalle.Guia.IdTipoOperacionGuia == TipoOperacionGuiaIds.Entrada)
            .GroupBy(detalle => new
            {
                detalle.IdProducto,
                CodProducto = detalle.Producto.Codigo,
                NombreProducto = detalle.Producto.Nombre
            })
            .Select(grupo => new
            {
                grupo.Key.IdProducto,
                grupo.Key.CodProducto,
                grupo.Key.NombreProducto
            })
            .ToListAsync();

        var recepciones = await _context.RecepcionesProductosGuia
            .AsNoTracking()
            .Where(recepcion => recepcion.IdGuia == idGuia &&
                                recepcion.IdUsuarioOperador == idOperador &&
                                !recepcion.EsProductoExtra)
            .GroupBy(recepcion => recepcion.IdProducto)
            .Select(grupo => new
            {
                IdProducto = grupo.Key,
                CantidadRecibida = grupo.Sum(recepcion => recepcion.CantidadRecibida)
            })
            .ToDictionaryAsync(item => item.IdProducto, item => (decimal)item.CantidadRecibida);

        var ubicaciones = await _context.UbicacionesRecepcionGuia
            .AsNoTracking()
            .Where(ubicacion => ubicacion.RecepcionProducto != null &&
                                ubicacion.RecepcionProducto.IdGuia == idGuia &&
                                ubicacion.RecepcionProducto.IdUsuarioOperador == idOperador &&
                                !ubicacion.RecepcionProducto.EsProductoExtra)
            .GroupBy(ubicacion => new
            {
                ubicacion.RecepcionProducto!.IdProducto,
                ubicacion.IdUbicacionDestino,
                CodigoUbicacion = ubicacion.UbicacionDestino!.Codigo,
                NombreUbicacion = ubicacion.UbicacionDestino.Nombre ?? string.Empty
            })
            .Select(grupo => new
            {
                grupo.Key.IdProducto,
                grupo.Key.IdUbicacionDestino,
                grupo.Key.CodigoUbicacion,
                grupo.Key.NombreUbicacion,
                CantidadUbicada = grupo.Sum(ubicacion => ubicacion.Cantidad)
            })
            .ToListAsync();

        return productosGuia
            .Select(producto =>
            {
                var recibida = recepciones.GetValueOrDefault(producto.IdProducto);
                var ubicacionesProducto = ubicaciones
                    .Where(ubicacion => ubicacion.IdProducto == producto.IdProducto)
                    .Select(ubicacion => new UbicacionRecepcionDatos
                    {
                        IdUbicacion = ubicacion.IdUbicacionDestino,
                        CodigoUbicacion = ubicacion.CodigoUbicacion,
                        NombreUbicacion = ubicacion.NombreUbicacion,
                        CantidadUbicada = ubicacion.CantidadUbicada
                    })
                    .ToList();
                var cantidadUbicada = ubicacionesProducto.Sum(ubicacion => ubicacion.CantidadUbicada);

                return new ContinuacionUbicacionDatos
                {
                    IdProducto = producto.IdProducto,
                    CodProducto = producto.CodProducto,
                    NombreProducto = producto.NombreProducto,
                    CantidadRecibida = recibida,
                    CantidadUbicada = cantidadUbicada,
                    CantidadPendiente = recibida - cantidadUbicada,
                    Ubicaciones = ubicacionesProducto
                };
            })
            .ToList();
    }
    //
    // 
    private async Task<List<ContinuacionPreparacionSalidaDatos>> ObtenerContinuacionPreparacionSalidaAsync(int idGuia, int idOperador)
    {
        var productos = await _context.DetallesGuia.AsNoTracking()
            .Where(d => d.IdGuia == idGuia && d.Guia.IdUsuarioOperador == idOperador &&
                        d.Guia.IdTipoOperacionGuia == TipoOperacionGuiaIds.Salida)
            .Select(d => new {
                d.IdProducto,
                CodProducto = d.Producto.Codigo,
                NombreProducto = d.Producto.Nombre,
                CantidadSolicitada = d.Cantidad
            })
            .ToListAsync();

        var preparadas = await _context.LecturasGuia.AsNoTracking()
            .Where(l => l.IdGuia == idGuia && l.IdUsuarioOperador == idOperador &&
                        l.Guia!.IdTipoOperacionGuia == TipoOperacionGuiaIds.Salida && l.Guia.IdUsuarioOperador == idOperador)
            .GroupBy(l => l.IdProducto)
            .Select(g => new { IdProducto = g.Key, Cantidad = g.Sum(l => (long)l.Cantidad) })
            .ToDictionaryAsync(x => x.IdProducto, x => (decimal)x.Cantidad);

        return productos.Select(p =>
        {
            var preparada = preparadas.GetValueOrDefault(p.IdProducto);
            return new ContinuacionPreparacionSalidaDatos
            {
                IdProducto = p.IdProducto,
                CodProducto = p.CodProducto,
                NombreProducto = p.NombreProducto,
                CantidadSolicitada = p.CantidadSolicitada,
                CantidadPreparada = preparada,
                CantidadPendiente = p.CantidadSolicitada - preparada
            };
        }).ToList();
    }
    private async Task<List<ContinuacionDespachoSalidaDatos>> ObtenerContinuacionDespachoSalidaAsync(int idGuia, int idOperador)
    {
        var productos = await _context.DetallesGuia.AsNoTracking()
            .Where(d => d.IdGuia == idGuia && d.Guia.IdUsuarioOperador == idOperador &&
                        d.Guia.IdTipoOperacionGuia == TipoOperacionGuiaIds.Salida)
            .Select(d => new { d.IdProducto, CodProducto = d.Producto.Codigo, NombreProducto = d.Producto.Nombre })
            .ToListAsync();

        var preparadas = await _context.LecturasGuia.AsNoTracking()
            .Where(l => l.IdGuia == idGuia && l.IdUsuarioOperador == idOperador &&
                        l.Guia!.IdTipoOperacionGuia == TipoOperacionGuiaIds.Salida && l.Guia.IdUsuarioOperador == idOperador)
            .GroupBy(l => l.IdProducto)
            .Select(g => new { IdProducto = g.Key, Cantidad = g.Sum(l => (long)l.Cantidad) })
            .ToDictionaryAsync(x => x.IdProducto, x => (decimal)x.Cantidad);

        var asignaciones = await _context.AsignacionesDespachoSalidaGuia.AsNoTracking()
            .Where(a => a.Lectura!.IdGuia == idGuia && a.Lectura.IdUsuarioOperador == idOperador &&
                        a.Lectura.Guia!.IdTipoOperacionGuia == TipoOperacionGuiaIds.Salida &&
                        a.Lectura.Guia.IdUsuarioOperador == idOperador)
            .Select(a => new {
                a.Lectura!.IdProducto,
                IdAsignacion = a.IdAsignacionDespachoSalidaGuia,
                IdPreparacion = a.IdLecturaGuia,
                IdUbicacion = a.IdUbicacionDespacho,
                CodigoUbicacion = a.UbicacionDespacho!.Codigo,
                NombreUbicacion = a.UbicacionDespacho.Nombre ?? string.Empty,
                a.Cantidad
            })
            .ToListAsync();

        return productos.Select(p =>
        {
            var preparada = preparadas.GetValueOrDefault(p.IdProducto);
            var ubicaciones = asignaciones.Where(a => a.IdProducto == p.IdProducto)
                .Select(a => new UbicacionDespachoSalidaDatos
                {
                    IdAsignacion = a.IdAsignacion,
                    IdPreparacion = a.IdPreparacion,
                    IdUbicacion = a.IdUbicacion,
                    CodigoUbicacion = a.CodigoUbicacion,
                    NombreUbicacion = a.NombreUbicacion,
                    Cantidad = a.Cantidad
                }).ToList();
            var despachada = ubicaciones.Sum(u => (decimal)u.Cantidad);
            return new ContinuacionDespachoSalidaDatos
            {
                IdProducto = p.IdProducto,
                CodProducto = p.CodProducto,
                NombreProducto = p.NombreProducto,
                CantidadPreparada = preparada,
                CantidadDespachada = despachada,
                CantidadPendiente = preparada - despachada,
                Ubicaciones = ubicaciones
            };
        }).ToList();
    }
    //
    #endregion

}
