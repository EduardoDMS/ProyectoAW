using ProyectoAW.Infraestructure.RP;
using ProyectoAW.Infrastructure.Data;
using ProyectoAW.Modules.Guias.DTOs.Requests;
using ProyectoAW.Modules.Guias.DTOs.Responses;
using ProyectoAW.Modules.Guias.Entities;
using ProyectoAW.Modules.Guias.Repositories;
using ProyectoAW.Modules.Maestros.Estados.Entities;
using ProyectoAW.Modules.Maestros.MotivosGuia.Entities;
using ProyectoAW.Modules.Maestros.MotivosGuia.Repositories;
using ProyectoAW.Modules.Maestros.Operaciones.Entities;
using ProyectoAW.Modules.Maestros.TipoComportamientos.Entities;
using ProyectoAW.Modules.Seguridad.Security_Session.Permisos.HttpAuth;
using ProyectoAW.Modules.Seguridad.Usuarios.Entitites;
using ProyectoAW.Modules.Stocks.Repositories;
using ProyectoAW.Modules.Stocks.Validacion;

namespace ProyectoAW.Modules.Guias.Services;

public class GuiaService : IGuiaService
{
    private readonly ValidacionesGuia _validacionesGuia;
    private readonly IGuiaRepository _repository;
    private readonly IMotivoGuiaRepository _motivoRepository;
    private readonly ICurrentUserService _currentUser;
    private readonly ITransactionManager _transactions;
    private readonly IStockBalanceRepository _stockRepository;

    public GuiaService(ValidacionesGuia validacionesGuia,
                       IGuiaRepository repository,
                       IMotivoGuiaRepository motivoRepository,
                       ICurrentUserService currentUser,
                       ITransactionManager transactions,
                       IStockBalanceRepository stockRepository)
    {
        _validacionesGuia = validacionesGuia;
        _repository = repository;
        _motivoRepository = motivoRepository;
        _currentUser = currentUser;
        _transactions = transactions;
        _stockRepository = stockRepository;
    }
    // ConvertirADto eliminar

    public async Task<List<GuiaDto>> ObtenerTodosAsync()
    {
        var guias = await _repository.ObtenerTodosAsync();
        return guias.Select(guia => new GuiaDto
        {
            IdUsuarioRegistro = guia.IdUsuarioRegistro,
            UsuarioNombre = NombreCompleto(guia.UsuarioRegistro),
            NombreOperador = guia.UsuarioOperador is null ? null : NombreCompleto(guia.UsuarioOperador),
            IdGuia = guia.IdGuia,
            NumeroGuia = guia.NumeroGuia,
            IdTipoOperacionGuia = guia.IdTipoOperacionGuia,
            TipoOperacion = guia.TipoOperacion.Nombre,
            IdMotivoGuia = guia.IdMotivoGuia,
            IdGuiaRelacionada = guia.IdGuiaRelacionada,
            Motivo = guia.Motivo?.NombreMotivo ?? string.Empty,
            Estado = guia.Estado.Nombre,
            IdProveedor = guia.IdProveedor,
            Proveedor = guia.Proveedor?.RazonSocial,
            IdCliente = guia.IdCliente,
            Cliente = guia.Cliente?.RazonSocial,
            IdAlmacenOrigen = guia.IdAlmacenOrigen,
            AlmacenOrigen = guia.AlmacenOrigen?.Nombre,
            IdAlmacenDestino = guia.IdAlmacenDestino,
            AlmacenDestino = guia.AlmacenDestino?.Nombre,
            FechaProgramada = guia.FechaProgramada,
            TipoDocumentoReferencia = guia.TipoDocumentoReferencia,
            NumeroDocumentoReferencia = guia.NumeroDocumentoReferencia,
            Observacion = guia.Observacion,
            Detalles = guia.Detalles.Select(detalle => new DetalleGuiaDto
            {
                IdProducto = detalle.IdProducto,
                Producto = detalle.Producto.Nombre,
                CodProducto = detalle.Producto.Codigo,
                Cantidad = detalle.Cantidad
            }).ToList()
        }).ToList();
    }

    public async Task<List<GuiaDto>> ListarGuiasXtipoOperacionAsync(int idTipoOperacionGuia)
    {
        var guiasOperacion = await _repository.ListarGuiasTipoOperacionAsync(idTipoOperacionGuia);
        return guiasOperacion.Select(guia => new GuiaDto
        {
            IdUsuarioRegistro = guia.IdUsuarioRegistro,
            UsuarioNombre = NombreCompleto(guia.UsuarioRegistro),
            NombreOperador = guia.UsuarioOperador is null ? null : NombreCompleto(guia.UsuarioOperador),
            IdGuia = guia.IdGuia,
            NumeroGuia = guia.NumeroGuia,
            TipoOperacion = guia.TipoOperacion.Nombre,
            IdMotivoGuia = guia.IdMotivoGuia,
            IdGuiaRelacionada = guia.IdGuiaRelacionada,
            Motivo = guia.Motivo?.NombreMotivo ?? string.Empty,
            Estado = guia.Estado.Nombre,
            IdProveedor = guia.IdProveedor,
            Proveedor = guia.Proveedor?.RazonSocial,
            IdCliente = guia.IdCliente,
            Cliente = guia.Cliente?.RazonSocial,
            IdAlmacenOrigen = guia.IdAlmacenOrigen,
            AlmacenOrigen = guia.AlmacenOrigen?.Nombre,
            IdAlmacenDestino = guia.IdAlmacenDestino,
            AlmacenDestino = guia.AlmacenDestino?.Nombre,
            FechaProgramada = guia.FechaProgramada,
            TipoDocumentoReferencia = guia.TipoDocumentoReferencia,
            NumeroDocumentoReferencia = guia.NumeroDocumentoReferencia,
            Observacion = guia.Observacion,
            Detalles = guia.Detalles.Select(detalle => new DetalleGuiaDto
            {
                IdProducto = detalle.IdProducto,
                Producto = detalle.Producto.Nombre,
                CodProducto = detalle.Producto.Codigo,
                Cantidad = detalle.Cantidad
            }).ToList()
        }).ToList();
    }

    public async Task<GuiaDto?> ObtenerPorIdAsync(int id)
    {
        var guia = await _repository.ObtenerPorIdAsync(id);

        if (guia == null)
            throw new NegocioException($"No se pudo encontrar la guia con id {id}.");

        return new GuiaDto
        {
            IdUsuarioRegistro = guia.IdUsuarioRegistro,
            UsuarioNombre = NombreCompleto(guia.UsuarioRegistro),
            NombreOperador = guia.UsuarioOperador is null ? null : NombreCompleto(guia.UsuarioOperador),
            IdGuia = guia.IdGuia,
            NumeroGuia = guia.NumeroGuia,
            IdTipoOperacionGuia = guia.IdTipoOperacionGuia,
            TipoOperacion = guia.TipoOperacion.Nombre,
            IdMotivoGuia = guia.IdMotivoGuia,
            IdGuiaRelacionada = guia.IdGuiaRelacionada,
            Motivo = guia.Motivo?.NombreMotivo ?? string.Empty,
            Estado = guia.Estado.Nombre,
            IdProveedor = guia.IdProveedor,
            Proveedor = guia.Proveedor?.RazonSocial,
            IdCliente = guia.IdCliente,
            Cliente = guia.Cliente?.RazonSocial,
            IdAlmacenOrigen = guia.IdAlmacenOrigen,
            AlmacenOrigen = guia.AlmacenOrigen?.Nombre,
            IdAlmacenDestino = guia.IdAlmacenDestino,
            AlmacenDestino = guia.AlmacenDestino?.Nombre,
            FechaProgramada = guia.FechaProgramada,
            TipoDocumentoReferencia = guia.TipoDocumentoReferencia,
            NumeroDocumentoReferencia = guia.NumeroDocumentoReferencia,
            Observacion = guia.Observacion,
            Detalles = guia.Detalles.Select(detalle => new DetalleGuiaDto
            {
                IdProducto = detalle.IdProducto,
                Producto = detalle.Producto.Nombre,
                CodProducto = detalle.Producto.Codigo,
                Cantidad = detalle.Cantidad
            }).ToList()
        };
    }

    public async Task<GuiaDto> ObtenerGuiaXcodigo(string codigo)
    {
        var guia = await _repository.ObtenerGuiaXCodigo(codigo);

        if (guia == null)
            throw new NegocioException($"No se encontro una guia con el codigo de {codigo}");

        return new GuiaDto
        {
            IdUsuarioRegistro = guia.IdUsuarioRegistro,
            UsuarioNombre = NombreCompleto(guia.UsuarioRegistro),
            NombreOperador = guia.UsuarioOperador is null ? null : NombreCompleto(guia.UsuarioOperador),
            IdGuia = guia.IdGuia,
            NumeroGuia = guia.NumeroGuia,
            IdTipoOperacionGuia = guia.IdTipoOperacionGuia,
            TipoOperacion = guia.TipoOperacion.Nombre,
            IdMotivoGuia = guia.IdMotivoGuia,
            IdGuiaRelacionada = guia.IdGuiaRelacionada,
            Motivo = guia.Motivo?.NombreMotivo ?? string.Empty,
            Estado = guia.Estado.Nombre,
            IdProveedor = guia.IdProveedor,
            Proveedor = guia.Proveedor?.RazonSocial,
            IdCliente = guia.IdCliente,
            Cliente = guia.Cliente?.RazonSocial,
            IdAlmacenOrigen = guia.IdAlmacenOrigen,
            AlmacenOrigen = guia.AlmacenOrigen?.Nombre,
            IdAlmacenDestino = guia.IdAlmacenDestino,
            AlmacenDestino = guia.AlmacenDestino?.Nombre,
            FechaProgramada = guia.FechaProgramada,
            TipoDocumentoReferencia = guia.TipoDocumentoReferencia,
            NumeroDocumentoReferencia = guia.NumeroDocumentoReferencia,
            Observacion = guia.Observacion,
            Detalles = guia.Detalles.Select(detalle => new DetalleGuiaDto
            {
                IdProducto = detalle.IdProducto,
                Producto = detalle.Producto.Nombre,
                CodProducto = detalle.Producto.Codigo,
                Cantidad = detalle.Cantidad
            }).ToList()
        };
    }
    
    public async Task<GuiaDto?> ObtenerGuiaSalidaAsync(int id)
    {
        var guia = await _repository.ObtenerGuiaSalida(id);
        if (guia is null)
            return null;

        var guiaDto = new GuiaDto
        {
            IdUsuarioRegistro = guia.IdUsuarioRegistro,
            UsuarioNombre = NombreCompleto(guia.UsuarioRegistro),
            NombreOperador = guia.UsuarioOperador is null ? null : NombreCompleto(guia.UsuarioOperador),
            IdGuia = guia.IdGuia,
            NumeroGuia = guia.NumeroGuia,
            IdTipoOperacionGuia = guia.IdTipoOperacionGuia,
            TipoOperacion = guia.TipoOperacion.Nombre,
            IdMotivoGuia = guia.IdMotivoGuia,
            IdGuiaRelacionada = guia.IdGuiaRelacionada,
            Motivo = guia.Motivo?.NombreMotivo ?? string.Empty,
            Estado = guia.Estado.Nombre,
            IdProveedor = guia.IdProveedor,
            Proveedor = guia.Proveedor?.RazonSocial,
            IdCliente = guia.IdCliente,
            Cliente = guia.Cliente?.RazonSocial,
            IdAlmacenOrigen = guia.IdAlmacenOrigen,
            AlmacenOrigen = guia.AlmacenOrigen?.Nombre,
            IdAlmacenDestino = guia.IdAlmacenDestino,
            AlmacenDestino = guia.AlmacenDestino?.Nombre,
            FechaProgramada = guia.FechaProgramada,
            TipoDocumentoReferencia = guia.TipoDocumentoReferencia,
            NumeroDocumentoReferencia = guia.NumeroDocumentoReferencia,
            Observacion = guia.Observacion,
            Detalles = new List<DetalleGuiaDto>()
        };

        foreach (var detalle in guia.Detalles)
        {
            var stockAlmacen = guia.IdAlmacenOrigen.HasValue
                ? await _stockRepository.ObtenerStockAlmacenAsync(guia.IdAlmacenOrigen.Value, detalle.IdProducto)
                : new List<ProyectoAW.Modules.Stocks.Entities.StockAlmacen>();//nunca se pone la referencia correcta :v
            var stockUbicaciones = guia.IdAlmacenOrigen.HasValue
                ? await _stockRepository.ObtenerStockUbicacionAlmacenAsync(guia.IdAlmacenOrigen.Value, detalle.IdProducto)
                : new List<ProyectoAW.Modules.Stocks.Entities.StockUbicacion>();

            guiaDto.Detalles.Add(new DetalleGuiaDto
            {
                IdProducto = detalle.IdProducto,
                Producto = detalle.Producto.Nombre,
                CodProducto = detalle.Producto.Codigo,
                Cantidad = detalle.Cantidad,
                StockDisponible = stockAlmacen.Sum(item => item.StockDisponible),
                UbicacionesAlmacen = SeleccionarUbicacionesSugeridas(stockUbicaciones, detalle.Cantidad)
            });
        }

        return guiaDto;
    }
    private static List<UbicacionStockGuiaDto> SeleccionarUbicacionesSugeridas(
        IEnumerable<ProyectoAW.Modules.Stocks.Entities.StockUbicacion> stocks, decimal cantidadSolicitada)
    {
        var disponibles = stocks
            .Where(stock => stock.CantidadActual > 0 && stock.Ubicacion?.Activo == true)
            .OrderBy(stock => stock.CantidadActual)
            .ThenBy(stock => stock.IdUbicacion)
            .ToList();

        if (cantidadSolicitada <= 0)
            return new List<UbicacionStockGuiaDto>();

        var suficiente = disponibles.FirstOrDefault(stock => stock.CantidadActual >= cantidadSolicitada);
        var seleccionadas = new List<ProyectoAW.Modules.Stocks.Entities.StockUbicacion>();
        if (suficiente is not null)
        {
            seleccionadas.Add(suficiente);
        }
        else
        {
            decimal acumulado = 0;
            foreach (var stock in disponibles.OrderByDescending(stock => stock.CantidadActual).ThenBy(stock => stock.IdUbicacion))
            {
                seleccionadas.Add(stock);
                acumulado += stock.CantidadActual;
                if (acumulado >= cantidadSolicitada)
                    break;
            }
        }

        return seleccionadas.Select(stock => new UbicacionStockGuiaDto
        {
            IdUbicacion = stock.IdUbicacion,
            CodigoUbicacion = stock.Ubicacion!.Codigo,
            NombreUbicacion = stock.Ubicacion.Nombre ?? string.Empty,
            Cantidad = stock.CantidadActual
        }).ToList();
    }

    public async Task<GuiaDto> CrearAsync(CrearGuiaDto request)
    {
        // obtienes el valor del usuario que esta en sesion 
        var idUsuarioRegistro = _currentUser.IdUsuario;
        if (idUsuarioRegistro <= 0)
            throw new NegocioException("No se pudo identificar al usuario que registra la guía. Inicia sesión nuevamente.");
        //obtienes fecha por medio de texto 
        if (!ProyectoAW.Infrastructure.Data.DateTimeText.TryNormalize(request.FechaProgramada, out var fechaProgramada))
            throw new NegocioException("La fecha programada no tiene un formato válido.");
        //compruebas si el motivo guia enviado es valido 
        if (request.IdMotivoGuia <= 0)
            throw new NegocioException("Debe seleccionar un motivo de guía válido.");

        // esos 3 metodos seguidos son para habilitar que campos requiere y que campos no requiere pasar en la guia 
        var motivo = await ObtenerMotivoActivoAsync(request.IdMotivoGuia);
        ValidarOperacionSolicitada(request.IdTipoOperacion, motivo);
        ValidarDatosMotivo(
            motivo,
            request.IdProveedor,
            request.IdCliente,
            request.IdAlmacenOrigen,
            request.IdAlmacenDestino);

        //comprueba si es traslado interno 
        var esTrasladoInterno = motivo.IdTipoComportamiento == TipoComportamientoGuiaIds.TrasladoInterno;
        if (esTrasladoInterno)
            ValidarMotivoTraslado(motivo, request.IdProveedor, request.IdCliente, request.IdAlmacenOrigen, request.IdAlmacenDestino);

        // crea una primera instancia de guia 
        var guia = new Guia
        {
            IdUsuarioRegistro = idUsuarioRegistro,
            NumeroGuia = string.Empty,
            IdTipoOperacionGuia = motivo.IdTipoOperacionGuia,
            IdMotivoGuia = motivo.IdMotivoGuia,
            IdEstadoGuia = EstadoGuiasIds.Pendiente,
            IdProveedor = motivo.RequiereProveedor ? request.IdProveedor : null,
            IdCliente = motivo.RequiereCliente ? request.IdCliente : null,
            IdAlmacenOrigen = motivo.RequiereAlmacenOrigen ? request.IdAlmacenOrigen : null,
            IdAlmacenDestino = motivo.RequiereAlmacenDestino ? request.IdAlmacenDestino : null,
            FechaProgramada = fechaProgramada,
            TipoDocumentoReferencia = request.TipoDocumentoReferencia,
            NumeroDocumentoReferencia = request.NumeroDocumentoReferencia,
            Observacion = request.Observacion?.Trim(),
            Detalles = CrearDetallesNormalizados(request.Detalles)
        };

        // una vez pasa ejecutara todo este bloque 
        await _transactions.ExecuteSerializableAsync(async _ =>
        {
            var errorReferencias = await _repository.ValidarReferenciasAsync(guia);
            if (errorReferencias != null)
                throw new NegocioException(errorReferencias);

            if (guia.IdTipoOperacionGuia == TipoOperacionGuiaIds.Salida)
                await ReemplazarCompromisoAsync(null, guia);
            // todo lo operado fue solo este metodo asi de extensa es la logica planteada

            await _repository.CrearAsync(guia);
            guia.NumeroGuia = $"{motivo.TipoOperacionGuia!.Codigo}-{guia.IdGuia:D6}";
            // si es traslado interno ingresas a ese bloque de codigo si no lo es no ingresas
            if (esTrasladoInterno)
            {
                var guiaEntrada = new Guia
                {
                    IdUsuarioRegistro = idUsuarioRegistro,
                    IdTipoOperacionGuia = TipoOperacionGuiaIds.Entrada,
                    IdMotivoGuia = motivo.IdMotivoGuia,
                    IdEstadoGuia = EstadoGuiasIds.Pendiente,
                    IdAlmacenOrigen = request.IdAlmacenOrigen,
                    IdAlmacenDestino = request.IdAlmacenDestino,
                    FechaProgramada = fechaProgramada,
                    TipoDocumentoReferencia = request.TipoDocumentoReferencia,
                    NumeroDocumentoReferencia = request.NumeroDocumentoReferencia,
                    Observacion = $"Recepción del traslado {guia.NumeroGuia}. {request.Observacion?.Trim()}".Trim(),
                    Detalles = CrearDetallesNormalizados(request.Detalles)
                };

                errorReferencias = await _repository.ValidarReferenciasAsync(guiaEntrada);
                if (errorReferencias != null)
                    throw new NegocioException(errorReferencias);
                // aqui es donde le asignas la otra guia de entrada a la guia de salida // falta colocarle el motivo tambien 
                await _repository.CrearAsync(guiaEntrada);
                guiaEntrada.NumeroGuia = $"ENT-{guiaEntrada.IdGuia:D6}";
                guiaEntrada.IdGuiaRelacionada = guia.IdGuia;
                guia.IdGuiaRelacionada = guiaEntrada.IdGuia;
                await _repository.ActualizarAsync(guiaEntrada);
                await _repository.ActualizarAsync(guia);
            }
            else
            {
                await _repository.ActualizarAsync(guia);
            }
        });

        var guiaCreada = await _repository.ObtenerPorIdAsync(guia.IdGuia)
            ?? throw new NegocioException("No se pudo recuperar la guía creada.");
        return new GuiaDto
        {
            IdUsuarioRegistro = guiaCreada.IdUsuarioRegistro,
            UsuarioNombre = NombreCompleto(guiaCreada.UsuarioRegistro),
            NombreOperador = guiaCreada.UsuarioOperador is null ? null : NombreCompleto(guiaCreada.UsuarioOperador),
            IdGuia = guiaCreada.IdGuia,
            NumeroGuia = guiaCreada.NumeroGuia,
            TipoOperacion = guiaCreada.TipoOperacion.Nombre,
            IdTipoOperacionGuia = guiaCreada.IdTipoOperacionGuia,
            IdMotivoGuia = guiaCreada.Motivo?.IdMotivoGuia,
            IdGuiaRelacionada = guiaCreada.IdGuiaRelacionada,
            Motivo = guiaCreada.Motivo?.NombreMotivo ?? string.Empty,
            Estado = guiaCreada.Estado.Nombre,
            IdProveedor = guiaCreada.IdProveedor,
            Proveedor = guiaCreada.Proveedor?.RazonSocial,
            IdCliente = guiaCreada.IdCliente,
            Cliente = guiaCreada.Cliente?.RazonSocial,
            IdAlmacenOrigen = guiaCreada.IdAlmacenOrigen,
            AlmacenOrigen = guiaCreada.AlmacenOrigen?.Nombre,
            IdAlmacenDestino = guiaCreada.IdAlmacenDestino,
            AlmacenDestino = guiaCreada.AlmacenDestino?.Nombre,
            FechaProgramada = guiaCreada.FechaProgramada,
            TipoDocumentoReferencia = guiaCreada.TipoDocumentoReferencia,
            NumeroDocumentoReferencia = guiaCreada.NumeroDocumentoReferencia,
            Observacion = guiaCreada.Observacion,
            Detalles = guiaCreada.Detalles.Select(detalle => new DetalleGuiaDto
            {
                IdProducto = detalle.IdProducto,
                Producto = detalle.Producto.Nombre,
                CodProducto = detalle.Producto.Codigo,
                Cantidad = detalle.Cantidad
            }).ToList()
        };
    }

    public async Task<bool> ActualizarAsync(int id, ActualizarGuiaDto request)
    {
        if (!ProyectoAW.Infrastructure.Data.DateTimeText.TryNormalize(request.FechaProgramada, out var fechaProgramada))
            throw new NegocioException("La fecha programada no tiene un formato válido.");
        var motivo = await ObtenerMotivoActivoAsync(request.IdMotivoGuia);
        ValidarOperacionSolicitada(request.IdTipoOperacion, motivo);
        ValidarDatosMotivo(
            motivo,
            request.IdProveedor,
            request.IdCliente,
            request.IdAlmacenOrigen,
            request.IdAlmacenDestino);

        var detallesNuevos = CrearDetallesNormalizados(request.Detalles);
        await _transactions.ExecuteSerializableAsync(async _ =>
        {
            var guia = await _repository.ObtenerPorIdAsync(id)
                ?? throw new NegocioException($"No se encontro la guia con id {id}.");

            if (guia.IdGuiaRelacionada.HasValue)
                throw new NegocioException("Las guías de un traslado interno están vinculadas y no se pueden editar por separado.");
            if (guia.IdEstadoGuia != EstadoGuiasIds.Pendiente)
                throw new NegocioException("Solo se pueden editar guías pendientes que ningún operador haya tomado.");

            var guiaPropuesta = new Guia
            {
                IdUsuarioRegistro = guia.IdUsuarioRegistro,
                IdTipoOperacionGuia = motivo.IdTipoOperacionGuia,
                IdProveedor = motivo.RequiereProveedor ? request.IdProveedor : null,
                IdCliente = motivo.RequiereCliente ? request.IdCliente : null,
                IdAlmacenOrigen = motivo.RequiereAlmacenOrigen ? request.IdAlmacenOrigen : null,
                IdAlmacenDestino = motivo.RequiereAlmacenDestino ? request.IdAlmacenDestino : null,
                Detalles = detallesNuevos
            };
            var errorReferencias = await _repository.ValidarReferenciasAsync(guiaPropuesta);
            if (errorReferencias != null)
                throw new NegocioException(errorReferencias);

            await ReemplazarCompromisoAsync(guia, guiaPropuesta);

            guia.IdTipoOperacionGuia = motivo.IdTipoOperacionGuia;
            guia.IdMotivoGuia = motivo.IdMotivoGuia;
            guia.NumeroGuia = $"{motivo.TipoOperacionGuia!.Codigo}-{guia.IdGuia:D6}";
            guia.IdProveedor = motivo.RequiereProveedor ? request.IdProveedor : null;
            guia.IdCliente = motivo.RequiereCliente ? request.IdCliente : null;
            guia.IdAlmacenOrigen = motivo.RequiereAlmacenOrigen ? request.IdAlmacenOrigen : null;
            guia.IdAlmacenDestino = motivo.RequiereAlmacenDestino ? request.IdAlmacenDestino : null;
            guia.FechaProgramada = fechaProgramada;
            guia.TipoDocumentoReferencia = request.TipoDocumentoReferencia;
            guia.NumeroDocumentoReferencia = request.NumeroDocumentoReferencia;
            guia.Observacion = request.Observacion?.Trim();
            guia.Detalles.Clear();
            foreach (var detalle in detallesNuevos)
            {
                guia.Detalles.Add(new DetalleGuia
                {
                    IdProducto = detalle.IdProducto,
                    Cantidad = detalle.Cantidad
                });
            }

            guia.IdUsuarioModificacion = _currentUser.IdUsuario;
            await _repository.ActualizarAsync(guia);
        });
        return true;
    }

    public async Task<bool> CancelarAsync(int id)
    {
        await _transactions.ExecuteSerializableAsync(async _ =>
        {
            var guia = await _repository.ObtenerPorIdAsync(id)
                ?? throw new NegocioException($"No se encontro la guia con id {id}.");

            if (guia.IdEstadoGuia != EstadoGuiasIds.Pendiente)
                throw new NegocioException("Solo se pueden cancelar guías pendientes.");

            if (guia.IdGuiaRelacionada.HasValue)
            {
                var relacionada = await _repository.ObtenerPorIdAsync(guia.IdGuiaRelacionada.Value)
                    ?? throw new NegocioException("No se encontró la guía relacionada al traslado.");
                if (relacionada.IdEstadoGuia != EstadoGuiasIds.Pendiente)
                    throw new NegocioException("No se puede cancelar el traslado porque una de sus guías ya fue iniciada o finalizada.");

                var guiaSalida = guia.IdTipoOperacionGuia == TipoOperacionGuiaIds.Salida
                    ? guia
                    : relacionada;
                await ReemplazarCompromisoAsync(guiaSalida, null);
                guia.IdEstadoGuia = EstadoGuiasIds.Cancelada;
                relacionada.IdEstadoGuia = EstadoGuiasIds.Cancelada;
                await _repository.ActualizarAsync(relacionada);
            }
            else
            {
                await ReemplazarCompromisoAsync(guia, null);
                guia.IdEstadoGuia = EstadoGuiasIds.Cancelada;
            }

            await _repository.ActualizarAsync(guia);
        });
        return true;
    }

    public async Task<ResumenGuiasDto> ObtenerResumenGuiasAsync()
    {
        var conteos = await _repository.ContarGuiasPorEstadoAsync();

        return new ResumenGuiasDto
        {
            Pendientes = conteos.GetValueOrDefault(EstadoGuiasIds.Pendiente),
            EnProceso = conteos.GetValueOrDefault(EstadoGuiasIds.EnProceso),
            Atendidas = conteos.GetValueOrDefault(EstadoGuiasIds.Atendida),
            Canceladas = conteos.GetValueOrDefault(EstadoGuiasIds.Cancelada),
            TotalEntradas = await _repository.ContarEntradasPendientesAsync(),
            TotalSalidas = await _repository.ContarSalidasPendientesAsync(),
            Total = conteos.Values.Sum()
        };

    }

    public async Task<ResumenOperadorDto> ObtenerMiResumenAsync()
    {
        await _validacionesGuia.ExigirOperadorAsync();

        var conteos = await _repository.ContarGuiasOperadorPorEstadoAsync(_currentUser.IdUsuario);

        return new ResumenOperadorDto
        {
            EnProceso = conteos.GetValueOrDefault(EstadoGuiasIds.EnProceso),
            Atendidas = conteos.GetValueOrDefault(EstadoGuiasIds.Atendida),
            Total = conteos.Values.Sum()
        };
    }

    public async Task<List<GuiaDto>> ListarGuiasEntradaPendienteAsync()
    {
        var guias = await _repository.ListarGuiaEntradaPendiente();
        return guias.Select(guia => new GuiaDto
        {
            IdUsuarioRegistro = guia.IdUsuarioRegistro,
            UsuarioNombre = NombreCompleto(guia.UsuarioRegistro),
            NombreOperador = guia.UsuarioOperador is null ? null : NombreCompleto(guia.UsuarioOperador),
            IdGuia = guia.IdGuia,
            NumeroGuia = guia.NumeroGuia,
            IdTipoOperacionGuia = guia.IdTipoOperacionGuia,
            TipoOperacion = guia.TipoOperacion.Nombre ?? string.Empty,
            IdMotivoGuia = guia.IdMotivoGuia,
            IdGuiaRelacionada = guia.IdGuiaRelacionada,
            Motivo = guia.Motivo?.NombreMotivo ?? string.Empty,
            Estado = guia.Estado.Nombre,
            IdProveedor = guia.IdProveedor,
            Proveedor = guia.Proveedor?.RazonSocial,
            IdCliente = guia.IdCliente,
            Cliente = guia.Cliente?.RazonSocial,
            IdAlmacenOrigen = guia.IdAlmacenOrigen,
            AlmacenOrigen = guia.AlmacenOrigen?.Nombre,
            IdAlmacenDestino = guia.IdAlmacenDestino,
            AlmacenDestino = guia.AlmacenDestino?.Nombre,
            FechaProgramada = guia.FechaProgramada,
            TipoDocumentoReferencia = guia.TipoDocumentoReferencia,
            NumeroDocumentoReferencia = guia.NumeroDocumentoReferencia,
            Observacion = guia.Observacion,
            Detalles = guia.Detalles.Select(detalle => new DetalleGuiaDto
            {
                IdProducto = detalle.IdProducto,
                Producto = detalle.Producto.Nombre,
                CodProducto = detalle.Producto.Codigo,
                Cantidad = detalle.Cantidad
            }).ToList()
        }).ToList();
    }

    public async Task<List<GuiaDto>> ListarGuiasSalidaPendienteAsync()
    {
        var guias = await _repository.ListarGuiaSalidaPendiente();
        return guias.Select(guia => new GuiaDto
        {
            IdUsuarioRegistro = guia.IdUsuarioRegistro,
            UsuarioNombre = NombreCompleto(guia.UsuarioRegistro),
            NombreOperador = guia.UsuarioOperador is null ? null : NombreCompleto(guia.UsuarioOperador),
            IdGuia = guia.IdGuia,
            NumeroGuia = guia.NumeroGuia,
            IdTipoOperacionGuia = guia.IdTipoOperacionGuia,
            TipoOperacion = guia.TipoOperacion.Nombre,
            IdMotivoGuia = guia.IdMotivoGuia,
            IdGuiaRelacionada = guia.IdGuiaRelacionada,
            Motivo = guia.Motivo?.NombreMotivo ?? string.Empty,
            Estado = guia.Estado.Nombre,
            IdProveedor = guia.IdProveedor,
            Proveedor = guia.Proveedor?.RazonSocial,
            IdCliente = guia.IdCliente,
            Cliente = guia.Cliente?.RazonSocial,
            IdAlmacenOrigen = guia.IdAlmacenOrigen,
            AlmacenOrigen = guia.AlmacenOrigen?.Nombre,
            IdAlmacenDestino = guia.IdAlmacenDestino,
            AlmacenDestino = guia.AlmacenDestino?.Nombre,
            FechaProgramada = guia.FechaProgramada,
            TipoDocumentoReferencia = guia.TipoDocumentoReferencia,
            NumeroDocumentoReferencia = guia.NumeroDocumentoReferencia,
            Observacion = guia.Observacion,
            Detalles = guia.Detalles.Select(detalle => new DetalleGuiaDto
            {
                IdProducto = detalle.IdProducto,
                Producto = detalle.Producto.Nombre,
                CodProducto = detalle.Producto.Codigo,
                Cantidad = detalle.Cantidad
            }).ToList()
        }).ToList();
    }

    //este endpoint trae las guias de entrada que fueron tomadas por el operador en sesion
    public async Task<List<GuiaDto>> ListarGuiasEntradaPorOperadorAsync()
    {
        var idOpera = _currentUser.IdUsuario;
        var guias = await _repository.ListarGuiasEntradaPorOperadorAsync(idOpera);

        return guias.Select(guia => new GuiaDto
        {
            IdUsuarioRegistro = guia.IdUsuarioRegistro,
            UsuarioNombre = NombreCompleto(guia.UsuarioRegistro),
            NombreOperador = guia.UsuarioOperador is null ? null : NombreCompleto(guia.UsuarioOperador),
            IdGuia = guia.IdGuia,
            NumeroGuia = guia.NumeroGuia,
            IdTipoOperacionGuia = guia.IdTipoOperacionGuia,
            TipoOperacion = guia.TipoOperacion.Nombre,
            IdMotivoGuia = guia.IdMotivoGuia,
            IdGuiaRelacionada = guia.IdGuiaRelacionada,
            Motivo = guia.Motivo?.NombreMotivo ?? string.Empty,
            Estado = guia.Estado.Nombre,
            IdProveedor = guia.IdProveedor,
            Proveedor = guia.Proveedor?.RazonSocial,
            IdCliente = guia.IdCliente,
            Cliente = guia.Cliente?.RazonSocial,
            IdAlmacenOrigen = guia.IdAlmacenOrigen,
            AlmacenOrigen = guia.AlmacenOrigen?.Nombre,
            IdAlmacenDestino = guia.IdAlmacenDestino,
            AlmacenDestino = guia.AlmacenDestino?.Nombre,
            FechaProgramada = guia.FechaProgramada,
            TipoDocumentoReferencia = guia.TipoDocumentoReferencia,
            NumeroDocumentoReferencia = guia.NumeroDocumentoReferencia,
            Observacion = guia.Observacion,
            Detalles = guia.Detalles.Select(detalle => new DetalleGuiaDto
            {
                IdProducto = detalle.IdProducto,
                Producto = detalle.Producto.Nombre,
                CodProducto = detalle.Producto.Codigo,
                Cantidad = detalle.Cantidad
            }).ToList()
        }).ToList();
    }
        
    public async Task<List<GuiaDto>> ListarGuiasSalidaPorOperadorAsync()
    {
        var idOpera = _currentUser.IdUsuario;
        var guias = await _repository.ListarGuiasSalidaPorOperadorAsync(idOpera);
        
        return guias.Select(guia => new GuiaDto
            {
                IdUsuarioRegistro = guia.IdUsuarioRegistro,
                UsuarioNombre = NombreCompleto(guia.UsuarioRegistro),
                NombreOperador = guia.UsuarioOperador is null ? null : NombreCompleto(guia.UsuarioOperador),
                IdGuia = guia.IdGuia,
                NumeroGuia = guia.NumeroGuia,
                IdTipoOperacionGuia = guia.IdTipoOperacionGuia,
                TipoOperacion = guia.TipoOperacion.Nombre,
                IdMotivoGuia = guia.IdMotivoGuia,
                IdGuiaRelacionada = guia.IdGuiaRelacionada,
                Motivo = guia.Motivo?.NombreMotivo ?? string.Empty,
                Estado = guia.Estado.Nombre,
                IdProveedor = guia.IdProveedor,
                Proveedor = guia.Proveedor?.RazonSocial,
                IdCliente = guia.IdCliente,
                Cliente = guia.Cliente?.RazonSocial,
                IdAlmacenOrigen = guia.IdAlmacenOrigen,
                AlmacenOrigen = guia.AlmacenOrigen?.Nombre,
                IdAlmacenDestino = guia.IdAlmacenDestino,
                AlmacenDestino = guia.AlmacenDestino?.Nombre,
                FechaProgramada = guia.FechaProgramada,
                TipoDocumentoReferencia = guia.TipoDocumentoReferencia,
                NumeroDocumentoReferencia = guia.NumeroDocumentoReferencia,
                Observacion = guia.Observacion,
                Detalles = guia.Detalles.Select(detalle => new DetalleGuiaDto
                {
                    IdProducto = detalle.IdProducto,
                    Producto = detalle.Producto.Nombre,
                    CodProducto = detalle.Producto.Codigo,
                    Cantidad = detalle.Cantidad
                }).ToList()
            }).ToList();
    }

    public async Task<List<GuiaDto>> ListarGuiasEnProcesoPorOperadorAsync()
    {
        var idOperador = _currentUser.IdUsuario;
        var guias = await _repository.ListarGuiasEnProcesoPorOperadorAsync(idOperador);

            return guias.Select(guia => new GuiaDto
            {
                IdUsuarioRegistro = guia.IdUsuarioRegistro,
                UsuarioNombre = NombreCompleto(guia.UsuarioRegistro),
                NombreOperador = guia.UsuarioOperador is null ? null : NombreCompleto(guia.UsuarioOperador),
                IdGuia = guia.IdGuia,
                NumeroGuia = guia.NumeroGuia,
                IdTipoOperacionGuia = guia.IdTipoOperacionGuia,
                TipoOperacion = guia.TipoOperacion.Nombre,
                IdMotivoGuia = guia.IdMotivoGuia,
                IdGuiaRelacionada = guia.IdGuiaRelacionada,
                Motivo = guia.Motivo?.NombreMotivo ?? string.Empty,
                Estado = guia.Estado.Nombre,
                IdProveedor = guia.IdProveedor,
                Proveedor = guia.Proveedor?.RazonSocial,
                IdCliente = guia.IdCliente,
                Cliente = guia.Cliente?.RazonSocial,
                IdAlmacenOrigen = guia.IdAlmacenOrigen,
                AlmacenOrigen = guia.AlmacenOrigen?.Nombre,
                IdAlmacenDestino = guia.IdAlmacenDestino,
                AlmacenDestino = guia.AlmacenDestino?.Nombre,
                FechaProgramada = guia.FechaProgramada,
                TipoDocumentoReferencia = guia.TipoDocumentoReferencia,
                NumeroDocumentoReferencia = guia.NumeroDocumentoReferencia,
                Observacion = guia.Observacion,
                Detalles = guia.Detalles.Select(detalle => new DetalleGuiaDto
                {
                    IdProducto = detalle.IdProducto,
                    Producto = detalle.Producto.Nombre,
                    CodProducto = detalle.Producto.Codigo,
                    Cantidad = detalle.Cantidad
                }).ToList()
            }).ToList();
    }

    public async Task<List<GuiaDto>> ListarGuiasFinalizadasPorOperadorAsync()
    {
        var idOperador = _currentUser.IdUsuario;
        var guias = await _repository.ListarGuiasFinalizadasPorOperadorAsync(idOperador);
            return guias.Select(guia => new GuiaDto
            {
                IdUsuarioRegistro = guia.IdUsuarioRegistro,
                UsuarioNombre = NombreCompleto(guia.UsuarioRegistro),
                NombreOperador = guia.UsuarioOperador is null ? null : NombreCompleto(guia.UsuarioOperador),
                IdGuia = guia.IdGuia,
                NumeroGuia = guia.NumeroGuia,
                IdTipoOperacionGuia = guia.IdTipoOperacionGuia,
                TipoOperacion = guia.TipoOperacion.Nombre,
                IdMotivoGuia = guia.IdMotivoGuia,
                IdGuiaRelacionada = guia.IdGuiaRelacionada,
                Motivo = guia.Motivo?.NombreMotivo ?? string.Empty,
                Estado = guia.Estado.Nombre,
                IdProveedor = guia.IdProveedor,
                Proveedor = guia.Proveedor?.RazonSocial,
                IdCliente = guia.IdCliente,
                Cliente = guia.Cliente?.RazonSocial,
                IdAlmacenOrigen = guia.IdAlmacenOrigen,
                AlmacenOrigen = guia.AlmacenOrigen?.Nombre,
                IdAlmacenDestino = guia.IdAlmacenDestino,
                AlmacenDestino = guia.AlmacenDestino?.Nombre,
                FechaProgramada = guia.FechaProgramada,
                TipoDocumentoReferencia = guia.TipoDocumentoReferencia,
                NumeroDocumentoReferencia = guia.NumeroDocumentoReferencia,
                Observacion = guia.Observacion,
                Detalles = guia.Detalles.Select(detalle => new DetalleGuiaDto
                {
                    IdProducto = detalle.IdProducto,
                    Producto = detalle.Producto.Nombre,
                    CodProducto = detalle.Producto.Codigo,
                    Cantidad = detalle.Cantidad
                }).ToList()
            }).ToList();
    }

    //
    public async Task<ContinuacionSalidaDatos> ObtenerContinuacionSalidaAsync(int idGuia)
    {
        await _validacionesGuia.ExigirOperadorAsync();
        var idOperador = _currentUser.IdUsuario;
        var guia = await _repository.ObtenerGuiaSalida(idGuia);
        if (guia is null || guia.IdUsuarioOperador != idOperador)
            throw new NegocioException("La guía de salida no está asignada a este operador o no está disponible.");

        return await _repository.ObtenerContinuacionSalidaAsync(idGuia, idOperador);
    }

    public async Task<ContinuacionGuiaDatos> ObtenerContinuacionGuiaAsync(int idGuia)
    {
        await _validacionesGuia.ExigirOperadorAsync();
        var idOperador = _currentUser.IdUsuario;
        return await _repository.ObtenerContinuacionGuiaAsync(idGuia, idOperador);
    }

    public async Task<List<GuiaDto>> ListarUltimas10GuiasExcedidas()
    {
        var guias = await _repository.ListarLasUltimas10GuiasPasadas();
        return guias.Select(guia => new GuiaDto
        {
            IdUsuarioRegistro = guia.IdUsuarioRegistro,
            UsuarioNombre = NombreCompleto(guia.UsuarioRegistro),
            NombreOperador = guia.UsuarioOperador is null ? null : NombreCompleto(guia.UsuarioOperador),
            IdGuia = guia.IdGuia,
            NumeroGuia = guia.NumeroGuia,
            IdTipoOperacionGuia = guia.IdTipoOperacionGuia,
            TipoOperacion = guia.TipoOperacion.Nombre,
            IdMotivoGuia = guia.IdMotivoGuia,
            IdGuiaRelacionada = guia.IdGuiaRelacionada,
            Motivo = guia.Motivo?.NombreMotivo ?? string.Empty,
            Estado = guia.Estado.Nombre,
            IdProveedor = guia.IdProveedor,
            Proveedor = guia.Proveedor?.RazonSocial,
            IdCliente = guia.IdCliente,
            Cliente = guia.Cliente?.RazonSocial,
            IdAlmacenOrigen = guia.IdAlmacenOrigen,
            AlmacenOrigen = guia.AlmacenOrigen?.Nombre,
            IdAlmacenDestino = guia.IdAlmacenDestino,
            AlmacenDestino = guia.AlmacenDestino?.Nombre,
            FechaProgramada = guia.FechaProgramada,
            TipoDocumentoReferencia = guia.TipoDocumentoReferencia,
            NumeroDocumentoReferencia = guia.NumeroDocumentoReferencia,
            Observacion = guia.Observacion,
            Detalles = guia.Detalles.Select(detalle => new DetalleGuiaDto
            {
                IdProducto = detalle.IdProducto,
                Producto = detalle.Producto.Nombre,
                CodProducto = detalle.Producto.Codigo,
                Cantidad = detalle.Cantidad
            }).ToList()
        }).ToList();
    }

    public async Task<bool> ValidarUbicacionSalidaAsync(int idGuia, string codigoUbicacion)
    {
        if (string.IsNullOrWhiteSpace(codigoUbicacion))
            throw new NegocioException("Debe ingresar o escanear un codigo de ubicacion");

        var guia = await _repository.ObtenerGuiaSalida(idGuia)
            ?? throw new NegocioException("No se encontro la guia de Salida");
        if (!guia.IdAlmacenOrigen.HasValue)
            return false;

        foreach (var idProducto in guia.Detalles.Select(detalle => detalle.IdProducto).Distinct())
        {
            var stocks = await _stockRepository.ObtenerStockUbicacionAlmacenAsync(guia.IdAlmacenOrigen.Value, idProducto);
            if (stocks.Any(stock => stock.CantidadActual > 0 && stock.Ubicacion?.Activo == true
                && string.Equals(stock.Ubicacion.Codigo?.Trim(), codigoUbicacion.Trim(), StringComparison.OrdinalIgnoreCase)))
                return true;
        }
        return false;
    }

  

    #region Metodos de validacion


    private async Task ReemplazarCompromisoAsync(Guia? guiaAnterior, Guia? guiaNuevo)
    {
        // por como vemos cuando se crea una guia de salida se esta pasando guiaAnterior como null sin embargo cuando se edita una guia esta si devuelve su estdo actual de guiaAnterior
        var anterior = ObtenerCantidadesComprometidas(guiaAnterior);
        var nuevo = ObtenerCantidadesComprometidas(guiaNuevo);
        // 
        var claves = anterior.Keys.Concat(nuevo.Keys) // junta las claves de ambos diccionarios 
            .Distinct() // quita repetidas
            .OrderBy(clave => clave.IdAlmacen) // ordena por almacen
            .ThenBy(clave => clave.IdProducto)// despues por producto
            .ToList(); // lista p 
        // pasa id almacen y idproducto
        foreach (var clave in claves)
        {
            var cantidadAnterior = anterior.GetValueOrDefault(clave); // obteniendo diccionario con clave 
            var cantidadNueva = nuevo.GetValueOrDefault(clave); // Obteniendo diccionario con clave                 // el metodo de abajo obtienes el stock almacen por el id almacen e idproducto
            var stock = (await _stockRepository.ObtenerStockAlmacenAsync(clave.IdAlmacen, clave.IdProducto))
                .FirstOrDefault();

            if (stock is null)
            {
                if (cantidadAnterior > 0 || cantidadNueva > 0)
                    throw new NegocioException($"El saldo del producto {clave.IdProducto} no está registrado en el almacén {clave.IdAlmacen}.");
                continue;
            }

            if (stock.StockDisponible != stock.StockActual - stock.StockComprometido)
                throw new NegocioException($"El saldo del producto {clave.IdProducto} en el almacén {clave.IdAlmacen} está inconsistente.");
            if (stock.StockComprometido < cantidadAnterior)
                throw new NegocioException($"El compromiso del producto {clave.IdProducto} en el almacén {clave.IdAlmacen} no coincide con la guía.");

            // validaciones para editar
            var comprometidoSinGuia = stock.StockComprometido - cantidadAnterior;
            var disponibleParaNuevaGuia = checked(stock.StockDisponible + cantidadAnterior);
            if (cantidadNueva > disponibleParaNuevaGuia)
                throw new NegocioException(
                    $"Stock insuficiente para el producto {clave.IdProducto} en el almacén {clave.IdAlmacen}. " +
                    $"Disponible: {disponibleParaNuevaGuia}; solicitado: {cantidadNueva}.");

            stock.StockComprometido = checked(comprometidoSinGuia + cantidadNueva);
            stock.StockDisponible = checked(stock.StockActual - stock.StockComprometido);
            stock.FechaUltimoRegitro = DateTimeText.From(DateTime.Now);
            await _stockRepository.ActualizarSaldoAlmacenAsync(stock);
            // es un metodo normal solo actualiza el saldo del almacen sin mas 
        }
    }

    private static Dictionary<(int IdAlmacen, int IdProducto), int> ObtenerCantidadesComprometidas(Guia? guia)
    {
        // En caso se entra primero con el idAnterior y como es una guia de salida que recien se esta creando esta misma llega null asi que solo sale de la operacion
        // En caso opuesto si es la operacion de actualizar se hace llegar el idAnterior satisfactoriamente empezando con su comparacion entre ambos , el viejo y el nuevo 
        var cantidades = new Dictionary<(int IdAlmacen, int IdProducto), int>();
        if (guia is null || guia.IdTipoOperacionGuia != TipoOperacionGuiaIds.Salida)
            return cantidades;
        if (guia.IdAlmacenOrigen is not int idAlmacen)
            throw new NegocioException("La guía de salida no tiene almacén de origen para comprometer el stock.");

        // con foreach se hace un recorrido por todo guia.Detalles para obtener la cantidad yle id de producto 
        foreach (var detalle in guia.Detalles)
        {
            var cantidad = ConvertirCantidad(detalle.Cantidad);
            var clave = (idAlmacen, detalle.IdProducto);
            cantidades[clave] = checked(cantidades.GetValueOrDefault(clave) + cantidad);
        }
        return cantidades;
    }

    private static List<DetalleGuia> CrearDetallesNormalizados(IEnumerable<CrearDetalleGuiaDto> detalles)
    {
        var lista = detalles.ToList();
        if (lista.Count == 0)
            throw new NegocioException("Agrega al menos un producto a la guía.");
        if (lista.Any(detalle => detalle.IdProducto <= 0 || detalle.Cantidad <= 0 ||
                                 detalle.Cantidad != decimal.Truncate(detalle.Cantidad) ||
                                 detalle.Cantidad > int.MaxValue))
            throw new NegocioException("Los productos y cantidades deben ser válidos; el stock solo admite unidades enteras positivas.");

        var normalizados = lista.GroupBy(detalle => detalle.IdProducto)
            .Select(grupo => new
            {
                IdProducto = grupo.Key,
                Cantidad = grupo.Sum(detalle => detalle.Cantidad)
            })
            .ToList();
        if (normalizados.Any(detalle => detalle.Cantidad > int.MaxValue))
            throw new NegocioException("La cantidad total de un producto supera el máximo permitido para el stock.");

        return normalizados.Select(detalle => new DetalleGuia
        {
            IdProducto = detalle.IdProducto,
            Cantidad = detalle.Cantidad
        }).ToList();
    }

    // entramos aqui en pleno proceso para obtener la cantidad que se le solicito mediante la guia para retornar el visto bueno si se cumplen las condiciones
    // y retornar la cantidad enviada como tipo de dato int
    private static int ConvertirCantidad(decimal cantidad)
    {
        if (cantidad <= 0 || cantidad != decimal.Truncate(cantidad) || cantidad > int.MaxValue)
            throw new NegocioException("Las cantidades comprometidas deben ser unidades enteras positivas.");
        return checked((int)cantidad);
    }

    private async Task<MotivoGuia> ObtenerMotivoActivoAsync(int id)
    {
        var motivo = await _motivoRepository.ObtenerAsync(id);

        if (motivo == null || !motivo.Activo)
            throw new NegocioException("El motivo seleccionado no existe o esta inactivo.");

        return motivo;
    }

    private static void ValidarOperacionSolicitada(int? idTipoOperacion, MotivoGuia motivo)
    {
        if (idTipoOperacion.HasValue && idTipoOperacion.Value != motivo.IdTipoOperacionGuia)
            throw new NegocioException("El motivo seleccionado no corresponde al tipo de operación indicado.");
    }

    private void ValidarDatosMotivo(
        MotivoGuia motivo,
        int? idProveedor,
        int? idCliente,
        int? idAlmacenOrigen,
        int? idAlmacenDestino)
    {
        if (motivo.RequiereProveedor && (!idProveedor.HasValue || idProveedor <= 0))
            throw new NegocioException("El motivo seleccionado requiere un proveedor.");

        if (motivo.RequiereCliente && (!idCliente.HasValue || idCliente <= 0))
            throw new NegocioException("El motivo seleccionado requiere un cliente.");

        if (motivo.RequiereAlmacenOrigen && (!idAlmacenOrigen.HasValue || idAlmacenOrigen <= 0))
            throw new NegocioException("El motivo seleccionado requiere un almacen de origen.");

        if (motivo.RequiereAlmacenDestino && (!idAlmacenDestino.HasValue || idAlmacenDestino <= 0))
            throw new NegocioException("El motivo seleccionado requiere un almacen de destino.");
    }

    private static void ValidarMotivoTraslado(
        MotivoGuia motivo,
        int? idProveedor,
        int? idCliente,
        int? idAlmacenOrigen,
        int? idAlmacenDestino)
    {
        if (motivo.IdTipoOperacionGuia != TipoOperacionGuiaIds.Salida)
            throw new NegocioException("El motivo de traslado interno debe usar la operación Salida.");

        if (motivo.RequiereProveedor || motivo.RequiereCliente || idProveedor.HasValue || idCliente.HasValue)
            throw new NegocioException("El traslado interno no debe usar proveedor ni cliente.");

        if (!motivo.RequiereAlmacenOrigen || !motivo.RequiereAlmacenDestino ||
            !idAlmacenOrigen.HasValue || !idAlmacenDestino.HasValue)
            throw new NegocioException("El traslado interno requiere almacén de origen y almacén de destino.");

        if (idAlmacenOrigen == idAlmacenDestino)
            throw new NegocioException("El almacén de origen y destino del traslado deben ser diferentes.");
    }

    private static string NombreCompleto(Usuario? usuario) =>
        usuario is null ? string.Empty : $"{usuario.Nombre} {usuario.Apellido}".Trim();









    #endregion
  
}
