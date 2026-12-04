namespace ProyectoAW.Modules.Maestros.Productos.DTOs.Responses
{
    public class ProductoXcodigoDto
    {
        public int IdProducto { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Codigo { get; set; } = string.Empty;
        public bool Activo { get; set; } 
        public int IdUnidadMedida { get; set; }
        //public string NombreUnidadMedida { get; set; } = string.Empty;
        public string CodigoUniMedida { get; set; } = string.Empty;

    }
}
