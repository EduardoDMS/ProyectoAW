using ProyectoAW.Infraestructure.RP;
using ProyectoAW.Infrastructure.Data;
using ProyectoAW.Modules.Guias.DTOs.Responses;
using ProyectoAW.Modules.Guias.Entities;
using ProyectoAW.Modules.Guias.Repositories;
using ProyectoAW.Modules.Maestros.Estados.Entities;
using ProyectoAW.Modules.Maestros.Operaciones.Entities;
using ProyectoAW.Modules.Seguridad.Usuarios.Entitites;
using ProyectoAW.Modules.Stocks.Dtos.Request;
using ProyectoAW.Modules.Stocks.Dtos.Response;
using ProyectoAW.Modules.Stocks.Entities;
using ProyectoAW.Modules.Stocks.Repositories;
using ProyectoAW.Modules.Stocks.Validacion;
using ProyectoAW.Modules.Seguridad.Security_Session.Permisos.HttpAuth;

namespace ProyectoAW.Modules.Stocks.Services
{
    public class MovimientoStockService : IMovimientoStockService
    {
        private readonly ValidacionesGuia _validacionesGuia;
        private readonly ValidacionesUbicacion _validacionesUbicacion;
        private readonly ValidacionesStock _validacionesStock;
        private readonly ILecturaGuiaRepository _repository;
        private readonly IGuiaRepository _guiaRepository;
        private readonly IMovimientoStockRepository _movimientoStockRepo;
        private readonly ITransactionManager _transactions;
        private readonly ICurrentUserService _currentUser;

        public MovimientoStockService(ValidacionesGuia validacionesGuia,
                                      ValidacionesUbicacion validacionesUbicacion,
                                      ValidacionesStock validacionesStock,
                                      IMovimientoStockRepository movimientoStockRepository,
                                      ITransactionManager transactions,
                                      ICurrentUserService currentUser,
                                      ILecturaGuiaRepository repository,
                                      IGuiaRepository guiaRepository)
        {
            _validacionesGuia = validacionesGuia;
            _validacionesUbicacion = validacionesUbicacion;
            _validacionesStock = validacionesStock;
            _movimientoStockRepo = movimientoStockRepository;
            _repository = repository;
            _guiaRepository = guiaRepository;
            _transactions = transactions;
            _currentUser = currentUser;
        }

        public async Task<bool> EliminarLecturaAsync(int idGuia, long idLecturaGuia)
        {
            await _validacionesGuia.ExigirOperadorAsync();

            var eliminada = false;

            // La guía, la lectura y su eliminación se procesan juntas para evitar cambios
            // si la guía deja de estar asignada o cambia de estado durante la operación.
            await _transactions.ExecuteSerializableAsync(async _ =>
            {
                var guia = await _validacionesGuia.ObtenerGuiaAsync(idGuia);
                ValidacionesGuia.ValidarGuiaEnProceso(guia, _currentUser.IdUsuario);
                await _validacionesGuia.ValidarOrdenTrasladoAsync(guia);

                var lectura = await _repository.ObtenerLecturaGuiaAsync(
                    idGuia, idLecturaGuia, _currentUser.IdUsuario);
                if (lectura is null)
                    return;

                _repository.EliminarLectura(lectura);
                await _repository.GuardarCambiosAsync();
                eliminada = true;
            });

            return eliminada;
        }

        public async Task FinalizarLecturaAsync(int idGuia)
        {
            await _validacionesGuia.ExigirOperadorAsync();
            await _transactions.ExecuteSerializableAsync(_ => FinalizarLecturaEnTransaccionAsync(idGuia));
        }

        public async Task<IReadOnlyList<MovimientoStockDto>> ListarAsync(int? idGuia, int? idAlmacen, int? idOperacion)
        {
            var movimientos = await _movimientoStockRepo.ListarMovimientosStockAsync(idGuia, idAlmacen, idOperacion);
            return movimientos.Select(movimiento => new MovimientoStockDto
            {
                IdMovimientoStock = movimiento.IdMovimientoStock,
                IdProducto = movimiento.IdProducto,
                IdAlmacen = movimiento.IdAlmacen,
                IdTipoOperacion = movimiento.IdTipoOperacion,
                Cantidad = movimiento.Cantidad,
                FchMovimiento = movimiento.FchMovimiento,
                IdGuia = movimiento.IdGuia,
                Observacion = movimiento.Observacion,
                CantidadDiferenciada = movimiento.CantidadDiferenciada,
                IdUbicacionOrigen = movimiento.IdUbicacionOrigen,
                IdUbicacionDestino = movimiento.IdUbicacionDestino,
                NumeroGuia = movimiento.Guia?.NumeroGuia ?? string.Empty,
                MotivoGuia = movimiento.Guia?.Motivo?.NombreMotivo ?? "—",
                Operacion = movimiento.OperacionGuias?.Nombre ?? string.Empty,
                CodigoProducto = movimiento.Producto?.Codigo ?? string.Empty,
                Producto = movimiento.Producto?.Nombre ?? string.Empty,
                Origen = NombreOrigen(movimiento),
                Destino = NombreDestino(movimiento),
                CantidadEsperada = movimiento.Guia?.Detalles
                    .FirstOrDefault(detalle => detalle.IdProducto == movimiento.IdProducto)?.Cantidad ?? 0,
                IdUsuarioOperador = movimiento.IdUsuarioOperador,
                Operador = NombreOperador(movimiento.Usuario),
                UbicacionOrigen = movimiento.UbicacionOrigen?.Codigo ?? string.Empty,
                UbicacionDestino = movimiento.UbicacionDestino?.Codigo ?? string.Empty
            }).ToList();
        }

        public async Task<IReadOnlyList<GuiaOperadorDto>> ListarGuiasOperadorAsync(int? idEstadoGuia)
        {
            await _validacionesGuia.ExigirOperadorAsync();

            var guia = await _repository.ListarGuiasParaOperadorAsync(_currentUser.IdUsuario, idEstadoGuia);
            var despachos = await Task.WhenAll(guia.Where(x => x.IdTipoOperacionGuia == TipoOperacionGuiaIds.Salida && x.IdAlmacenOrigen.HasValue)
                .Select(async x => (x.IdGuia, Tiene: await _repository.TieneUbicacionesDeDespacho(x.IdAlmacenOrigen!.Value))));
            var tieneDespachos = despachos.ToDictionary(x => x.IdGuia, x => x.Tiene);
            return guia.Select(item =>
            {
                var requiereProveedor = item.Motivo?.RequiereProveedor ??
                    item.IdTipoOperacionGuia == TipoOperacionGuiaIds.Entrada;
                var requiereCliente = item.Motivo?.RequiereCliente ??
                    item.IdTipoOperacionGuia == TipoOperacionGuiaIds.Salida;
                var requiereAlmacenOrigen = item.Motivo?.RequiereAlmacenOrigen ??
                    item.IdTipoOperacionGuia == TipoOperacionGuiaIds.Salida;
                var requiereAlmacenDestino = item.Motivo?.RequiereAlmacenDestino ??
                    item.IdTipoOperacionGuia == TipoOperacionGuiaIds.Entrada;

                return new GuiaOperadorDto
                {
                    IdGuia = item.IdGuia,
                    NumeroGuia = item.NumeroGuia,
                    IdTipoOperacionGuia = item.IdTipoOperacionGuia,
                    IdMotivoGuia = item.IdMotivoGuia,
                    IdTipoComportamiento = item.Motivo?.IdTipoComportamiento,
                    NombreMotivo = item.Motivo?.NombreMotivo,
                    RequiereProveedor = requiereProveedor,
                    RequiereCliente = requiereCliente,
                    RequiereAlmacenOrigen = requiereAlmacenOrigen,
                    RequiereAlmacenDestino = requiereAlmacenDestino,
                    TieneUbicacionesDespacho = tieneDespachos.GetValueOrDefault(item.IdGuia),
                    TipoTercero = requiereProveedor ? "Proveedor" : requiereCliente ? "Cliente" : null,
                    NombreTercero = requiereProveedor
                        ? item.Proveedor?.RazonSocial
                        : requiereCliente ? item.Cliente?.RazonSocial : null,
                    NombreAlmacenOrigen = item.AlmacenOrigen is null
                        ? null
                        : string.Join(" · ", new[] { item.AlmacenOrigen.Codigo, item.AlmacenOrigen.Nombre }
                            .Where(valor => !string.IsNullOrWhiteSpace(valor))),
                    NombreAlmacenDestino = item.AlmacenDestino is null
                        ? null
                        : string.Join(" · ", new[] { item.AlmacenDestino.Codigo, item.AlmacenDestino.Nombre }
                            .Where(valor => !string.IsNullOrWhiteSpace(valor))),
                    IdGuiaRelacionada = item.IdGuiaRelacionada,
                    NumeroGuiaRelacionada = item.GuiaRelacionada?.NumeroGuia,
                    IdEstadoGuia = item.IdEstadoGuia,
                    IdProveedor = item.IdProveedor,
                    IdCliente = item.IdCliente,
                    IdAlmacenOrigen = item.IdAlmacenOrigen,
                    IdAlmacenDestino = item.IdAlmacenDestino,
                    FechaProgramada = item.FechaProgramada,
                    FechaRegistro = item.FechaRegistro,
                    FechaActualizada = item.FechaActualizada,
                    TipoDocumentoReferencia = item.TipoDocumentoReferencia,
                    NumeroDocumentoReferencia = item.NumeroDocumentoReferencia,
                    Observacion = item.Observacion,
                    Detalles = item.Detalles.Select(detalle => new DetalleGuiaResponse
                    {
                        IdGuiaDetalle = detalle.IdDetalleGuia,
                        IdProducto = detalle.IdProducto,
                        CantidadEsperada = detalle.Cantidad,
                        CodProducto = detalle.Producto.Codigo
                    }).ToList()
                };
            }).ToList();
            
        }

        public async Task<GuiaOperadorDto> ObtenerMiGuiaAsync(int idGuia)
        {
            await _validacionesGuia.ExigirOperadorAsync();
            var guia = await _repository.ObtenerGuiaOperadorAsync(idGuia, _currentUser.IdUsuario)
                 ?? throw new NegocioException("La guia no existe en tus guias en proceso o en tus guias terminadas. . .");

            ValidacionesGuia.ExigirOperacionesOperador(guia.IdTipoOperacionGuia);
            var requiereProveedor = guia.Motivo?.RequiereProveedor ??
                guia.IdTipoOperacionGuia == TipoOperacionGuiaIds.Entrada;
            var requiereCliente = guia.Motivo?.RequiereCliente ??
                guia.IdTipoOperacionGuia == TipoOperacionGuiaIds.Salida;
            var requiereAlmacenOrigen = guia.Motivo?.RequiereAlmacenOrigen ??
                guia.IdTipoOperacionGuia == TipoOperacionGuiaIds.Salida;
            var requiereAlmacenDestino = guia.Motivo?.RequiereAlmacenDestino ??
                guia.IdTipoOperacionGuia == TipoOperacionGuiaIds.Entrada;

            return new GuiaOperadorDto
            {
                IdGuia = guia.IdGuia,
                NumeroGuia = guia.NumeroGuia,
                IdTipoOperacionGuia = guia.IdTipoOperacionGuia,
                IdMotivoGuia = guia.IdMotivoGuia,
                IdTipoComportamiento = guia.Motivo?.IdTipoComportamiento,
                NombreMotivo = guia.Motivo?.NombreMotivo,
                RequiereProveedor = requiereProveedor,
                RequiereCliente = requiereCliente,
                RequiereAlmacenOrigen = requiereAlmacenOrigen,
                RequiereAlmacenDestino = requiereAlmacenDestino,
                TieneUbicacionesDespacho = guia.IdTipoOperacionGuia == TipoOperacionGuiaIds.Salida && guia.IdAlmacenOrigen.HasValue &&
                    await _repository.TieneUbicacionesDeDespacho(guia.IdAlmacenOrigen.Value),
                TipoTercero = requiereProveedor ? "Proveedor" : requiereCliente ? "Cliente" : null,
                NombreTercero = requiereProveedor
                    ? guia.Proveedor?.RazonSocial
                    : requiereCliente ? guia.Cliente?.RazonSocial : null,
                NombreAlmacenOrigen = guia.AlmacenOrigen is null
                    ? null
                    : string.Join(" · ", new[] { guia.AlmacenOrigen.Codigo, guia.AlmacenOrigen.Nombre }
                        .Where(valor => !string.IsNullOrWhiteSpace(valor))),
                NombreAlmacenDestino = guia.AlmacenDestino is null
                    ? null
                    : string.Join(" · ", new[] { guia.AlmacenDestino.Codigo, guia.AlmacenDestino.Nombre }
                        .Where(valor => !string.IsNullOrWhiteSpace(valor))),
                IdGuiaRelacionada = guia.IdGuiaRelacionada,
                NumeroGuiaRelacionada = guia.GuiaRelacionada?.NumeroGuia,
                IdEstadoGuia = guia.IdEstadoGuia,
                IdProveedor = guia.IdProveedor,
                IdCliente = guia.IdCliente,
                IdAlmacenOrigen = guia.IdAlmacenOrigen,
                IdAlmacenDestino = guia.IdAlmacenDestino,
                FechaProgramada = guia.FechaProgramada,
                FechaRegistro = guia.FechaRegistro,
                FechaActualizada = guia.FechaActualizada,
                TipoDocumentoReferencia = guia.TipoDocumentoReferencia,
                NumeroDocumentoReferencia = guia.NumeroDocumentoReferencia,
                Observacion = guia.Observacion,
                Detalles = guia.Detalles.Select(detalle => new DetalleGuiaResponse
                {
                    IdGuiaDetalle = detalle.IdDetalleGuia,
                    IdProducto = detalle.IdProducto,
                    CodProducto = detalle.Producto.Codigo,
                    CantidadEsperada = detalle.Cantidad
                }).ToList()
            };
        }

        public async Task<ProductoRecepcionDto> BuscarProductoRecepcionAsync(int idGuia, string codigo)
        {
            var guia = await ObtenerGuiaEntradaAsignadaAsync(idGuia);
            if (string.IsNullOrWhiteSpace(codigo))
                throw new NegocioException("Ingresa el código del producto.");
            var producto = await _repository.ObtenerProductoPorCodigoAsync(codigo);
            if (producto is null || !producto.Activo)
                throw new NegocioException("No se encontró un producto activo con ese código.");

            var detalle = guia.Detalles.FirstOrDefault(item => item.IdProducto == producto.IdProducto);
            return new ProductoRecepcionDto
            {
                IdProducto = producto.IdProducto,
                Codigo = producto.Codigo,
                Nombre = producto.Nombre,
                EsProductoExtra = detalle is null,
                CantidadEsperada = detalle?.Cantidad,
                CodigoUnidadMedida = producto.UnidadMedida?.Codigo ?? string.Empty

            };
        }

        public async Task<ProductoRecepcionDto> BuscarProductoGuiaAsync(int idGuia, string codigo)
        {
            await _validacionesGuia.ExigirOperadorAsync();
            var guia = await _validacionesGuia.ObtenerGuiaAsync(idGuia);
            if (guia.IdTipoOperacionGuia == TipoOperacionGuiaIds.Entrada)
                return await BuscarProductoRecepcionAsync(idGuia, codigo);
            
            ValidacionesGuia.ValidarGuiaEnProceso(guia, _currentUser.IdUsuario);
            
            await _validacionesGuia.ValidarOrdenTrasladoAsync(guia);
            
            if (string.IsNullOrWhiteSpace(codigo)) 
                throw new NegocioException("Ingresa el código del producto.");
            
            var producto = await _repository.ObtenerProductoPorCodigoAsync(codigo.Trim());
            
            if (producto is null || !producto.Activo) 
                throw new NegocioException("No se encontró un producto activo con ese código.");
            
            var detalle = guia.Detalles.FirstOrDefault(x => x.IdProducto == producto.IdProducto);
            
            if (detalle is null) 
                throw new NegocioException("El producto no pertenece a esta guía de salida.");
            
            return new ProductoRecepcionDto 
            { 
                IdProducto = producto.IdProducto, 
                Codigo = producto.Codigo,
                Nombre = producto.Nombre, 
                EsProductoExtra = false, 
                CantidadEsperada = detalle.Cantidad,
                CodigoUnidadMedida = producto.UnidadMedida?.Codigo ?? string.Empty };
        }

        public async Task<ResumenSalidaGuiaDto> PrepararProductoSalidaAsync(int idGuia, PrepararProductoSalidaRequest request)
        {
            await _validacionesGuia.ExigirOperadorAsync();
            var idProductoPreparado = 0;
            await _transactions.ExecuteSerializableAsync(async _ =>
            {
                var guia = await ObtenerGuiaSalidaAsignadaAsync(idGuia);
                
                var producto = await _repository.ObtenerProductoPorCodigoAsync(request.CodigoProducto.Trim());
                
                if (producto is null || !producto.Activo) 
                    throw new NegocioException("No se encontró un producto activo con ese código.");
                
                if (!guia.Detalles.Any(x => x.IdProducto == producto.IdProducto))
                    throw new NegocioException("El producto no pertenece a esta guía de salida.");
                
                var ubicacion = await _repository.ObtenerUbicacionActivaPorCodigoAsync(guia.IdAlmacenOrigen!.Value, request.CodigoUbicacionOrigen.Trim());
                
                if (ubicacion is null) 
                    throw new NegocioException("La ubicación de origen no está activa o no pertenece al almacén de la guía.");
                
                var stock = await _repository.ObtenerCantidadStockAsync(ubicacion.IdUbicacion, producto.IdProducto);
                
                var preparado = await _repository.ObtenerCantidadLeidaAsync(idGuia, producto.IdProducto, ubicacion.IdUbicacion);
                
                if (preparado + request.Cantidad > stock)
                    throw new NegocioException($"La ubicación solo tiene {Math.Max(stock - preparado, 0)} unidades disponibles para preparar.");
                
                _repository.AgregarLectura(new LecturaGuia { IdGuia = idGuia, IdProducto = producto.IdProducto,
                    IdUsuarioOperador = _currentUser.IdUsuario, Cantidad = request.Cantidad, CodigoLeido = producto.Codigo,
                    IdUbicacionOrigen = ubicacion.IdUbicacion, FechaRegistroUtc = DateTimeText.From(DateTime.Now) });
                idProductoPreparado = producto.IdProducto;
                
                await _repository.GuardarCambiosAsync();
            });
            var guiaActual = await _validacionesGuia.ObtenerGuiaAsync(idGuia);
            var cantidadEsperada = guiaActual.Detalles.First(x => x.IdProducto == idProductoPreparado).Cantidad;
            
            return await CrearResumenSalidaAsync(idGuia, idProductoPreparado, cantidadEsperada);
        }

        public async Task<ResumenSalidaGuiaDto> AsignarDespachoSalidaAsync(int idGuia, AsignarDespachoSalidaRequest request)
        {
            await _validacionesGuia.ExigirOperadorAsync();
            var idProductoAsignado = 0;
            await _transactions.ExecuteSerializableAsync(async _ =>
            {
                var guia = await ObtenerGuiaSalidaAsignadaAsync(idGuia);
                var producto = await _repository.ObtenerProductoPorCodigoAsync(request.CodigoProducto.Trim());
                
                if (producto is null || !producto.Activo || !guia.Detalles.Any(x => x.IdProducto == producto.IdProducto))
                    throw new NegocioException("El producto no existe activo o no pertenece a esta guía de salida.");
                
                idProductoAsignado = producto.IdProducto;
                
                if (!await _repository.TieneUbicacionesDeDespacho(guia.IdAlmacenOrigen!.Value))
                    throw new NegocioException("El almacén no tiene ubicaciones de despacho configuradas.");
                
                var ubicacion = await _repository.ObtenerUbicacionActivaPorCodigoAsync(guia.IdAlmacenOrigen.Value, request.CodigoUbicacionDespacho.Trim());
                
                if (ubicacion is null || !(await _repository.ObtenerUbicacionesActivasAsync(guia.IdAlmacenOrigen.Value, [ubicacion.IdUbicacion], true)).Contains(ubicacion.IdUbicacion))
                    throw new NegocioException("La ubicación no está habilitada como despacho para este almacén.");
                
                var preparaciones = await _repository.ListarPreparacionesSalidaAsync(idGuia, producto.IdProducto);
                var asignaciones = await _repository.ListarAsignacionesDespachoAsync(idGuia);
                var pendiente = request.Cantidad;
                
                foreach (var lectura in preparaciones)
                {
                    var asignado = asignaciones.Where(x => x.IdLecturaGuia == lectura.IdLecturaGuia).Sum(x => x.Cantidad);
                    var tomar = Math.Min(pendiente, lectura.Cantidad - asignado);
                    
                    if (tomar <= 0) continue;
                    
                    var existente = asignaciones.FirstOrDefault(x => x.IdLecturaGuia == lectura.IdLecturaGuia && x.IdUbicacionDespacho == ubicacion.IdUbicacion);
                    
                    if (existente is null) _repository.AgregarAsignacionDespacho(new AsignacionDespachoSalidaGuia 
                    { 
                        IdLecturaGuia = lectura.IdLecturaGuia, 
                        IdUbicacionDespacho = ubicacion.IdUbicacion, 
                        Cantidad = tomar 
                    });

                    else existente.Cantidad += tomar;
                    pendiente -= tomar;
                    if (pendiente == 0) break;
                }
                if (pendiente > 0) throw new NegocioException("La cantidad asignada supera lo preparado en las ubicaciones de origen.");
                await _repository.GuardarCambiosAsync();
            });
            var guiaActual = await _validacionesGuia.ObtenerGuiaAsync(idGuia);
            
            return await CrearResumenSalidaAsync(idGuia, idProductoAsignado,
                guiaActual.Detalles.First(x => x.IdProducto == idProductoAsignado).Cantidad);
        }

        public async Task<bool> EliminarAsignacionDespachoSalidaAsync(int idGuia, int idAsignacion)
        {
            await _validacionesGuia.ExigirOperadorAsync();
            var eliminada = false;
            await _transactions.ExecuteSerializableAsync(async _ =>
            {
                var guia = await ObtenerGuiaSalidaAsignadaAsync(idGuia);
                
                var item = await _repository.ObtenerAsignacionDespachoAsync(idGuia, _currentUser.IdUsuario, idAsignacion);
                
                if (item is null) 
                    return;
                
                _repository.EliminarAsignacionDespacho(item);
                
                await _repository.GuardarCambiosAsync();
                
                eliminada = true;
            });
            
            return eliminada;
        }

        public async Task<IReadOnlyList<ResumenSalidaGuiaDto>> ObtenerResumenSalidaAsync(int idGuia)
        {
            await _validacionesGuia.ExigirOperadorAsync();
            
            var guia = await _validacionesGuia.ObtenerGuiaAsync(idGuia);
            
            if (guia.IdTipoOperacionGuia != TipoOperacionGuiaIds.Salida || guia.IdUsuarioModificacion != _currentUser.IdUsuario)
                throw new NegocioException("La guía de salida no está asignada a este operador.");
            
            return await Task.WhenAll(guia.Detalles.Select(async d => await CrearResumenSalidaAsync(idGuia, d.IdProducto, d.Cantidad)));
        }

        // seh debo limpiar algunas cosas xd
        private async Task<ResumenSalidaGuiaDto> CrearResumenSalidaAsync(int idGuia)
        {
            var guia = await _validacionesGuia.ObtenerGuiaAsync(idGuia);
            var item = guia.Detalles.FirstOrDefault() ?? throw new NegocioException("La guía no contiene productos.");
            return await CrearResumenSalidaAsync(idGuia, item.IdProducto, item.Cantidad);
        }

        private async Task<ResumenSalidaGuiaDto> CrearResumenSalidaAsync(int idGuia, int idProducto, decimal esperado)
        {
            var guia = await _validacionesGuia.ObtenerGuiaAsync(idGuia);
            var detalle = guia.Detalles.FirstOrDefault(x => x.IdProducto == idProducto);
            var producto = await _repository.ObtenerProductoPorCodigoAsync(detalle?.CodProducto ?? string.Empty);
            var lecturas = await _repository.ListarPreparacionesSalidaAsync(idGuia, idProducto);
            var asignaciones = await _repository.ListarAsignacionesDespachoAsync(idGuia);
            
            return new ResumenSalidaGuiaDto 
            { 
                IdProducto = idProducto,
                CodigoProducto = producto?.Codigo ?? detalle?.CodProducto ?? string.Empty,
                NombreProducto = producto?.Nombre ?? string.Empty,
                CantidadEsperada = esperado,
                CantidadPreparada = lecturas.Sum(x => x.Cantidad),
                UbicacionesOrigen = lecturas.GroupBy(x => x.UbicacionOrigen?.Codigo ?? string.Empty)
                                            .Select(g => new DetalleSalidaUbicacionDto 
                                                { 
                                                    CodigoUbicacion = g.Key, Cantidad = g.Sum(x => x.Cantidad) 
                                                }).ToList(),
                UbicacionesDespacho = asignaciones.Where(x => x.Lectura?.IdProducto == idProducto)
                                                  .Select(x => new DetalleSalidaUbicacionDto {
                IdAsignacion = x.IdAsignacionDespachoSalidaGuia, CodigoUbicacion = x.UbicacionDespacho?.Codigo ?? string.Empty, Cantidad = x.Cantidad }).ToList() };
        }

        private async Task<Guia> ObtenerGuiaSalidaAsignadaAsync(int idGuia)
        {
            var guia = await _validacionesGuia.ObtenerGuiaAsync(idGuia);
            
            if (guia.IdTipoOperacionGuia != TipoOperacionGuiaIds.Salida) 
                throw new NegocioException("Esta operación solo está disponible para guías de salida.");
            
            ValidacionesGuia.ValidarGuiaEnProceso(guia, _currentUser.IdUsuario);
            
            await _validacionesGuia.ValidarOrdenTrasladoAsync(guia);
            return guia;
        }

        public async Task<RecepcionProductoGuiaDto> RegistrarRecepcionProductoAsync(
            int idGuia, RegistrarRecepcionProductoRequest request)
        {
            var idProductoRegistrado = 0;
            await _transactions.ExecuteSerializableAsync(async _ =>
            {
                var guia = await ObtenerGuiaEntradaAsignadaAsync(idGuia);
                if (string.IsNullOrWhiteSpace(request.CodigoProducto))
                    throw new NegocioException("Ingresa el código del producto.");
                var producto = await _repository.ObtenerProductoPorCodigoAsync(request.CodigoProducto);
                if (producto is null || !producto.Activo)
                    throw new NegocioException("No se encontró un producto activo con ese código.");

                var detalle = guia.Detalles.FirstOrDefault(item => item.IdProducto == producto.IdProducto);
                var motivoExtra = string.IsNullOrWhiteSpace(request.MotivoProductoExtra)
                    ? null
                    : request.MotivoProductoExtra.Trim();
                if (detalle is null && motivoExtra is null)
                    throw new NegocioException("Indica el motivo para registrar un producto que no está en la guía.");
                if (detalle is null && request.CantidadRecibida == 0)
                    throw new NegocioException("La cantidad de un producto extra debe ser mayor que cero.");
                if (detalle is not null && motivoExtra is not null)
                    throw new NegocioException("El motivo de producto extra solo aplica a productos que no están en la guía.");

                if (await _repository.ObtenerRecepcionProductoAsync(idGuia, producto.IdProducto) is not null)
                    throw new NegocioException("El producto ya fue registrado en esta guía. Elimínalo para volver a capturarlo.");

                var recepcion = new RecepcionProductoGuia
                {
                    IdGuia = idGuia,
                    IdProducto = producto.IdProducto,
                    IdUsuarioOperador = _currentUser.IdUsuario,
                    CantidadRecibida = request.CantidadRecibida,
                    CodigoLeido = producto.Codigo,
                    EsProductoExtra = detalle is null,
                    MotivoProductoExtra = motivoExtra,
                    Lote = NormalizarTexto(request.Lote),
                    Serie = NormalizarTexto(request.Serie),
                    Observacion = NormalizarTexto(request.Observacion),
                    FechaRegistroUtc = DateTimeText.From(DateTime.Now)
                };

                _repository.AgregarRecepcionProducto(recepcion);
                await _repository.GuardarCambiosAsync();
                idProductoRegistrado = producto.IdProducto;
            });

            return await ObtenerRecepcionProductoDtoAsync(idGuia, idProductoRegistrado);
        }

        public async Task<bool> EliminarRecepcionProductoAsync(int idGuia, int idProducto)
        {
            var eliminada = false;
            await _transactions.ExecuteSerializableAsync(async _ =>
            {
                await ObtenerGuiaEntradaAsignadaAsync(idGuia);
                var recepcion = await _repository.ObtenerRecepcionProductoConUbicacionesAsync(idGuia, idProducto);
                if (recepcion is null)
                    return;
                if (recepcion.IdUsuarioOperador != _currentUser.IdUsuario)
                    throw new NegocioException("La recepción fue registrada por otro operador.");

                _repository.EliminarRecepcionProducto(recepcion);
                await _repository.GuardarCambiosAsync();
                eliminada = true;
            });

            return eliminada;
        }

        public async Task<RecepcionProductoGuiaDto> UbicarProductoRecepcionAsync(
            int idGuia, int idProducto, UbicarProductoRecepcionRequest request)
        {
            await _transactions.ExecuteSerializableAsync(async _ =>
            {
                var guia = await ObtenerGuiaEntradaAsignadaAsync(idGuia);
                if (guia.IdAlmacenDestino is not int idAlmacenDestino)
                    throw new NegocioException("La guía no tiene un almacén de destino.");
                if (string.IsNullOrWhiteSpace(request.CodigoUbicacionDestino))
                    throw new NegocioException("Ingresa el código de la ubicación destino.");

                var recepcion = await _repository.ObtenerRecepcionProductoConUbicacionesAsync(idGuia, idProducto)
                    ?? throw new NegocioException("Primero registra la recepción de este producto.");
                if (recepcion.IdUsuarioOperador != _currentUser.IdUsuario)
                    throw new NegocioException("La recepción fue registrada por otro operador.");
                var ubicacion = await _repository.ObtenerUbicacionActivaPorCodigoAsync(
                    idAlmacenDestino, request.CodigoUbicacionDestino);
                if (ubicacion is null)
                    throw new NegocioException("La ubicación no existe, está inactiva o no pertenece al almacén destino de la guía.");

                var cantidadYaUbicada = recepcion.Ubicaciones.Sum(item => (long)item.Cantidad);
                if (cantidadYaUbicada + request.Cantidad > recepcion.CantidadRecibida)
                    throw new NegocioException("La cantidad ubicada no puede superar la cantidad recibida del producto.");

                var distribucion = recepcion.Ubicaciones.FirstOrDefault(
                    item => item.IdUbicacionDestino == ubicacion.IdUbicacion);
                if (distribucion is null)
                {
                    _repository.AgregarUbicacionRecepcion(new UbicacionRecepcionGuia
                    {
                        IdRecepcionProductoGuia = recepcion.IdRecepcionProductoGuia,
                        IdUbicacionDestino = ubicacion.IdUbicacion,
                        Cantidad = request.Cantidad
                    });
                }
                else
                {
                    distribucion.Cantidad = checked(distribucion.Cantidad + request.Cantidad);
                }

                await _repository.GuardarCambiosAsync();
            });

            return await ObtenerRecepcionProductoDtoAsync(idGuia, idProducto);
        }

        public async Task<RecepcionProductoGuiaDto?> EliminarUbicacionRecepcionAsync(
            int idGuia, int idProducto, int idUbicacion)
        {
            var eliminada = false;
            await _transactions.ExecuteSerializableAsync(async _ =>
            {
                await ObtenerGuiaEntradaAsignadaAsync(idGuia);
                var recepcion = await _repository.ObtenerRecepcionProductoConUbicacionesAsync(idGuia, idProducto);
                if (recepcion is null || recepcion.IdUsuarioOperador != _currentUser.IdUsuario)
                    return;

                var distribucion = recepcion.Ubicaciones
                    .FirstOrDefault(item => item.IdUbicacionDestino == idUbicacion);
                if (distribucion is null)
                    return;

                _repository.EliminarUbicacionRecepcion(distribucion);
                await _repository.GuardarCambiosAsync();
                eliminada = true;
            });

            return eliminada
                ? await ObtenerRecepcionProductoDtoAsync(idGuia, idProducto)
                : null;
        }

        public async Task<ResumenRecepcionGuiaDto> ObtenerResumenRecepcionAsync(int idGuia)
        {
            await _validacionesGuia.ExigirOperadorAsync();
            var guia = await _repository.ObtenerGuiaOperadorAsync(idGuia, _currentUser.IdUsuario)
                ?? throw new NegocioException("La guía no está asignada a este operador o no está disponible.");
            if (guia.IdTipoOperacionGuia != TipoOperacionGuiaIds.Entrada)
                throw new NegocioException("El resumen de recepción solo está disponible para guías de entrada.");
            var recepciones = await _repository.ListarRecepcionesProductoAsync(idGuia);
            var recibidasPorProducto = recepciones.ToDictionary(item => item.IdProducto);
            var productos = new List<RecepcionProductoGuiaDto>();

            foreach (var detalle in guia.Detalles)
            {
                recibidasPorProducto.TryGetValue(detalle.IdProducto, out var recepcion);
                productos.Add(recepcion is null
                    ? new RecepcionProductoGuiaDto
                    {
                        IdProducto = detalle.IdProducto,
                        CodigoProducto = detalle.CodProducto,
                        NombreProducto = detalle.Producto?.Nombre ?? string.Empty,
                        CantidadEsperada = detalle.Cantidad,
                        Diferencia = -detalle.Cantidad
                    }
                    : CrearRecepcionDto(recepcion, detalle.Cantidad));
            }

            var productosEsperados = guia.Detalles.Select(detalle => detalle.IdProducto).ToHashSet();
            productos.AddRange(recepciones
                .Where(recepcion => !productosEsperados.Contains(recepcion.IdProducto))
                .Select(recepcion => CrearRecepcionDto(recepcion, null)));

            return new ResumenRecepcionGuiaDto
            {
                IdGuia = guia.IdGuia,
                NumeroGuia = guia.NumeroGuia,
                Productos = productos
            };
        }

        private async Task<Guia> ObtenerGuiaEntradaAsignadaAsync(int idGuia)
        {
            await _validacionesGuia.ExigirOperadorAsync();
            var guia = await _validacionesGuia.ObtenerGuiaAsync(idGuia);
            if (guia.IdTipoOperacionGuia != TipoOperacionGuiaIds.Entrada)
                throw new NegocioException("Esta operación solo está disponible para guías de entrada.");

            ValidacionesGuia.ValidarGuiaEnProceso(guia, _currentUser.IdUsuario);
            await _validacionesGuia.ValidarOrdenTrasladoAsync(guia);
            return guia;
        }

        private async Task<RecepcionProductoGuiaDto> ObtenerRecepcionProductoDtoAsync(int idGuia, int idProducto)
        {
            var recepcion = (await _repository.ListarRecepcionesProductoAsync(idGuia))
                .FirstOrDefault(item => item.IdProducto == idProducto)
                ?? throw new NegocioException("No se encontró la recepción del producto en esta guía.");
            var guia = await _validacionesGuia.ObtenerGuiaAsync(idGuia);
            var esperado = guia.Detalles.FirstOrDefault(item => item.IdProducto == idProducto)?.Cantidad;
            return CrearRecepcionDto(recepcion, esperado);
        }

        private static RecepcionProductoGuiaDto CrearRecepcionDto(
            RecepcionProductoGuia recepcion, decimal? cantidadEsperada)
        {
            return new RecepcionProductoGuiaDto
            {
                IdProducto = recepcion.IdProducto,
                CodigoProducto = recepcion.Producto?.Codigo ?? recepcion.CodigoLeido,
                NombreProducto = recepcion.Producto?.Nombre ?? string.Empty,
                CantidadEsperada = cantidadEsperada,
                CantidadRecibida = recepcion.CantidadRecibida,
                CantidadUbicada = checked((int)recepcion.Ubicaciones.Sum(item => (long)item.Cantidad)),
                Diferencia = cantidadEsperada.HasValue
                    ? recepcion.CantidadRecibida - cantidadEsperada.Value
                    : null,
                EsProductoExtra = recepcion.EsProductoExtra,
                MotivoProductoExtra = recepcion.MotivoProductoExtra,
                Ubicaciones = recepcion.Ubicaciones
                    .OrderBy(item => item.UbicacionDestino?.Codigo)
                    .Select(item => new UbicacionRecepcionDto
                    {
                        IdUbicacion = item.IdUbicacionDestino,
                        CodigoUbicacion = item.UbicacionDestino?.Codigo ?? string.Empty,
                        NombreUbicacion = item.UbicacionDestino?.Nombre,
                        Cantidad = item.Cantidad
                    }).ToList()
            };
        }

        private static string? NormalizarTexto(string? value) =>
            string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        private static string? CrearObservacionLectura(RecepcionProductoGuia recepcion)
        {
            var observacion = recepcion.EsProductoExtra
                ? $"Producto extra: {recepcion.MotivoProductoExtra}. {recepcion.Observacion}".Trim()
                : recepcion.Observacion;
            return observacion is { Length: > 300 } ? observacion[..300] : observacion;
        }

        public async Task<LecturaGuiaDto> RegistrarLecturaAsync(int idGuia, RegistrarLecturaGuiaRequest request)
        {
            await _validacionesGuia.ExigirOperadorAsync();
            var lectura = await RegistrarLecturaEnTransaccionAsync(idGuia, request);
            return new LecturaGuiaDto
            {
                IdLecturaGuia = lectura.IdLecturaGuia,
                IdGuia = lectura.IdGuia,
                IdProducto = lectura.IdProducto,
                CodigoProducto = lectura.Producto?.Codigo ?? lectura.CodigoLeido,
                DescripcionProducto = lectura.Producto?.Nombre ?? string.Empty,
                CodigoLeido = lectura.CodigoLeido,
                Cantidad = lectura.Cantidad,
                Lote = lectura.Lote,
                Serie = lectura.Serie,
                Observacion = lectura.Observacion,
                IdUbicacionOrigen = lectura.IdUbicacionOrigen,
                UbicacionOrigen = lectura.UbicacionOrigen?.Codigo,
                IdUbicacionDestino = lectura.IdUbicacionDestino,
                UbicacionDestino = lectura.UbicacionDestino?.Codigo,
                FechaRegistroUtc = lectura.FechaRegistroUtc
            };
        }

        public async Task TomarGuiaAsync(int idGuia)
        {
            await _validacionesGuia.ExigirOperadorAsync();
            await _transactions.ExecuteSerializableAsync(async _ =>
            {
                var guia = await _validacionesGuia.ObtenerGuiaAsync(idGuia);
                ValidacionesGuia.ValidarGuiaPuedeSerTomada(guia);
                await _validacionesGuia.ValidarOrdenTrasladoAsync(guia);

                guia.IdEstadoGuia = EstadoGuiasIds.EnProceso;
                guia.IdUsuarioModificacion = _currentUser.IdUsuario;
                guia.FechaActualizada = ProyectoAW.Infrastructure.Data.DateTimeText.From(DateTime.Now);
                await _repository.GuardarCambiosAsync();
            });
        }

        #region metodos de transaccion con contacto directo con service

        public async Task FinalizarLecturaEnTransaccionAsync(int idGuia)
        {
            var guia = await _validacionesGuia.ObtenerGuiaAsync(idGuia);
            ValidacionesGuia.ValidarGuiaEnProceso(guia, _currentUser.IdUsuario);
            await _validacionesGuia.ValidarOrdenTrasladoAsync(guia);
            var processor = _validacionesGuia.ValidarGuiaParaFinalizar(guia);

            var lecturas = await ObtenerLecturasValidadasAsync(guia, processor);

            await AplicarLecturasAsync(guia, lecturas, processor, _currentUser.IdUsuario);

            if (guia.IdTipoOperacionGuia == TipoOperacionGuiaIds.Salida && guia.IdGuiaRelacionada.HasValue)
                await AjustarCantidadDeRecepcionTrasladoAsync(guia.IdGuiaRelacionada.Value, lecturas);

            // Marca la guía como atendida únicamente después de preparar el stock y el historial.
            guia.IdEstadoGuia = EstadoGuiasIds.Atendida;
            guia.IdUsuarioModificacion = _currentUser.IdUsuario;
            guia.FechaActualizada = ProyectoAW.Infrastructure.Data.DateTimeText.From(DateTime.Now);

            await _repository.GuardarCambiosAsync();
        }

        private async Task AjustarCantidadDeRecepcionTrasladoAsync(int idGuiaEntrada,IReadOnlyList<LecturaGuia> lecturasSalida)
        {
            var guiaEntrada = await _guiaRepository.ObtenerPorIdAsync(idGuiaEntrada)
                ?? throw new NegocioException("No se encontró la guía de entrada relacionada al traslado.");
            if (guiaEntrada.IdTipoOperacionGuia != TipoOperacionGuiaIds.Entrada ||
                guiaEntrada.IdEstadoGuia != EstadoGuiasIds.Pendiente)
                throw new NegocioException("La guía de recepción del traslado no está pendiente.");

            var cantidadesEnviadas = lecturasSalida
                .GroupBy(lectura => lectura.IdProducto)
                .ToDictionary(grupo => grupo.Key, grupo => grupo.Sum(lectura => (long)lectura.Cantidad));

            foreach (var detalle in guiaEntrada.Detalles)
            {
                if (!cantidadesEnviadas.TryGetValue(detalle.IdProducto, out var cantidad) || cantidad > int.MaxValue)
                    throw new NegocioException($"No se pudo determinar la cantidad enviada del producto {detalle.IdProducto}.");
                detalle.Cantidad = cantidad;
            }
        }

        public async Task<IReadOnlyList<LecturaGuia>> ObtenerLecturasValidadasAsync(Guia guia, IGuiaStockProcessor processor)
        {
            if (guia.IdTipoOperacionGuia == TipoOperacionGuiaIds.Entrada)
                return await ObtenerLecturasEntradaValidadasAsync(guia, processor);
            if (guia.IdTipoOperacionGuia == TipoOperacionGuiaIds.Salida)
                return await ObtenerLecturasSalidaValidadasAsync(guia, processor);

            var lecturas = await _movimientoStockRepo.ObtenerLecturasParaFinalizarAsync(guia.IdGuia);
            var productosRequeridos = guia.Detalles.Select(detalle => detalle.IdProducto).ToHashSet();
            var productosLeidos = lecturas.Select(lectura => lectura.IdProducto).ToHashSet();
            if (!productosRequeridos.SetEquals(productosLeidos))
                throw new NegocioException("Registra al menos una lectura para cada producto de la guía antes de finalizar.");

            // La guía de salida exige ubicación de despacho si el almacén tiene alguna configurada.
            var requiereUbicacionDespacho = guia.IdTipoOperacionGuia == TipoOperacionGuiaIds.Salida &&
                await _movimientoStockRepo.TieneUbicacionesDespachoActivasAsync(guia.IdAlmacenOrigen!.Value);


            await _validacionesUbicacion.ValidarUbicacionesFinalesAsync(guia, lecturas, processor, requiereUbicacionDespacho);
            return lecturas;
        }

        private async Task<IReadOnlyList<LecturaGuia>> ObtenerLecturasSalidaValidadasAsync(Guia guia, IGuiaStockProcessor processor)
        {
            var preparaciones = new List<LecturaGuia>();
            foreach (var detalle in guia.Detalles)
                preparaciones.AddRange(await _repository.ListarPreparacionesSalidaAsync(guia.IdGuia, detalle.IdProducto));
            if (preparaciones.Any(x => x.IdUsuarioOperador != _currentUser.IdUsuario))
                throw new NegocioException("La preparación contiene registros de otro operador.");
            var requiereDespacho = await _movimientoStockRepo.TieneUbicacionesDespachoActivasAsync(guia.IdAlmacenOrigen!.Value);
            var asignaciones = await _repository.ListarAsignacionesDespachoAsync(guia.IdGuia);
            var lecturasFinales = new List<LecturaGuia>();
            foreach (var preparacion in preparaciones)
            {
                var asignadas = asignaciones.Where(x => x.IdLecturaGuia == preparacion.IdLecturaGuia).ToList();
                if (requiereDespacho && asignadas.Sum(x => x.Cantidad) != preparacion.Cantidad)
                    throw new NegocioException($"La cantidad preparada del producto {preparacion.CodigoLeido} debe coincidir con la cantidad asignada a despacho.");
                if (requiereDespacho)
                {
                    foreach (var asignacion in asignadas)
                        lecturasFinales.Add(new LecturaGuia { IdGuia = guia.IdGuia, IdProducto = preparacion.IdProducto,
                            IdUsuarioOperador = preparacion.IdUsuarioOperador, Cantidad = asignacion.Cantidad,
                            CodigoLeido = preparacion.CodigoLeido, IdUbicacionOrigen = preparacion.IdUbicacionOrigen,
                            IdUbicacionDestino = asignacion.IdUbicacionDespacho });
                }
                else lecturasFinales.Add(preparacion);
            }
            var productosValidos = guia.Detalles.Select(x => x.IdProducto).ToHashSet();
            if (lecturasFinales.Any(x => !productosValidos.Contains(x.IdProducto)))
                throw new NegocioException("La preparación contiene un producto que no pertenece a la guía.");
            await _validacionesUbicacion.ValidarUbicacionesFinalesAsync(guia, lecturasFinales, processor, requiereDespacho);
            return lecturasFinales;
        }

        private async Task<IReadOnlyList<LecturaGuia>> ObtenerLecturasEntradaValidadasAsync(Guia guia, IGuiaStockProcessor processor)
        {
            var recepciones = await _repository.ListarRecepcionesProductoAsync(guia.IdGuia);
            var productosEsperados = guia.Detalles.Select(detalle => detalle.IdProducto).ToHashSet();

            var productosExtrasIncorrectos = recepciones.Any(recepcion =>
                !productosEsperados.Contains(recepcion.IdProducto) &&
                (!recepcion.EsProductoExtra || string.IsNullOrWhiteSpace(recepcion.MotivoProductoExtra)));
            if (productosExtrasIncorrectos)
                throw new NegocioException("Todo producto adicional debe estar marcado como extra y tener un motivo.");
            if (recepciones.Any(recepcion => recepcion.IdUsuarioOperador != _currentUser.IdUsuario))
                throw new NegocioException("La recepción contiene productos registrados por otro operador.");

            var lecturas = new List<LecturaGuia>();
            foreach (var recepcion in recepciones)
            {
                var cantidadUbicada = recepcion.Ubicaciones.Sum(ubicacion => (long)ubicacion.Cantidad);
                if (cantidadUbicada != recepcion.CantidadRecibida)
                    throw new NegocioException(
                        $"Ubica toda la cantidad recibida del producto {recepcion.CodigoLeido} antes de finalizar.");

                foreach (var ubicacion in recepcion.Ubicaciones)
                {
                    var observacion = CrearObservacionLectura(recepcion);
                    lecturas.Add(new LecturaGuia
                    {
                        IdGuia = guia.IdGuia,
                        IdProducto = recepcion.IdProducto,
                        IdUsuarioOperador = _currentUser.IdUsuario,
                        Cantidad = ubicacion.Cantidad,
                        CodigoLeido = recepcion.CodigoLeido,
                        Lote = recepcion.Lote,
                        Serie = recepcion.Serie,
                        Observacion = observacion,
                        IdUbicacionDestino = ubicacion.IdUbicacionDestino,
                        FechaRegistroUtc = recepcion.FechaRegistroUtc
                    });
                }
            }

            var requiereUbicacionDespacho = false;
            await _validacionesUbicacion.ValidarUbicacionesFinalesAsync(
                guia, lecturas, processor, requiereUbicacionDespacho);
            return lecturas;
        }

        private MovimientoStock CrearMovimiento(
            Guia guia,
            DetalleGuia detalle,
            IReadOnlyList<LecturaGuia> lecturas,
            IGuiaStockProcessor processor,
            int idOperador,
            int totalLeido,
            int cantidadEsperada)
        {
            var observacion = lecturas
                .Select(lectura => lectura.Observacion)
                .FirstOrDefault(texto => !string.IsNullOrWhiteSpace(texto)) ?? string.Empty;

            return new MovimientoStock
            {
                IdProducto = detalle.IdProducto,
                IdAlmacen = processor.ObtenerAlmacenMovimiento(guia),
                IdTipoOperacion = processor.IdTipoOperacionGuia,
                IdGuia = guia.IdGuia,
                IdUsuarioOperador = idOperador,
                Cantidad = totalLeido,
                CantidadDiferenciada = checked(totalLeido - cantidadEsperada),
                Observacion = observacion,
                FchMovimiento = ProyectoAW.Infrastructure.Data.DateTimeText.From(DateTime.Now),
                IdUbicacionOrigen = ObtenerUbicacionComun(lecturas.Select(lectura => lectura.IdUbicacionOrigen)),
                IdUbicacionDestino = ObtenerUbicacionComun(lecturas.Select(lectura => lectura.IdUbicacionDestino))
            };
        }

        private static string NombreOperador(Usuario? usuario) =>
                                                      usuario is null ? string.Empty : $"{usuario.Nombre} {usuario.Apellido}".Trim();

        private static string NombreOrigen(MovimientoStock movimiento) =>
                                                           movimiento.IdTipoOperacion == TipoOperacionGuiaIds.Entrada
                                                           ? movimiento.Guia?.Proveedor?.RazonSocial ?? "Cliente"
                                                           : movimiento.Guia?.AlmacenDestino?.Nombre ?? "Almacen";

        private static string NombreDestino(MovimientoStock movimiento) =>
                                                            movimiento.IdTipoOperacion == TipoOperacionGuiaIds.Salida
                                                            ? movimiento.Guia?.Proveedor?.RazonSocial ?? "Cliente"
                                                            : movimiento.Guia?.AlmacenDestino?.Nombre ?? "Almacen";

        private static int? ObtenerUbicacionComun(IEnumerable<int?> ubicaciones)
        {
            var distintas = ubicaciones.Distinct().ToList();
            return distintas.Count == 1 ? distintas[0] : null;
        }

        private async Task<LecturaGuia> RegistrarLecturaEnTransaccionAsync(
            int idGuia, RegistrarLecturaGuiaRequest request)
        {
            LecturaGuia? lectura = null;

            await _transactions.ExecuteSerializableAsync(async _ =>
            {
                var guia = await _validacionesGuia.ObtenerGuiaAsync(idGuia);
                ValidacionesGuia.ValidarGuiaEnProceso(guia, _currentUser.IdUsuario);
                if (guia.IdTipoOperacionGuia == TipoOperacionGuiaIds.Entrada)
                    throw new NegocioException("Para recibir una guía de entrada usa el flujo de recepciones y ubicaciones.");
                if (guia.IdTipoOperacionGuia == TipoOperacionGuiaIds.Salida)
                    throw new NegocioException("Para preparar una guía de salida usa el flujo de preparación y despacho por código.");
                await _validacionesGuia.ValidarOrdenTrasladoAsync(guia);
                await _validacionesStock.ValidarProductoLeidoAsync(guia, request);
                await _validacionesUbicacion.ValidarUbicacionesYDisponibilidadAsync(guia, idGuia, request);

                lectura = new LecturaGuia
                {
                    IdGuia = idGuia,
                    IdProducto = request.IdProducto,
                    IdUsuarioOperador = _currentUser.IdUsuario,
                    Cantidad = request.Cantidad,
                    CodigoLeido = request.CodigoLeido.Trim(),
                    Lote = string.IsNullOrWhiteSpace(request.Lote) ? null : request.Lote.Trim(),
                    Serie = string.IsNullOrWhiteSpace(request.Serie) ? null : request.Serie.Trim(),
                    Observacion = string.IsNullOrWhiteSpace(request.Observacion) ? null : request.Observacion.Trim(),
                    IdUbicacionOrigen = request.IdUbicacionOrigen is > 0 ? request.IdUbicacionOrigen : null,
                    IdUbicacionDestino = request.IdUbicacionDestino is > 0 ? request.IdUbicacionDestino : null,
                    FechaRegistroUtc = DateTimeText.From(DateTime.Now)
                };

                _repository.AgregarLectura(lectura);
                await _repository.GuardarCambiosAsync();
            });

            return lectura ?? throw new NegocioException("La transaccion termino sin registrar la lectura");
        }

        public async Task AplicarLecturasAsync(
        Guia guia,
        IReadOnlyList<LecturaGuia> lecturas,
        IGuiaStockProcessor processor,
        int idOperador)
        {
            // El procesador cambia los saldos; el servicio registra el historial común del movimiento.
            var detalles = guia.Detalles.ToDictionary(detalle => detalle.IdProducto);
            foreach (var productoExtra in lecturas
                .Select(lectura => lectura.IdProducto)
                .Distinct()
                .Where(idProducto => !detalles.ContainsKey(idProducto)))
            {
                detalles[productoExtra] = new DetalleGuia
                {
                    IdGuia = guia.IdGuia,
                    IdProducto = productoExtra,
                    CodProducto = lecturas.First(lectura => lectura.IdProducto == productoExtra).CodigoLeido,
                    Cantidad = 0
                };
            }

            foreach (var detalle in detalles.Values)
                await AplicarLecturasDelProductoAsync(guia, detalle, lecturas, processor, idOperador);
        }

        private async Task AplicarLecturasDelProductoAsync(
        Guia guia,
        DetalleGuia detalle,
        IReadOnlyList<LecturaGuia> lecturas,
        IGuiaStockProcessor processor,
        int idOperador)
        {
            var lecturasDelProducto = lecturas
                .Where(lectura => lectura.IdProducto == detalle.IdProducto)
                .ToList();
            var totalLeido = lecturasDelProducto.Sum(lectura => (long)lectura.Cantidad);
            if (totalLeido > int.MaxValue)
                throw new NegocioException("La suma leída supera el máximo permitido por el inventario.");

            if (totalLeido > 0)
                await processor.AplicarProductoAsync(guia, detalle, lecturasDelProducto);

            var cantidadEsperada = checked((int)detalle.Cantidad);
            var movimiento = CrearMovimiento(
                guia, detalle, lecturasDelProducto, processor, idOperador,
                (int)totalLeido, cantidadEsperada);
            _movimientoStockRepo.AgregarMovimiento(movimiento);
        }
        #endregion
    }
}
