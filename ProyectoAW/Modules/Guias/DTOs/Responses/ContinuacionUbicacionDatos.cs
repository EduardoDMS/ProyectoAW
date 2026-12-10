namespace ProyectoAW.Modules.Guias.DTOs.Responses
{
    public class ContinuacionUbicacionDatos
    {
        public int IdProducto { get; init; }
        public string CodProducto { get; init; } = string.Empty;
        public string NombreProducto { get; init; } = string.Empty;
        public decimal CantidadRecibida { get; init; }
        public decimal CantidadUbicada { get; init; }
        public decimal CantidadPendiente { get; init; }
        public List<UbicacionRecepcionDatos> Ubicaciones { get; init; } = new();
    }
}
