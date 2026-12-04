using ProyectoAW.Modules.Guias.Entities;
using ProyectoAW.Modules.Maestros.Productos.Entities;
using ProyectoAW.Modules.Seguridad.Usuarios.Entitites;

namespace ProyectoAW.Modules.Stocks.Entities;

public class RecepcionProductoGuia
{
    public int IdRecepcionProductoGuia { get; set; }
    public int IdGuia { get; set; }
    public int IdProducto { get; set; }
    public int IdUsuarioOperador { get; set; }
    public int CantidadRecibida { get; set; }
    public string CodigoLeido { get; set; } = string.Empty;
    public bool EsProductoExtra { get; set; }
    public string? MotivoProductoExtra { get; set; }
    public string? Lote { get; set; }
    public string? Serie { get; set; }
    public string? Observacion { get; set; }
    public string FechaRegistroUtc { get; set; } = ProyectoAW.Infrastructure.Data.DateTimeText.From(DateTime.Now);

    public Guia? Guia { get; set; }
    public Producto? Producto { get; set; }
    public Usuario? UsuarioOperador { get; set; }
    public ICollection<UbicacionRecepcionGuia> Ubicaciones { get; set; } = new List<UbicacionRecepcionGuia>();
}
