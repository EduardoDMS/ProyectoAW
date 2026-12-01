namespace ProyectoAW.Modules.Guias.DTOs.Responses
{
    public class ResumenGuiasDto
    {
        public int Pendientes { get; set; }
        public int EnProceso { get; set; }
        public int Atendidas { get; set; }
        public int Canceladas { get; set; }
        public int Total { get; set; }

        // Para Recepcion y Despacho
        public int TotalEntradas { get; set; }
        public int TotalSalidas { get; set; }
    }
}
