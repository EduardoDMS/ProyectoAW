using Microsoft.AspNetCore.Mvc;
using ProyectoAW.Infraestructure.RP;
using ProyectoAW.Modules.Maestros.Almacenes.DTOs.Requests;
using ProyectoAW.Modules.Maestros.Almacenes.DTOs.Responses;
using ProyectoAW.Modules.Maestros.Almacenes.Entities;
using ProyectoAW.Modules.Maestros.Almacenes.Repositories;
//using ProyectoAW  .Infrastructure.Data;

namespace ProyectoAW.Modules.Maestros.Almacenes.Services
{
    public class AlmacenService : IAlmacenService
    { 
        private readonly IAlmacenRepository _repository;
        public AlmacenService(IAlmacenRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> ActualizarAsync(int id, ActualizarAlmacenDto dto)
        {
            var almacen = await _repository.ObtenerAlmacenPorIdAsync(id);

            if (almacen == null)
                throw new NegocioException("No se encontro un almacen con ese id");

            var codigo = dto.Codigo.Trim();
            await ValidarCodigoUnicoAsync(id, codigo);

            almacen.Codigo = codigo;
            almacen.Nombre = dto.Nombre?.Trim();
            almacen.Activo = dto.Activo;
            almacen.FchModificacion = ProyectoAW.Infrastructure.Data.DateTimeText.From(DateTime.Now);

            await _repository.ActualizarAlmacenAsync(almacen);
            return true;
        }

        public async Task<bool> CambiarEstadoAlmacenAsync(int id, bool activo)
        {
            var almacen = await _repository.ObtenerAlmacenPorIdAsync(id);

            /// se coloca el termino new al llamar a la clase por que se esta llamando a la clase NegocioException
            /// que es una clase personalizada para manejar excepciones de negocio en la aplicación.
            /// Al usar new, se crea una nueva instancia de la clase NegocioException con un mensaje específico que indica que no se encontró el almacén con el ID proporcionado.
            if (almacen == null)
                throw new NegocioException($"No se encontró el almacén con ID {id}.");

            almacen.Activo = activo;
            almacen.FchModificacion = ProyectoAW.Infrastructure.Data.DateTimeText.From(DateTime.Now);
            await _repository.ActualizarAlmacenAsync(almacen);

            return true;
        }
        //  // REFACTORIZAR ESTE METODO PARA QUE NO SEA TAN LARGO Y TENGA MENOS RESPONSABILIDADES
       
        public async Task<AlmacenDTO> CrearAlmacenAsync(CrearAlmacenDto dto)
        {
            var codigo = dto.Codigo.Trim();
            var almacenExistente = await _repository.ObtenerAlmacenPorCodigoAsync(codigo);

            if(almacenExistente != null)
                throw new NegocioException("El código del almacén ya existe.");

            var almacen = new Almacen
            {
                Codigo = codigo,
                Nombre = dto.Nombre?.Trim(),
                Activo = dto.Activo,
                FchRegistro = ProyectoAW.Infrastructure.Data.DateTimeText.From(DateTime.Now)
            };

            await _repository.CrearAlmacenAsync(almacen);

            return new AlmacenDTO
            {
                IdAlmacen = almacen.IdAlmacen,
                Codigo = almacen.Codigo,
                Nombre = almacen.Nombre,
                Activo = almacen.Activo,
                FchRegistro = almacen.FchRegistro
            };

        }

        public async Task EliminarAsync(int id)
        {
            var almacen = await _repository.ObtenerAlmacenPorIdAsync(id);

            if (almacen == null)
                throw new NegocioException("No se encontro un almacen con ese id");

            var ubicacionesAsociadas = await _repository.TieneUbicacionesAsociadasAsync(id);
            if (ubicacionesAsociadas)
                throw new NegocioException("No se puede eliminar aun tiene ubicaciones arraigadas a este almacen");

            await _repository.EliminarAlmacenAsync(almacen);
        }

        public async Task<List<AlmacenDTO>> ObtenerAlmacenesTodosAsync()
        {
            var almacenes = await _repository.ObtenerAlmacenesAsync();
            
            return almacenes.Select(a => new AlmacenDTO
            {
                IdAlmacen = a.IdAlmacen,
                Codigo = a.Codigo,
                Nombre = a.Nombre,
                Activo = a.Activo,
                FchRegistro = a.FchRegistro
            }).ToList();
        }

        public async Task<AlmacenDTO?> ObtenerAlmacenPorCodigoAsync(string codigo)
        {
            var almacen = await _repository.ObtenerAlmacenPorCodigoAsync(codigo);

            if (almacen == null)
                throw new NegocioException($" El almacen con el codigo solicitado {codigo} no existe.");

            return new AlmacenDTO
            {
                IdAlmacen = almacen.IdAlmacen,
                Codigo = almacen.Codigo,
                Nombre = almacen.Nombre,
                Activo = almacen.Activo,
                FchRegistro = almacen.FchRegistro
            };
        }

        public async Task<AlmacenDTO?> ObtenerAlmacenPorIdAsync(int id)
        {
             var almacen = await _repository.ObtenerAlmacenPorIdAsync(id);

            if (almacen == null)
                throw new NegocioException($"El almacen con el id de {id} no existe");

             return new AlmacenDTO
             {
                 IdAlmacen = almacen.IdAlmacen,
                 Codigo = almacen.Codigo,
                 Nombre = almacen.Nombre,
                 Activo = almacen.Activo,
                 FchRegistro = almacen.FchRegistro
             };
        }

        private async Task ValidarCodigoUnicoAsync(int idAlmacen, string codigo)
        {
            var almacenExistente = await _repository.ObtenerAlmacenPorCodigoAsync(codigo);
            if (almacenExistente is not null && almacenExistente.IdAlmacen != idAlmacen)
                throw new NegocioException("El código del almacén ya existe.");
        }

    }
}
