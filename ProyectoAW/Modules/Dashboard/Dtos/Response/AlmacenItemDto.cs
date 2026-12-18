namespace ProyectoAW.Modules.Maestros.Almacenes.DTOs.Responses
{
    // primer intento en hacer el dashboard orientado a almacenes :D
    public class AlmacenItemDto
    {
        public int IdAlmacen { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
    }

    public class UbicacionAlmacenDto
    {
        public int IdUbicacion { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string? Nombre { get; set; } 
    }

    public class StockProductoAlmacenDto
    {
        public int IdProducto { get; set; }
        public string CodProducto { get; set; } = string.Empty;
        public string Producto { get; set; } = string.Empty;
        public int StockActual { get; set; }
        public int StockComprometido { get; set; }
        public int StockDisponible { get;set; }
    }

    public class AlmacenDetalleDto
    {
        public int IdAlmacen { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public int GuiasAtendidasEntrada { get; set; } 
        public int GuiasAtendidasSalida { get; set; }
        public int TotalGuiasAtendidas { get; set; }
        public List<UbicacionAlmacenDto> Ubicaciones { get; set; } = new();
        public List<StockProductoAlmacenDto> Productos { get; set; } = new();
    }


    // segunda parte

    public class GuiaEstancadaDto
    {
        public int IdGuia { get; set; }
        public string NumeroGuia { get; set; } = string.Empty;
        public string TipoOperacion { get; set; } = string.Empty;
        public string? Almacen { get; set; }
        public string? Operador { get; set; }
        public string FechaTomada { get; set; } = string.Empty;
        public double? HorasEnProceso { get; set; }
    }

    public class GuiasEstancadasDto
    {
        public int HorasUmbral { get; set; }
        public int Total { get; set; }
        public List<GuiaEstancadaDto> Guias { get; set; } = new();
    }

    public class MovimientoDiaDto
    {
        public string Fecha { get; set; } = string.Empty;
        public int Entradas { get; set; }
        public int Salidas { get; set; }
    }

    public class MovimientosPorDiaDto
    {
        public int Dias { get; set; }
        public int? IdAlmacen { get; set; }
        public int TotalEntradas { get; set; }
        public int TotalSalidas { get; set; }
        public List<MovimientoDiaDto> Detalle { get; set; } = new();
    }


    // tercera parte: guías vencidas y guías por almacén

    public class GuiaVencidaDto
    {
        public int IdGuia { get; set; }
        public string NumeroGuia { get; set; } = string.Empty;
        public string TipoOperacion { get; set; } = string.Empty;
        public string Motivo { get; set; } = string.Empty;
        public string? Almacen { get; set; }
        public string FechaProgramada { get; set; } = string.Empty;
        public int? DiasAtraso { get; set; }
    }

    public class GuiasVencidasDto
    {
        public int Total { get; set; }
        public List<GuiaVencidaDto> Guias { get; set; } = new();
    }

    public class DetalleDashboardDto
    {
        public int IdProducto { get; set; }
        public string CodProducto { get; set; } = string.Empty;
        public string Producto { get; set; } = string.Empty;
        public decimal Cantidad { get; set; }
    }

    public class GuiaAlmacenDto
    {
        public int IdGuia { get; set; }
        public string NumeroGuia { get; set; } = string.Empty;
        public int IdTipoOperacionGuia { get; set; }
        public string TipoOperacion { get; set; } = string.Empty;
        public string Motivo { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public string FechaProgramada { get; set; } = string.Empty;
        public List<DetalleDashboardDto> Detalles { get; set; } = new();
    }

    public class ProductoPlanificadoDto
    {
        public int IdProducto { get; set; }
        public string CodProducto { get; set; } = string.Empty;
        public string Producto { get; set; } = string.Empty;
        public decimal CantidadEntrada { get; set; }
        public decimal CantidadSalida { get; set; }
    }

    public class AlmacenGuiasDto
    {
        public int IdAlmacen { get; set; }
        public int TotalEntradas { get; set; }
        public int TotalSalidas { get; set; }
        public List<GuiaAlmacenDto> Guias { get; set; } = new();
        public List<ProductoPlanificadoDto> Productos { get; set; } = new();
    }
}
