using ProyectoAW.Modules.Maestros.Ubicaciones.Entities;

namespace ProyectoAW.Modules.Stocks.Entities;

public sealed class AsignacionDespachoSalidaGuia
{
    public int IdAsignacionDespachoSalidaGuia { get; set; }
    public long IdLecturaGuia { get; set; }
    public int IdUbicacionDespacho { get; set; }
    public int Cantidad { get; set; }
    public LecturaGuia? Lectura { get; set; }
    public Ubicacion? UbicacionDespacho { get; set; }
}
