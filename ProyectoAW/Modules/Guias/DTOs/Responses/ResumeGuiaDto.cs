using ProyectoAW.Modules.Stocks.Dtos.Response;

namespace ProyectoAW.Modules.Guias.DTOs.Responses
{
    public class ResumeGuiaDto
    {
        public int IdGuia { get; set; }
        public string NumeroGuia { get; set; } = string.Empty;
        public int IdTipoOperacionGuia { get; set; }
    
        public IReadOnlyList<ResumenSalidaGuiaDto> ProductosSalida { get; set; }
                                    = Array.Empty<ResumenSalidaGuiaDto>();

        public IReadOnlyList<ResumenRecepcionGuiaDto> ProductosRecepcion { get; set; }
                                    = Array.Empty<ResumenRecepcionGuiaDto>();       
    }
}
