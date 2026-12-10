namespace ProyectoAW.Modules.Guias.DTOs.Responses
{
    public class ContinuacionRecepcionDatos
    {
        public int IdProducto { get; init; }
        public string CodProducto { get; init; } = string.Empty;
        public string NombreProducto { get; init; } = string.Empty;
        public decimal CantidadSolicitada { get; init; }
        public decimal CantidadRegistrada { get; init; }
        public decimal CantidadPendiente { get; init; }
    }
}
