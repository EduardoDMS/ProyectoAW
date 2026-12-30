using ProyectoAW.Modules.Maestros.Productos.Entities;
using ProyectoAW.Modules.Maestros.Ubicaciones.Entities;

namespace ProyectoAW.Modules.Stocks.Entities;

public class DetalleTrasladoUbicacion
{
    public int IdDetalleTraslado { get; set; }
    public int IdPreparacionTraslado { get; set; }
    public int IdProducto { get; set; }
    public int IdUbicacionOrigen { get; set; }
    public int Cantidad { get; set; }
    public PreparacionTrasladoUbicacion? Preparacion { get; set; }
    public Producto? Producto { get; set; }
    public Ubicacion? UbicacionOrigen { get; set; }
    public List<DestinoTrasladoUbicacion> Destinos { get; set; } = [];
}

public class DestinoTrasladoUbicacion
{
    public int IdDestinoTraslado { get; set; }
    public int IdDetalleTraslado { get; set; }
    public int IdUbicacionDestino { get; set; }
    public int Cantidad { get; set; }
    public DetalleTrasladoUbicacion? Detalle { get; set; }
    public Ubicacion? UbicacionDestino { get; set; }
}
