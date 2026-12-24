namespace ProyectoAW.Modules.Maestros.Almacenes.DTOs.Responses
{
    public class AlmacenDTO
    {
        public int IdAlmacen { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string? Nombre { get; set; }
        public bool Activo { get; set; } = true;

        public string FchRegistro { get; set; } = string.Empty;

    }
}
