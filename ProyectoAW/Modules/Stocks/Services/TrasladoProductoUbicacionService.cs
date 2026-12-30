using ProyectoAW.Infraestructure.RP;
using ProyectoAW.Infrastructure.Data;
using ProyectoAW.Modules.Maestros.Almacenes.Repositories;
using ProyectoAW.Modules.Maestros.Ubicaciones.Entities;
using ProyectoAW.Modules.Seguridad.Security_Session.Permisos.HttpAuth;
using ProyectoAW.Modules.Stocks.Dtos.Request;
using ProyectoAW.Modules.Stocks.Dtos.Response;
using ProyectoAW.Modules.Stocks.Entities;
using ProyectoAW.Modules.Stocks.Repositories;
using ProyectoAW.Modules.Stocks.Validacion;

namespace ProyectoAW.Modules.Stocks.Services;

public class TrasladoProductoUbicacionService
{
    private readonly ValidacionesGuia _validaciones;
    private readonly IAlmacenRepository _almacenes;
    private readonly ILecturaGuiaRepository _catalogo;
    private readonly IStockBalanceRepository _stocks;
    private readonly IMovimientoStockRepository _movimientos;
    private readonly ITransactionManager _transactions;
    private readonly ICurrentUserService _usuario;

    public TrasladoProductoUbicacionService(
        ValidacionesGuia validaciones, 
        IAlmacenRepository almacenes,
        ILecturaGuiaRepository catalogo,
        IStockBalanceRepository stocks,
        IMovimientoStockRepository movimientos,
        ITransactionManager transactions, 
        ICurrentUserService usuario)
    {
        _validaciones = validaciones;
        _almacenes = almacenes;
        _catalogo = catalogo;
        _stocks = stocks;
        _movimientos = movimientos;
        _transactions = transactions;
        _usuario = usuario;
    }

    public async Task<TrasladoProductoUbicacionDto> IniciarAsync()
    {
        await _validaciones.ExigirOperadorAsync();
        var p = new PreparacionTrasladoUbicacion
        {
            IdUsuarioOperador = _usuario.IdUsuario,
            FechaRegistro = DateTimeText.From(DateTime.Now)
        };
        _movimientos.AgregarPreparacionTraslado(p);
        await _movimientos.GuardarCambiosAsync();
        return CrearResumen(p);
    }
    
    public async Task<IReadOnlyList<TrasladoProductoUbicacionDto>> ListarEnProcesoAsync()
    {
        await _validaciones.ExigirOperadorAsync();
        return (await _movimientos.ListarTrasladosEnProcesoAsync(_usuario.IdUsuario)).Select(CrearResumen).ToList();
    }

    public async Task<object> ValidarUbicacionAsync(int idPreparacion, ValidarUbicacionTrasladoRequest request)
    {
        await _validaciones.ExigirOperadorAsync();
        var p = await ObtenerPreparacionAsync(idPreparacion);
        ExigirEnProceso(p);
        await ValidarAlmacenTrasladoAsync(p, request.IdAlmacen);
        if (request.Cantidad <= 0 || string.IsNullOrWhiteSpace(request.CodigoProducto))
            throw new NegocioException("Completa el producto y una cantidad mayor que cero.");
        var producto = await _catalogo.ObtenerProductoPorCodigoAsync(request.CodigoProducto.Trim());
        if (producto?.Activo != true)
            throw new NegocioException("El producto no existe o está inactivo.");
        var u = await ObtenerUbicacionAsync(request.IdAlmacen, request.CodigoUbicacion);
        long cantidadDisponible;
        long? cantidadPendiente = null;
        if (string.Equals(request.Tipo, "origen", StringComparison.OrdinalIgnoreCase))
        {
            long previo = p.Detalles.Where(d => d.IdProducto == producto.IdProducto && d.IdUbicacionOrigen == u.IdUbicacion)
                .Sum(d => (long)d.Cantidad);
            long total = previo + request.Cantidad;
            if (total > int.MaxValue)
                throw new NegocioException("La cantidad preparada supera el máximo permitido.");
            await ValidarStockOrigenAsync(producto.IdProducto, u.IdUbicacion, (int)total);
            cantidadDisponible = Math.Max(0, await ObtenerDisponibleAsync(producto.IdProducto, u.IdUbicacion) - previo);
        }
        else if (string.Equals(request.Tipo, "destino", StringComparison.OrdinalIgnoreCase))
        {
            var detalle = p.Detalles.FirstOrDefault(d => d.IdDetalleTraslado == request.IdDetalleTraslado &&
                d.IdProducto == producto.IdProducto)
                ?? throw new NegocioException("Selecciona un detalle preparado de este traslado y producto.");
            if (detalle.IdUbicacionOrigen == u.IdUbicacion)
                throw new NegocioException("El destino debe ser diferente del origen.");
            long pendiente = detalle.Cantidad - detalle.Destinos.Sum(d => (long)d.Cantidad);
            if (request.Cantidad > pendiente)
                throw new NegocioException($"Solo quedan {pendiente} unidades pendientes para este detalle.");
            await ValidarStockOrigenAsync(producto.IdProducto, detalle.IdUbicacionOrigen, detalle.Cantidad);
            await ValidarStockDestinoAsync(producto.IdProducto, u.IdUbicacion,
                checked(CantidadAsignadaDestino(p, producto.IdProducto, u.IdUbicacion) + request.Cantidad));
            cantidadDisponible = await ObtenerDisponibleAsync(producto.IdProducto, u.IdUbicacion);
            cantidadPendiente = pendiente;
        }
        else
            throw new NegocioException("El tipo de ubicación debe ser origen o destino.");
        return new { u.IdUbicacion, u.Codigo, u.Nombre, u.IdAlmacen, producto.IdProducto, cantidadDisponible, cantidadPendiente };
    }

    public async Task<TrasladoProductoUbicacionDto> PrepararAsync(int idPreparacion, PrepararTrasladoUbicacionRequest request)
    {
        await _validaciones.ExigirOperadorAsync();
        if (request.IdAlmacen <= 0 || request.Cantidad <= 0 || string.IsNullOrWhiteSpace(request.CodigoProducto) ||
            string.IsNullOrWhiteSpace(request.CodigoUbicacionOrigen))
            throw new NegocioException("Completa el producto, origen y cantidad.");

        TrasladoProductoUbicacionDto? resultado = null;
        await _transactions.ExecuteSerializableAsync(async _ =>
        {
            var p = await ObtenerPreparacionAsync(idPreparacion);
            
            ExigirEnProceso(p);
            
            int idAlmacen = await ValidarAlmacenTrasladoAsync(p, request.IdAlmacen);
            var producto = await _catalogo.ObtenerProductoPorCodigoAsync(request.CodigoProducto.Trim());
            
            if (producto?.Activo != true)
                throw new NegocioException("El producto no existe o está inactivo.");
            
            var origen = await ObtenerUbicacionAsync(idAlmacen, request.CodigoUbicacionOrigen);
            var detalle = p.Detalles.FirstOrDefault(d => d.IdProducto == producto.IdProducto && d.IdUbicacionOrigen == origen.IdUbicacion);
            long total = (long)(detalle?.Cantidad ?? 0) + request.Cantidad;
            
            if (total > int.MaxValue)
                throw new NegocioException("La cantidad preparada supera el máximo permitido.");
            
            await ValidarStockOrigenAsync(producto.IdProducto, origen.IdUbicacion, (int)total);
            p.IdAlmacen = idAlmacen;
            
            if (detalle is null)
            {
                detalle = new DetalleTrasladoUbicacion
                {
                    IdProducto = producto.IdProducto, IdUbicacionOrigen = origen.IdUbicacion,
                    Cantidad = request.Cantidad
                };
                p.Detalles.Add(detalle);
            }
            else
                detalle.Cantidad = (int)total;
            await _movimientos.GuardarCambiosAsync();
            // Recargar los datos de catálogo para las tarjetas del siguiente paso.
            resultado = await ObtenerResumenAsync(idPreparacion);
        });
        return resultado!;
    }

    public async Task<TrasladoProductoUbicacionDto> UbicarAsync(int idPreparacion, UbicarTrasladoRequest request)
    {
        await _validaciones.ExigirOperadorAsync();
        
        if (request.IdDetalleTraslado <= 0 || request.Cantidad <= 0 || string.IsNullOrWhiteSpace(request.CodigoUbicacionDestino))
            throw new NegocioException("Completa el detalle, destino y cantidad.");

        TrasladoProductoUbicacionDto? resultado = null;
        await _transactions.ExecuteSerializableAsync(async _ =>
        {
            var p = await ObtenerPreparacionAsync(idPreparacion);
            ExigirEnProceso(p);
            int idAlmacen = await ExigirAlmacenAsync(p);
            
            var d = p.Detalles.FirstOrDefault(x => x.IdDetalleTraslado == request.IdDetalleTraslado)
                ?? throw new NegocioException("El detalle no pertenece a este traslado.");
            var destino = await ObtenerUbicacionAsync(idAlmacen, request.CodigoUbicacionDestino);
            
            if (destino.IdUbicacion == d.IdUbicacionOrigen)
                throw new NegocioException("El destino debe ser diferente del origen.");
            
            await ValidarStockOrigenAsync(d.IdProducto, d.IdUbicacionOrigen, d.Cantidad);
            await ValidarStockDestinoAsync(d.IdProducto, destino.IdUbicacion,
                checked(CantidadAsignadaDestino(p, d.IdProducto, destino.IdUbicacion) + request.Cantidad));
            long ubicado = d.Destinos.Sum(x => (long)x.Cantidad);
            
            if (ubicado + request.Cantidad > d.Cantidad)
                throw new NegocioException($"Solo quedan {d.Cantidad - ubicado} unidades pendientes para este detalle.");
            var asignacion = d.Destinos.FirstOrDefault(x => x.IdUbicacionDestino == destino.IdUbicacion);
            
            if (asignacion is null)
                d.Destinos.Add(new DestinoTrasladoUbicacion { IdUbicacionDestino = destino.IdUbicacion, Cantidad = request.Cantidad });
            else
                asignacion.Cantidad = checked(asignacion.Cantidad + request.Cantidad);
            await _movimientos.GuardarCambiosAsync();
            
            resultado = await ObtenerResumenAsync(idPreparacion);
        });
        return resultado!;
    }

    public async Task<TrasladoProductoUbicacionDto> ObtenerResumenAsync(int idPreparacion)
    {
        await _validaciones.ExigirOperadorAsync();
        return CrearResumen(await ObtenerPreparacionAsync(idPreparacion));
    }

    public async Task<TrasladoProductoUbicacionDto> CancelarAsync(int idPreparacion)
    {
        await _validaciones.ExigirOperadorAsync();
        TrasladoProductoUbicacionDto? resultado = null;
        await _transactions.ExecuteSerializableAsync(async _ =>
        {
            var p = await ObtenerPreparacionAsync(idPreparacion);
            if (p.Estado != EstadoTrasladoUbicacion.Cancelado)
            {
                ExigirEnProceso(p);
                p.Estado = EstadoTrasladoUbicacion.Cancelado;
                await _movimientos.GuardarCambiosAsync();
            }
            resultado = CrearResumen(p);
        });
        return resultado!;
    }

    public async Task<TrasladoProductoUbicacionDto> FinalizarAsync(int idPreparacion)
    {
        await _validaciones.ExigirOperadorAsync();
        TrasladoProductoUbicacionDto? resultado = null;
        await _transactions.ExecuteSerializableAsync(async _ =>
        {
            var p = await ObtenerPreparacionAsync(idPreparacion);
            if (p.Estado == EstadoTrasladoUbicacion.Finalizado)
            {
                resultado = CrearResumen(p);
                return;
            }
            ExigirEnProceso(p);
            int idAlmacen = await ExigirAlmacenAsync(p);
            if (p.Detalles.Count == 0 || p.Detalles.Any(d => d.Destinos.Sum(x => (long)x.Cantidad) != d.Cantidad))
                throw new NegocioException("Ubica toda la cantidad preparada de cada detalle antes de finalizar.");

            // Validar todos los orígenes antes de aplicar entradas que pudieran financiar otras salidas.
            var cambios = new Dictionary<(int Producto, int Ubicacion), long>();
            foreach (var d in p.Detalles)
            {
                if (d.Producto?.Activo != true || d.UbicacionOrigen is null)
                    throw new NegocioException("Hay un producto u origen que ya no está activo.");
                var origen = await ObtenerUbicacionAsync(idAlmacen, d.UbicacionOrigen.Codigo);
                if (origen.IdUbicacion != d.IdUbicacionOrigen)
                    throw new NegocioException("El origen ya no pertenece al almacén.");
                await ValidarStockOrigenAsync(d.IdProducto, d.IdUbicacionOrigen, d.Cantidad);
                SumarCambio(cambios, (d.IdProducto, d.IdUbicacionOrigen), -d.Cantidad);
                foreach (var destino in d.Destinos)
                {
                    if (destino.UbicacionDestino is null || destino.IdUbicacionDestino == d.IdUbicacionOrigen)
                        throw new NegocioException("El destino no es válido.");
                    var ubicacion = await ObtenerUbicacionAsync(idAlmacen, destino.UbicacionDestino.Codigo);
                    if (ubicacion.IdUbicacion != destino.IdUbicacionDestino)
                        throw new NegocioException("El destino ya no pertenece al almacén.");
                    SumarCambio(cambios, (d.IdProducto, destino.IdUbicacionDestino), destino.Cantidad);
                }
            }

            foreach (var destino in p.Detalles.SelectMany(d => d.Destinos.Select(x =>
                         (d.IdProducto, x.IdUbicacionDestino, x.Cantidad)))
                     .GroupBy(x => (x.IdProducto, x.IdUbicacionDestino)))
                await ValidarStockDestinoAsync(destino.Key.IdProducto, destino.Key.IdUbicacionDestino,
                    destino.Sum(x => (long)x.Cantidad));

            var fecha = DateTimeText.From(DateTime.Now);
            foreach (var cambio in cambios.OrderBy(x => x.Key.Producto).ThenBy(x => x.Key.Ubicacion))
            {
                var stock = (await _stocks.ObtenerStockUbicacionAsync(cambio.Key.Ubicacion, cambio.Key.Producto)).FirstOrDefault();
                long nuevo = (stock?.CantidadActual ?? 0L) + cambio.Value;
                if (nuevo < 0 || nuevo > int.MaxValue)
                    throw new NegocioException("El saldo resultante está fuera del rango permitido.");
                if (stock is null && nuevo > 0)
                    await _stocks.AñadiendoStockUbicacionAsync(new StockUbicacion
                    {
                        IdProducto = cambio.Key.Producto, IdUbicacion = cambio.Key.Ubicacion,
                        CantidadActual = (int)nuevo, FechaUltimoRegistro = fecha
                    });
                else if (stock is not null)
                {
                    stock.CantidadActual = (int)nuevo;
                    stock.FechaUltimoRegistro = fecha;
                    await _stocks.ActualizarStockUbicacionAsync(stock);
                }
            }

            foreach (var d in p.Detalles)
                foreach (var destino in d.Destinos)
                    _movimientos.AgregarMovimiento(new MovimientoStock
                    {
                        IdPreparacionTraslado = p.IdPreparacionTraslado, IdAlmacen = idAlmacen,
                        IdProducto = d.IdProducto, ClaseMovimiento = ClaseMovimientoStock.TrasladoUbicaciones,
                        IdUsuarioOperador = _usuario.IdUsuario, IdUbicacionOrigen = d.IdUbicacionOrigen,
                        IdUbicacionDestino = destino.IdUbicacionDestino, Cantidad = destino.Cantidad,
                        Observacion = "Traslado entre ubicaciones del mismo almacén."
                    });
            p.Estado = EstadoTrasladoUbicacion.Finalizado;
            await _movimientos.GuardarCambiosAsync();
            resultado = CrearResumen(p);
        });
        return resultado!;
    }

    private static void SumarCambio(Dictionary<(int Producto, int Ubicacion), long> cambios, (int, int) clave, long cantidad) =>
        cambios[clave] = checked(cambios.GetValueOrDefault(clave) + cantidad);

    private async Task<PreparacionTrasladoUbicacion> ObtenerPreparacionAsync(int idPreparacion)
    {
        var p = await _movimientos.ObtenerPreparacionTrasladoAsync(idPreparacion)
            ?? throw new NegocioException("No se encontró la preparación del traslado.");
        if (p.IdUsuarioOperador != _usuario.IdUsuario)
            throw new NegocioException("La preparación pertenece a otro operador.");
        return p;
    }

    private static void ExigirEnProceso(PreparacionTrasladoUbicacion p)
    {
        if (p.Estado != EstadoTrasladoUbicacion.EnProceso)
            throw new NegocioException("El traslado ya no está en proceso.");
    }

    private async Task<int> ExigirAlmacenAsync(PreparacionTrasladoUbicacion p)
    {
        if (!p.IdAlmacen.HasValue)
            throw new NegocioException("Selecciona primero el almacén.");
        await ObtenerAlmacenAsync(p.IdAlmacen.Value);
        return p.IdAlmacen.Value;
    }

    private async Task<int> ValidarAlmacenTrasladoAsync(PreparacionTrasladoUbicacion p, int idAlmacen)
    {
        if (idAlmacen <= 0)
            throw new NegocioException("Selecciona un almacén válido.");
        if (p.IdAlmacen.HasValue && p.IdAlmacen.Value != idAlmacen)
            throw new NegocioException("El traslado pertenece a otro almacén.");
        await ObtenerAlmacenAsync(idAlmacen);
        return idAlmacen;
    }

    private async Task<ProyectoAW.Modules.Maestros.Almacenes.Entities.Almacen> ObtenerAlmacenAsync(int id)
    {
        var almacen = await _almacenes.ObtenerAlmacenPorIdAsync(id);
        if (almacen?.Activo != true)
            throw new NegocioException("El almacén no existe o está inactivo.");
        return almacen;
    }

    private async Task<Ubicacion> ObtenerUbicacionAsync(int idAlmacen, string codigo)
    {
        if (string.IsNullOrWhiteSpace(codigo))
            throw new NegocioException("Completa el código de ubicación.");
        var u = await _catalogo.ObtenerUbicacionActivaPorCodigoAsync(idAlmacen, codigo.Trim());
        if (u is null || u.IdAlmacen != idAlmacen || !u.Activo || u.EsUbicacionDespacho)
            throw new NegocioException("La ubicación debe estar activa, pertenecer al almacén y no ser de despacho.");
        return u;
    }

    private async Task ValidarStockOrigenAsync(int idProducto, int idUbicacion, int cantidad)
    {
        if (await ObtenerDisponibleAsync(idProducto, idUbicacion) < cantidad)
            throw new NegocioException("El stock de origen es insuficiente después de considerar las preparaciones de guías en proceso.");
    }

    private async Task<long> ObtenerDisponibleAsync(int idProducto, int idUbicacion)
    {
        var stock = (await _stocks.ObtenerStockUbicacionAsync(idUbicacion, idProducto)).FirstOrDefault();
        long preparado = await _movimientos.ObtenerCantidadPreparadaEnUbicacionAsync(idProducto, idUbicacion);
        return Math.Max(0L, (stock?.CantidadActual ?? 0L) - preparado);
    }

    private static long CantidadAsignadaDestino(PreparacionTrasladoUbicacion p, int idProducto, int idUbicacion) =>
        p.Detalles.Where(d => d.IdProducto == idProducto)
            .SelectMany(d => d.Destinos).Where(d => d.IdUbicacionDestino == idUbicacion)
            .Sum(d => (long)d.Cantidad);

    private async Task ValidarStockDestinoAsync(int idProducto, int idUbicacion, long cantidad)
    {
        if (await ObtenerDisponibleAsync(idProducto, idUbicacion) < cantidad)
            throw new NegocioException("La ubicación de destino no tiene el producto con stock disponible suficiente.");
    }

    private static TrasladoProductoUbicacionDto CrearResumen(PreparacionTrasladoUbicacion p) => new()
    {
        IdPreparacionTraslado = p.IdPreparacionTraslado, NumeroMovimiento = p.NumeroMovimiento,
        Estado = p.Estado.ToString(), IdAlmacen = p.IdAlmacen, NombreAlmacen = p.Almacen?.Nombre ?? string.Empty,
        Detalles = p.Detalles.OrderBy(d => d.IdDetalleTraslado).Select(d => new DetalleTrasladoDto
        {
            IdDetalleTraslado = d.IdDetalleTraslado, IdProducto = d.IdProducto,
            CodigoProducto = d.Producto?.Codigo ?? string.Empty, NombreProducto = d.Producto?.Nombre ?? string.Empty,
            IdUbicacionOrigen = d.IdUbicacionOrigen, CodigoUbicacionOrigen = d.UbicacionOrigen?.Codigo ?? string.Empty,
            NombreUbicacionOrigen = d.UbicacionOrigen?.Nombre ?? string.Empty, CantidadPreparada = d.Cantidad,
            Destinos = d.Destinos.OrderBy(x => x.IdDestinoTraslado).Select(x => new DestinoTrasladoDto
            {
                IdDestinoTraslado = x.IdDestinoTraslado, IdUbicacionDestino = x.IdUbicacionDestino,
                CodigoUbicacionDestino = x.UbicacionDestino?.Codigo ?? string.Empty,
                NombreUbicacionDestino = x.UbicacionDestino?.Nombre ?? string.Empty, Cantidad = x.Cantidad
            }).ToList()
        }).ToList()
    };
}
