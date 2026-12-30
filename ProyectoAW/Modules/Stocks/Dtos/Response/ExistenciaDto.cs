namespace ProyectoAW.Modules.Stocks.Dtos.Response
{
    public class ExistenciaDto
    {
        public int IdAlmacen { get; set; }
        public int IdProducto { get; set; }
        public string CodigoProducto { get; set; } = string.Empty;
        public string NombreProducto { get; set; } = string.Empty;
        public int IdUbicacion { get; set; }
        public string CodigoUbicacion { get; set; } = string.Empty;
        public string UnidadMedida { get; set; } = string.Empty;
        public int CantidadUbicacion { get; set; }
        public int? StockActual { get; set; }
        public int? StockComprometido { get; set; }
        public int? StockDisponible { get; set; }
        public string FechaUltimoRegistro { get; set; } = string.Empty;
    }
}
