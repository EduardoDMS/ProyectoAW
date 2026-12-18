namespace ProyectoAW.Modules.Maestros.Ubicaciones.DTOs.Responses;

public class UbicacionStockDto
{
    public int IdUbicacion { get; set; }
    public string CodigoUbicacion { get; set; } = string.Empty;
    public string NombreUbicacion { get; set; } = string.Empty;
    public bool Activa { get; set; }
    public int IdAlmacen { get; set; }
    public string NombreAlmacen { get; set; } = string.Empty;
    public List<ProductoEnUbicacionDto> Productos { get; set; } = new();
}

public class ProductoEnUbicacionDto
{
    public int IdProducto { get; set; }
    public string CodigoProducto { get; set; } = string.Empty;
    public string NombreProducto { get; set; } = string.Empty;
    public int Stock { get; set; }
}
