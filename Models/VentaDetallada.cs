namespace TallerMecanico.Web.Models {
    public class VentaDetallada {
        public string Taller { get; set; }
        public string Sucursal { get; set; }
        public string TipoCliente { get; set; }
        public string Mes { get; set; }
        public decimal VentaTotal { get; set; }
    }
}