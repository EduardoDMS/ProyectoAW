using ProyectoAW.Infraestructure.RP;
using ProyectoAW.Infrastructure.Data;
using ProyectoAW.Modules.Dashboard.Repositories;
using ProyectoAW.Modules.Maestros.Almacenes.DTOs.Responses;
using ProyectoAW.Modules.Maestros.Estados.Entities;
using ProyectoAW.Modules.Maestros.Operaciones.Entities;
using System.Globalization;

namespace ProyectoAW.Modules.Dashboard.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IDashboardRepository _repository;
       
        public DashboardService(IDashboardRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<AlmacenItemDto>> ListarAlmacenesActivosAsync()
        {
            return await _repository.ListarAlmacenesActivosAsync();
        }

        public async Task<AlmacenDetalleDto> ObtenerDetalleAlmacenAsync(int idAlmacen)
        {
            var almacen = await _repository.ObtenerAlmacenActivoAsync(idAlmacen)
                ?? throw new NegocioException("El almacen no existe o esta inactivo");

            var ubicaciones = await _repository.ListarUbicacionesActivasAsync(idAlmacen);
            var productos = await _repository.ListarStockProductosAsync(idAlmacen);
            var conteos = await _repository.ContarGuiasAtendidasPorTipoAsync(idAlmacen);

            var entradas = conteos.GetValueOrDefault(TipoOperacionGuiaIds.Entrada);
            var salidas = conteos.GetValueOrDefault(TipoOperacionGuiaIds.Salida);

            return new AlmacenDetalleDto
            {
                IdAlmacen = almacen.IdAlmacen,
                Codigo = almacen.Codigo,
                Nombre = almacen.Nombre,
                GuiasAtendidasEntrada = entradas,
                GuiasAtendidasSalida = salidas,
                TotalGuiasAtendidas = entradas + salidas,
                Ubicaciones = ubicaciones,
                Productos = productos
            };
        }

        public async Task<GuiasEstancadasDto> ObtenerGuiasEstancadasAsync(int horas)
        {
            var ahora = DateTime.Now;
            var limite = DateTimeText.From(ahora.AddHours(-horas));
            var guias = await _repository.ListarGuiasEstancadasAsync(limite);

            var idsOperadores = guias
                .Select(g => g.IdUsuarioOperador ?? g.IdUsuarioModificacion)
                .Where(id => id.HasValue)
                .Select(id => id!.Value)
                .Distinct()
                .ToList();
            var nombres = idsOperadores.Count == 0
                ? new Dictionary<int, string>()
                : await _repository.ObtenerNombresUsuariosAsync(idsOperadores);

            return new GuiasEstancadasDto
            {
                HorasUmbral = horas,
                Total = guias.Count,
                Guias = guias.Select(g =>
                {
                    var idOperador = g.IdUsuarioOperador ?? g.IdUsuarioModificacion;
                    return new GuiaEstancadaDto
                    {
                        IdGuia = g.IdGuia,
                        NumeroGuia = g.NumeroGuia,
                        TipoOperacion = g.TipoOperacion.Nombre,
                        Almacen = g.IdTipoOperacionGuia == TipoOperacionGuiaIds.Entrada
                            ? g.AlmacenDestino?.Nombre
                            : g.AlmacenOrigen?.Nombre,
                        Operador = idOperador.HasValue ? nombres.GetValueOrDefault(idOperador.Value) : null,
                        FechaTomada = g.FechaActualizada ?? string.Empty,
                        HorasEnProceso = DateTime.TryParse(g.FechaActualizada, CultureInfo.InvariantCulture,
                                             DateTimeStyles.None, out var tomada)
                            ? Math.Round((ahora - tomada).TotalHours, 1)
                            : null
                    };
                }).ToList()
            };
        }

        public async Task<MovimientosPorDiaDto> ObtenerMovimientosPorDiaAsync(int dias, int? idAlmacen)
        {
            var inv = CultureInfo.InvariantCulture;
            var desde = DateTime.Today.AddDays(-(dias - 1));
            var filas = await _repository.ListarMovimientoPorDiaAsync(desde.ToString("yyyy-MM-dd", inv), idAlmacen);
            var porFecha = filas.ToDictionary(f => f.Fecha);

            // Rellena con ceros los días sin movimientos para que el gráfico sea continuo.
            var detalle = Enumerable.Range(0, dias).Select(i =>
            {
                var fecha = desde.AddDays(i).ToString("yyyy-MM-dd", inv);
                porFecha.TryGetValue(fecha, out var fila);
                return new MovimientoDiaDto
                {
                    Fecha = fecha,
                    Entradas = fila?.Entradas ?? 0,
                    Salidas = fila?.Salidas ?? 0
                };
            }).ToList();

            return new MovimientosPorDiaDto
            {
                Dias = dias,
                IdAlmacen = idAlmacen,
                TotalEntradas = detalle.Sum(d => d.Entradas),
                TotalSalidas = detalle.Sum(d => d.Salidas),
                Detalle = detalle
            };
        }

        public async Task<GuiasVencidasDto> ListarUltimas10GuiasExcedidas()
        {
            var hoy = DateTime.Today;
            var inicioHoy = hoy.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            var guias = await _repository.ListarGuiasVencidasAsync(inicioHoy, 10);
            var total = await _repository.ContarGuiasVencidasAsync(inicioHoy);

            return new GuiasVencidasDto
            {
                Total = total,
                Guias = guias.Select(g => new GuiaVencidaDto
                {
                    IdGuia = g.IdGuia,
                    NumeroGuia = g.NumeroGuia,
                    TipoOperacion = g.TipoOperacion.Nombre,
                    Motivo = g.Motivo?.NombreMotivo ?? string.Empty,
                    Almacen = g.IdTipoOperacionGuia == TipoOperacionGuiaIds.Entrada
                        ? g.AlmacenDestino?.Nombre
                        : g.AlmacenOrigen?.Nombre,
                    FechaProgramada = g.FechaProgramada,
                    DiasAtraso = DateTime.TryParse(g.FechaProgramada, CultureInfo.InvariantCulture,
                                     DateTimeStyles.None, out var fecha)
                        ? (int)(hoy - fecha.Date).TotalDays
                        : null
                }).ToList()
            };
        }

        public async Task<AlmacenGuiasDto> ObtenerGuiasAlmacenAsync(int idAlmacen, int top)
        {
            if (idAlmacen <= 0)
                throw new NegocioException("Selecciona un almacén válido.");

            var idEstado = EstadoGuiasIds.Pendiente;
            var guias = await _repository.ListarUltimasGuiasAlmacenAsync(idAlmacen, idEstado, top);
            var productos = await _repository.ListarProductosPlanificadosAlmacenAsync(idAlmacen, idEstado);

            return new AlmacenGuiasDto
            {
                IdAlmacen = idAlmacen,
                TotalEntradas = guias.Count(g => g.IdTipoOperacionGuia == TipoOperacionGuiaIds.Entrada),
                TotalSalidas = guias.Count(g => g.IdTipoOperacionGuia == TipoOperacionGuiaIds.Salida),
                Productos = productos,
                Guias = guias.Select(g => new GuiaAlmacenDto
                {
                    IdGuia = g.IdGuia,
                    NumeroGuia = g.NumeroGuia,
                    IdTipoOperacionGuia = g.IdTipoOperacionGuia,
                    TipoOperacion = g.TipoOperacion.Nombre,
                    Motivo = g.Motivo?.NombreMotivo ?? string.Empty,
                    Estado = g.Estado.Nombre,
                    FechaProgramada = g.FechaProgramada,
                    Detalles = g.Detalles.Select(d => new DetalleDashboardDto
                    {
                        IdProducto = d.IdProducto,
                        CodProducto = d.Producto.Codigo,
                        Producto = d.Producto.Nombre,
                        Cantidad = d.Cantidad
                    }).ToList()
                }).ToList()
            };
        }
    }
}
