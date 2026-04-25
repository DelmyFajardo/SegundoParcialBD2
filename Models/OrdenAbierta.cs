using TallerMecanico.Web.Models;

namespace TallerMecanico.Web.Models
{
    public class OrdenAbierta
    {
        public string Estado { get; set; }
        public DateTime FechaOrden { get; set; }
        public int NumeroCita { get; set; }
        public int NumeroOrden { get; set; }
        public string Placa { get; set; }
    }
}