namespace ProyectoAW.Modules.Guias.DTOs.Responses
{
    public class UbicacionRecepcionDatos
    {
        public int IdUbicacion { get; init; }
        public string CodigoUbicacion { get; init; } = string.Empty;
        public string NombreUbicacion { get; init; } = string.Empty;
        public decimal CantidadUbicada { get; init; }
    }
}
