namespace ProyectoAW.Modules.Guias.DTOs.Responses;

public class ContinuacionGuiaDatos
{
    public List<ContinuacionRecepcionDatos> Productos { get; init; } = new();
    public List<ContinuacionUbicacionDatos> Ubicaciones { get; init; } = new();
}
