using ProyectoAW.Modules.Maestros.Ubicaciones.Entities;

namespace ProyectoAW.Modules.Stocks.Entities;

public class UbicacionRecepcionGuia
{
    public int IdUbicacionRecepcionGuia { get; set; }
    public int IdRecepcionProductoGuia { get; set; }
    public int IdUbicacionDestino { get; set; }
    public int Cantidad { get; set; }

    public RecepcionProductoGuia? RecepcionProducto { get; set; }
    public Ubicacion? UbicacionDestino { get; set; }
}
