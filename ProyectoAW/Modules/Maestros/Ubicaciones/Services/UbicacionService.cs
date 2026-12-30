using ProyectoAW.Modules.Maestros.Ubicaciones.DTOs.Requests;
using ProyectoAW.Modules.Maestros.Ubicaciones.DTOs.Responses;
using ProyectoAW.Modules.Maestros.Ubicaciones.Repositories;
using ProyectoAW.Modules.Maestros.Ubicaciones.Entities;
using ProyectoAW.Infraestructure.RP;
using ProyectoAW.Infrastructure.Data;
using ProyectoAW.Modules.Maestros.Almacenes.Repositories;
using ProyectoAW.Modules.Stocks.Entities;
using ProyectoAW.Modules.Stocks.Repositories;


namespace ProyectoAW.Modules.Maestros.Ubicaciones.Services
{
    public class UbicacionService : IUbicacionService
    {
        private readonly IUbicacionRepository _repository;
        private readonly IStockBalanceRepository _stocks;
        private readonly IAlmacenRepository _almacenes;
        private readonly ITransactionManager _transactions;

        public UbicacionService(IUbicacionRepository repository, IStockBalanceRepository stocks,
            IAlmacenRepository almacenes, ITransactionManager transactions)
        {
            _repository = repository;
            _stocks = stocks;
            _almacenes = almacenes;
            _transactions = transactions;
        }

        public async Task<UbicacionStockDto?> ObtenerDisponibilidadPorCodigoAsync(string codigo)
        {
            if (string.IsNullOrWhiteSpace(codigo))
                throw new NegocioException("Ingresa el código de la ubicación.");

            var ubicacion = await _repository.ObtenerUbicacionPorCodigoAsync(codigo.Trim());
            if (ubicacion is null)
                return null;

            var stock = await _repository.ListarStockPorUbicacionAsync(ubicacion.IdUbicacion);
            return new UbicacionStockDto
            {
                IdUbicacion = ubicacion.IdUbicacion,
                CodigoUbicacion = ubicacion.Codigo,
                NombreUbicacion = ubicacion.Nombre ?? string.Empty,
                Activa = ubicacion.Activo,
                IdAlmacen = ubicacion.IdAlmacen,
                NombreAlmacen = ubicacion.Almacen?.Nombre ?? string.Empty,
                Productos = stock.Select(item => new ProductoEnUbicacionDto
                {
                    IdProducto = item.IdProducto,
                    CodigoProducto = item.Producto!.Codigo,
                    NombreProducto = item.Producto.Nombre,
                    Stock = item.CantidadActual
                }).ToList()
            };
        }
        public async Task<bool> ActualizarAsync(int id, ActualizarUbicacionDto dto)
        {
            bool actualizado = false;
            await _transactions.ExecuteSerializableAsync(async _ =>
            {
                var ubicacion = await _repository.ObtenerUbicacionPorIdAsync(id);
                if (ubicacion is null)
                    return;

                var codigo = dto.Codigo?.Trim();
                if (string.IsNullOrWhiteSpace(codigo))
                    throw new NegocioException("El código de la ubicación no puede ser nulo o vacío.");

                var existente = await _repository.ObtenerUbicacionPorCodigoAsync(codigo);
                if (existente != null && existente.IdUbicacion != id)
                    throw new NegocioException($"Ya existe una ubicación con el código '{codigo}'.");

                int almacenAnterior = ubicacion.IdAlmacen;
                bool cambiaAlmacen = dto.IdAlmacen != almacenAnterior;
                bool cambiaUso = cambiaAlmacen || !dto.Activo || dto.EsUbicacionDespacho != ubicacion.EsUbicacionDespacho;
                if (cambiaUso && (await _repository.TieneGuiaAsignadaAsync(id) ||
                                  await _repository.TieneDespachosEnCursoAsync(id)))
                    throw new NegocioException("La ubicación está asociada a una guía pendiente o en proceso.");

                List<StockUbicacion> saldos = [];
                if (cambiaAlmacen)
                {
                    var destino = await _almacenes.ObtenerAlmacenPorIdAsync(dto.IdAlmacen);
                    if (destino?.Activo != true)
                        throw new NegocioException("El almacén de destino no existe o está inactivo.");

                    saldos = await _repository.ListarSaldosUbicacionAsync(id);
                    foreach (var saldo in saldos)
                    {
                        var stockAnterior = (await _stocks.ObtenerStockAlmacenAsync(almacenAnterior, saldo.IdProducto)).FirstOrDefault();
                        if (stockAnterior is null)
                            throw new NegocioException($"Falta el saldo del producto {saldo.IdProducto} en el almacén de origen. Revisa la consistencia del inventario.");
                        if (stockAnterior.StockComprometido > 0)
                            throw new NegocioException($"No se puede cambiar de almacén. El producto {saldo.IdProducto} tiene stock comprometido en el almacén de origen.");
                    }
                }

                ubicacion.Codigo = codigo;
                ubicacion.Nombre = dto.Nombre?.Trim();
                ubicacion.Activo = dto.Activo;
                ubicacion.EsUbicacionDespacho = dto.EsUbicacionDespacho;
                ubicacion.FchModificacion = DateTimeText.From(DateTime.Now);
                ubicacion.IdAlmacen = dto.IdAlmacen;
                await _repository.ActualizarUbicacionAsync(ubicacion);

                if (cambiaAlmacen)
                {
                    foreach (var saldo in saldos)
                    {
                        await SincronizarSaldoAlmacenAsync(almacenAnterior, saldo.IdProducto);
                        await SincronizarSaldoAlmacenAsync(dto.IdAlmacen, saldo.IdProducto);
                    }
                }
                actualizado = true;
            });
            return actualizado;
        }

        private async Task SincronizarSaldoAlmacenAsync(int idAlmacen, int idProducto)
        {
            // La ubicación ya cambió de almacén dentro de la misma transacción.
            long total = await _stocks.ObtenerTotalUbicadoAsync(idAlmacen, idProducto);
            var saldo = (await _stocks.ObtenerStockAlmacenAsync(idAlmacen, idProducto)).FirstOrDefault();
            int comprometido = saldo?.StockComprometido ?? 0;
            if (total < comprometido || total > int.MaxValue)
                throw new NegocioException($"El saldo del producto {idProducto} en el almacén {idAlmacen} es inconsistente. Revisa el inventario.");

            string fecha = DateTimeText.From(DateTime.Now);
            if (saldo is null)
            {
                await _stocks.CrearSaldoAlmacenAsync(new StockAlmacen
                {
                    IdAlmacen = idAlmacen, IdProducto = idProducto, StockActual = (int)total,
                    StockComprometido = comprometido, StockDisponible = (int)total - comprometido,
                    FechaUltimoRegitro = fecha
                });
            }
            else
            {
                saldo.StockActual = (int)total;
                saldo.StockDisponible = (int)total - comprometido;
                saldo.FechaUltimoRegitro = fecha;
                await _stocks.ActualizarSaldoAlmacenAsync(saldo);
            }
        }
        public async Task<UbicacionDto> CrearUbicacionAsync(CrearUbicacionDto dto)
        {
            var codigo = dto.Codigo.Trim();

            var ubicacionExistente = await _repository.ObtenerUbicacionPorCodigoAsync(codigo);
        
            if(ubicacionExistente != null)
                throw new  NegocioException($"Ya existe una ubicación con el código '{codigo}'.");

            var ubicacion = new Ubicacion
            {
                Codigo = codigo,
                Nombre = dto.Nombre?.Trim(),
                Activo = dto.Activo,
                EsUbicacionDespacho = dto.EsUbicacionDespacho,
                FchRegistro = ProyectoAW.Infrastructure.Data.DateTimeText.From(DateTime.Now),
                IdAlmacen = dto.IdAlmacen
            };

            await _repository.CrearUbicacionAsync(ubicacion);

            return new UbicacionDto
            {
                IdUbicacion = ubicacion.IdUbicacion,
                Codigo = ubicacion.Codigo,
                Nombre = ubicacion.Nombre,
                Activo = ubicacion.Activo,
                IdAlmacen = ubicacion.IdAlmacen,
                NombreAlmacen = ubicacion.Almacen?.Nombre ?? string.Empty,
                EsUbicacionDespacho = ubicacion.EsUbicacionDespacho
            };
        }

    

        public async Task<List<UbicacionDto>> ObtenerUbicacionesAsync()
        {
            var ubicaciones = await _repository.ListarUbicacionesAsync();
            return ubicaciones.Select(u => new UbicacionDto
            {
                IdUbicacion = u.IdUbicacion,
                Codigo = u.Codigo,
                Nombre = u.Nombre,
                Activo = u.Activo,
                IdAlmacen = u.IdAlmacen,
                NombreAlmacen = u.Almacen?.Nombre ?? string.Empty,
                EsUbicacionDespacho = u.EsUbicacionDespacho
            }).ToList();

        }

        //public async Task<List<UbicacionDto>> ObtenerUbicacionesAsync(int? idAlmacen, bool soloActivas)
        //{
        //    var ubicaciones = await _repository.ListarUbicacionesAsync(idAlmacen, soloActivas);
        //    return ubicaciones.Select(u => new UbicacionDto { IdUbicacion = u.IdUbicacion, Codigo = u.Codigo, Descripcion = u.Descripcion, Activo = u.Activo, EsUbicacionDespacho = u.EsUbicacionDespacho, IdAlmacen = u.IdAlmacen }).ToList();
        //}

        public async Task<UbicacionDto?> ObtenerUbicacionPorCodigoAsync(string codigo)
        {
            var ubicacion = await _repository.ObtenerUbicacionPorCodigoAsync(codigo);

            if (ubicacion == null)
                throw new NegocioException($"No se encontró la ubicación con código {codigo}.");

            return new UbicacionDto
            {
                IdUbicacion = ubicacion.IdUbicacion,
                Codigo = ubicacion.Codigo,
                Nombre = ubicacion.Nombre,
                Activo = ubicacion.Activo,
                IdAlmacen = ubicacion.IdAlmacen,
                EsUbicacionDespacho = ubicacion.EsUbicacionDespacho
            };
        }

        public async Task<UbicacionDto?> ObtenerUbicacionPorIdAsync(int id)
        {
            var ubicacion = await _repository.ObtenerUbicacionPorIdAsync(id);

            if(ubicacion == null)
                throw new NegocioException($"No se encontró la ubicación con ID {id}.");
            return new UbicacionDto
            {
                IdUbicacion = ubicacion.IdUbicacion,
                Codigo = ubicacion.Codigo,
                Nombre = ubicacion.Nombre,
                Activo = ubicacion.Activo,
                IdAlmacen = ubicacion.IdAlmacen,
                EsUbicacionDespacho = ubicacion.EsUbicacionDespacho
            };

        }

        public async Task EliminarAsync(int idEliminar)
        {
            var ubicaciones = await _repository.ObtenerUbicacionPorIdAsync(idEliminar);
            // falta validar que no se pueda eliminar la ubicacion cuando no tenga stocks 

            if (ubicaciones == null)
                throw new NegocioException("La ubicacion no fue encontrada");

            if (await _repository.TieneGuiaAsignadaAsync(idEliminar))
                throw new NegocioException("No se puede eliminar la ubicación porque está asociada a una guía pendiente o en proceso.");

            await _repository.UbicacionEliminarAsync(ubicaciones);
        }

        public async Task<UbicacionDto?> ComprobarUbicacionPerteneceAlmacenAsync(string codUbicacion, int idAlmacen)
        {
            var ubicacion = await _repository.ComprobarUbicacionPerteneceAlmacenAsync(codUbicacion, idAlmacen);

            if (ubicacion == null)
                return null;
                //throw new NegocioException($"La ubicación con código {codUbicacion} no pertenece al almacén con ID {idAlmacen}.");

            return new UbicacionDto
            {
                IdUbicacion = ubicacion.IdUbicacion,
                Codigo = ubicacion.Codigo,
                Nombre = ubicacion.Nombre,
                Activo = ubicacion.Activo,
                IdAlmacen = ubicacion.IdAlmacen,
                EsUbicacionDespacho = ubicacion.EsUbicacionDespacho
            };
        }
    }
}

