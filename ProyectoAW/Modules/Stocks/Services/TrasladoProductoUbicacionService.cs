using ProyectoAW.Infraestructure.RP;
using ProyectoAW.Infrastructure.Data;
using ProyectoAW.Modules.Maestros.Almacenes.Repositories;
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

    public TrasladoProductoUbicacionService(ValidacionesGuia validaciones, IAlmacenRepository almacenes,
        ILecturaGuiaRepository catalogo, IStockBalanceRepository stocks, IMovimientoStockRepository movimientos,
        ITransactionManager transactions, ICurrentUserService usuario)
    {
        _validaciones = validaciones;
        _almacenes = almacenes;
        _catalogo = catalogo;
        _stocks = stocks;
        _movimientos = movimientos;
        _transactions = transactions;
        _usuario = usuario;
    }

    public async Task<TrasladoProductoUbicacionDto> PrepararAsync(PrepararTrasladoUbicacionRequest request)
    {
        await _validaciones.ExigirOperadorAsync();
        if (request.IdSolicitud == Guid.Empty || request.IdAlmacen <= 0 || request.Cantidad <= 0 ||
            string.IsNullOrWhiteSpace(request.CodigoProducto) || string.IsNullOrWhiteSpace(request.CodigoUbicacionOrigen))
            throw new NegocioException("Completa los datos de la preparación.");

        TrasladoProductoUbicacionDto? resultado = null;
        await _transactions.ExecuteSerializableAsync(async _ =>
        {
            var existente = await _movimientos.ObtenerPreparacionTrasladoAsync(request.IdSolicitud);
            if (existente is not null)
            {
                ExigirPropietario(existente);
                if (existente.IdAlmacen != request.IdAlmacen || existente.Cantidad != request.Cantidad ||
                    !Coincide(existente.Producto?.Codigo, request.CodigoProducto) ||
                    !Coincide(existente.UbicacionOrigen?.Codigo, request.CodigoUbicacionOrigen))
                    throw new NegocioException("El identificador ya pertenece a otra preparación.");
                resultado = CrearResumen(existente);
                return;
            }

            if (await _movimientos.ObtenerTrasladoPorSolicitudAsync(request.IdSolicitud) is not null)
                throw new NegocioException("El identificador ya corresponde a un traslado registrado.");

            var almacen = await _almacenes.ObtenerAlmacenPorIdAsync(request.IdAlmacen);
            if (almacen is null || !almacen.Activo)
                throw new NegocioException("El almacén no existe o está inactivo.");

            var producto = await _catalogo.ObtenerProductoPorCodigoAsync(request.CodigoProducto);
            if (producto is null || !producto.Activo)
                throw new NegocioException("El producto no existe o está inactivo.");

            var origen = await _catalogo.ObtenerUbicacionActivaPorCodigoAsync(request.IdAlmacen, request.CodigoUbicacionOrigen);
            if (origen is null)
                throw new NegocioException("La ubicación de origen no está activa o no pertenece al almacén.");

            await ValidarStockOrigenAsync(producto.IdProducto, origen.IdUbicacion, request.Cantidad);
            var preparacion = new PreparacionTrasladoUbicacion
            {
                IdSolicitud = request.IdSolicitud, IdUsuarioOperador = _usuario.IdUsuario,
                IdAlmacen = request.IdAlmacen, IdProducto = producto.IdProducto,
                IdUbicacionOrigen = origen.IdUbicacion, Cantidad = request.Cantidad,
                FechaRegistro = DateTimeText.From(DateTime.Now)
            };
            _movimientos.AgregarPreparacionTraslado(preparacion);
            await _movimientos.GuardarCambiosAsync();
            resultado = CrearResumen(preparacion, almacen.Nombre, producto.Codigo, producto.Nombre, origen.Codigo, origen.Nombre);
        });
        return resultado!;
    }

    public async Task<TrasladoProductoUbicacionDto> UbicarAsync(Guid idSolicitud, UbicarTrasladoRequest request)
    {
        await _validaciones.ExigirOperadorAsync();
        if (request.Cantidad <= 0 || string.IsNullOrWhiteSpace(request.CodigoUbicacionDestino) ||
            string.IsNullOrWhiteSpace(request.CodigoProducto))
            throw new NegocioException("Completa el producto, destino y cantidad.");

        TrasladoProductoUbicacionDto? resultado = null;
        await _transactions.ExecuteSerializableAsync(async _ =>
        {
            var preparacion = await ObtenerPreparacionAsync(idSolicitud);
            if (preparacion.IdMovimientoStock.HasValue)
                throw new NegocioException("El traslado ya fue finalizado.");
            if (!Coincide(preparacion.Producto?.Codigo, request.CodigoProducto) || preparacion.Cantidad != request.Cantidad)
                throw new NegocioException("El producto y la cantidad deben coincidir con la preparación.");

            var destino = await _catalogo.ObtenerUbicacionActivaPorCodigoAsync(preparacion.IdAlmacen, request.CodigoUbicacionDestino);
            if (destino is null || destino.IdUbicacion == preparacion.IdUbicacionOrigen)
                throw new NegocioException("Selecciona una ubicación de destino activa y diferente del origen en el mismo almacén.");

            preparacion.IdUbicacionDestino = destino.IdUbicacion;
            await _movimientos.GuardarCambiosAsync();
            resultado = CrearResumen(preparacion) with
            {
                CodigoUbicacionDestino = destino.Codigo,
                NombreUbicacionDestino = destino.Nombre ?? string.Empty
            };
        });
        return resultado!;
    }

    public async Task<TrasladoProductoUbicacionDto> ObtenerResumenAsync(Guid idSolicitud)
    {
        await _validaciones.ExigirOperadorAsync();
        return CrearResumen(await ObtenerPreparacionAsync(idSolicitud));
    }

    public async Task<TrasladoProductoUbicacionDto> FinalizarAsync(Guid idSolicitud)
    {
        await _validaciones.ExigirOperadorAsync();
        TrasladoProductoUbicacionDto? resultado = null;
        await _transactions.ExecuteSerializableAsync(async _ =>
        {
            var preparacion = await ObtenerPreparacionAsync(idSolicitud);
            if (preparacion.IdMovimientoStock.HasValue)
            {
                resultado = CrearResumen(preparacion);
                return;
            }
            if (!preparacion.IdUbicacionDestino.HasValue || preparacion.UbicacionDestino is null)
                throw new NegocioException("Primero ubica la cantidad preparada en el destino.");

            var almacen = await _almacenes.ObtenerAlmacenPorIdAsync(preparacion.IdAlmacen);
            if (almacen is null || !almacen.Activo || preparacion.Producto?.Activo != true)
                throw new NegocioException("El almacén o producto ya no está activo.");

            var origen = await _catalogo.ObtenerUbicacionActivaPorCodigoAsync(preparacion.IdAlmacen, preparacion.UbicacionOrigen!.Codigo);
            var destino = await _catalogo.ObtenerUbicacionActivaPorCodigoAsync(preparacion.IdAlmacen, preparacion.UbicacionDestino.Codigo);
            if (origen?.IdUbicacion != preparacion.IdUbicacionOrigen || destino?.IdUbicacion != preparacion.IdUbicacionDestino)
                throw new NegocioException("Las ubicaciones ya no están habilitadas en el almacén.");

            var stockOrigen = await ValidarStockOrigenAsync(preparacion.IdProducto, preparacion.IdUbicacionOrigen, preparacion.Cantidad);
            var stockDestino = (await _stocks.ObtenerStockUbicacionAsync(preparacion.IdUbicacionDestino.Value, preparacion.IdProducto)).FirstOrDefault();
            if ((long)(stockDestino?.CantidadActual ?? 0) + preparacion.Cantidad > int.MaxValue)
                throw new NegocioException("La cantidad de destino supera el máximo permitido.");

            var fecha = DateTimeText.From(DateTime.Now);
            stockOrigen.CantidadActual -= preparacion.Cantidad;
            stockOrigen.FechaUltimoRegistro = fecha;
            await _stocks.ActualizarStockUbicacionAsync(stockOrigen);
            if (stockDestino is null)
                await _stocks.AñadiendoStockUbicacionAsync(new StockUbicacion
                {
                    IdProducto = preparacion.IdProducto, IdUbicacion = preparacion.IdUbicacionDestino.Value,
                    CantidadActual = preparacion.Cantidad, FechaUltimoRegistro = fecha
                });
            else
            {
                stockDestino.CantidadActual += preparacion.Cantidad;
                stockDestino.FechaUltimoRegistro = fecha;
                await _stocks.ActualizarStockUbicacionAsync(stockDestino);
            }

            var movimiento = new MovimientoStock
            {
                IdAlmacen = preparacion.IdAlmacen, IdProducto = preparacion.IdProducto,
                ClaseMovimiento = ClaseMovimientoStock.TrasladoUbicaciones, IdSolicitudTraslado = idSolicitud,
                IdUsuarioOperador = _usuario.IdUsuario, IdUbicacionOrigen = preparacion.IdUbicacionOrigen,
                IdUbicacionDestino = preparacion.IdUbicacionDestino, Cantidad = preparacion.Cantidad,
                Observacion = "Traslado entre ubicaciones del mismo almacén."
            };
            _movimientos.AgregarMovimiento(movimiento);
            await _movimientos.GuardarCambiosAsync();
            preparacion.IdMovimientoStock = movimiento.IdMovimientoStock;
            await _movimientos.GuardarCambiosAsync();
            resultado = CrearResumen(preparacion);
        });
        return resultado!;
    }

    private async Task<PreparacionTrasladoUbicacion> ObtenerPreparacionAsync(Guid idSolicitud)
    {
        var preparacion = await _movimientos.ObtenerPreparacionTrasladoAsync(idSolicitud)
            ?? throw new NegocioException("No se encontró la preparación del traslado.");
        ExigirPropietario(preparacion);
        return preparacion;
    }

    private void ExigirPropietario(PreparacionTrasladoUbicacion preparacion)
    {
        if (preparacion.IdUsuarioOperador != _usuario.IdUsuario)
            throw new NegocioException("La preparación pertenece a otro operador.");
    }

    private async Task<StockUbicacion> ValidarStockOrigenAsync(int idProducto, int idUbicacion, int cantidad)
    {
        var stock = (await _stocks.ObtenerStockUbicacionAsync(idUbicacion, idProducto)).FirstOrDefault();
        var preparado = await _movimientos.ObtenerCantidadPreparadaEnUbicacionAsync(idProducto, idUbicacion);
        if (stock is null || (long)stock.CantidadActual - preparado < cantidad)
            throw new NegocioException("El stock de origen es insuficiente después de considerar las preparaciones en proceso.");
        return stock;
    }

    private static bool Coincide(string? actual, string recibido) =>
        string.Equals(actual?.Trim(), recibido?.Trim(), StringComparison.OrdinalIgnoreCase);

    private static TrasladoProductoUbicacionDto CrearResumen(PreparacionTrasladoUbicacion p,
        string? nombreAlmacen = null, string? codigoProducto = null, string? nombreProducto = null,
        string? codigoOrigen = null, string? nombreOrigen = null) => new()
    {
        IdSolicitud = p.IdSolicitud, IdMovimientoStock = p.IdMovimientoStock, IdAlmacen = p.IdAlmacen,
        NombreAlmacen = nombreAlmacen ?? p.Almacen?.Nombre ?? string.Empty,
        CodigoProducto = codigoProducto ?? p.Producto?.Codigo ?? string.Empty,
        NombreProducto = nombreProducto ?? p.Producto?.Nombre ?? string.Empty,
        CodigoUbicacionOrigen = codigoOrigen ?? p.UbicacionOrigen?.Codigo ?? string.Empty,
        NombreUbicacionOrigen = nombreOrigen ?? p.UbicacionOrigen?.Nombre ?? string.Empty,
        CodigoUbicacionDestino = p.UbicacionDestino?.Codigo ?? string.Empty,
        NombreUbicacionDestino = p.UbicacionDestino?.Nombre ?? string.Empty,
        Cantidad = p.Cantidad,
        CantidadUbicada = p.IdUbicacionDestino.HasValue ? p.Cantidad : 0
    };
}
