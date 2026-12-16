namespace ProyectoAW.Modules.Maestros.Productos.DTOs.Responses;

public class ProductoDisponibilidadDto
{
    public int IdProducto { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public List<AlmacenProductoDisponibilidadDto> Almacenes { get; set; } = new();
}

public class AlmacenProductoDisponibilidadDto
{
    public int IdAlmacen { get; set; }
    public string NombreAlmacen { get; set; } = string.Empty;
    public int StockDisponible { get; set; }
    public List<UbicacionProductoDisponibilidadDto> Ubicaciones { get; set; } = new();
}

public class UbicacionProductoDisponibilidadDto
{
    public int IdUbicacion { get; set; }
    public string CodigoUbicacion { get; set; } = string.Empty;
    public string NombreUbicacion { get; set; } = string.Empty;
    public int Cantidad { get; set; }
}


