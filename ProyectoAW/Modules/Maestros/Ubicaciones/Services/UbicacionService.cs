using ProyectoAW.Modules.Maestros.Ubicaciones.DTOs.Requests;
using ProyectoAW.Modules.Maestros.Ubicaciones.DTOs.Responses;
using ProyectoAW.Modules.Maestros.Ubicaciones.Repositories;
using ProyectoAW.Modules.Maestros.Ubicaciones.Entities;
using ProyectoAW.Infraestructure.RP;


namespace ProyectoAW.Modules.Maestros.Ubicaciones.Services
{
    public class UbicacionService : IUbicacionService
    {
        private readonly IUbicacionRepository _repository;

        public UbicacionService(IUbicacionRepository repository)
        {
            _repository = repository;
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
            var ubicacion = await _repository.ObtenerUbicacionPorIdAsync(id);
            
            if(ubicacion == null)
                return false;
            // ya todos los services cumplen la la lavor de proteger en caso se ingrese un codigo que ya existe en otra ubicacion, por lo que no es necesario validar aqui, pero si se puede validar que el codigo no sea nulo o vacio
            var codigo = dto.Codigo.Trim();

            if(string.IsNullOrEmpty(codigo))
                throw new NegocioException("El código de la ubicación no puede ser nulo o vacío.");

            var ubicacionConElMismoCodigo = await _repository.ObtenerUbicacionPorCodigoAsync(codigo);
            if(ubicacionConElMismoCodigo != null && ubicacionConElMismoCodigo.IdUbicacion != id)
            {
                throw new NegocioException($"Ya existe una ubicación con el código '{codigo}'.");
            }

            ubicacion.Codigo = codigo;
            ubicacion.Nombre = dto.Nombre?.Trim();
            ubicacion.Activo = dto.Activo;
            ubicacion.FchModificacion = ProyectoAW.Infrastructure.Data.DateTimeText.From(DateTime.Now);
            ubicacion.IdAlmacen = dto.IdAlmacen;

            await _repository.ActualizarUbicacionAsync(ubicacion);

            return true;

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
                EsUbicacionDespacho = ubicacion.UbicacionesDespacho.Any(x => x.IdAlmacen == ubicacion.IdAlmacen)
            };
        }

        public async Task<bool> CambiarEstadoAsync(int id, bool activo)
        {
            var ubicacion = await _repository.ObtenerUbicacionPorIdAsync(id);
            
            if (ubicacion == null)
                throw new NegocioException($"No se encontró la ubicación con ID {id}.");

            ubicacion.Activo = activo;
            ubicacion.FchModificacion = ProyectoAW.Infrastructure.Data.DateTimeText.From(DateTime.Now);// estaria buena evaluar aqui el cambio tambien de fecha

            await _repository.ActualizarUbicacionAsync(ubicacion);
            return true;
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
                EsUbicacionDespacho = u.UbicacionesDespacho.Any(x => x.IdAlmacen == u.IdAlmacen)
            }).ToList();

        }

        //public async Task<List<UbicacionDto>> ObtenerUbicacionesAsync(int? idAlmacen, bool soloActivas)
        //{
        //    var ubicaciones = await _repository.ListarUbicacionesAsync(idAlmacen, soloActivas);
        //    return ubicaciones.Select(u => new UbicacionDto { IdUbicacion = u.IdUbicacion, Codigo = u.Codigo, Descripcion = u.Descripcion, Activo = u.Activo, EsUbicacionDespacho = u.UbicacionesDespacho.Any(x => x.IdAlmacen == u.IdAlmacen), IdAlmacen = u.IdAlmacen }).ToList();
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
                EsUbicacionDespacho = ubicacion.UbicacionesDespacho.Any(x => x.IdAlmacen == ubicacion.IdAlmacen)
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
                EsUbicacionDespacho = ubicacion.UbicacionesDespacho.Any(x => x.IdAlmacen == ubicacion.IdAlmacen)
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
                EsUbicacionDespacho = ubicacion.UbicacionesDespacho.Any(x => x.IdAlmacen == ubicacion.IdAlmacen)
            };
        }
    }
}

