namespace TallerMecanico.Web.Models {
    public class ProductoTop {
        public int CodigoMaterial { get; set; }
        public string Material { get; set; }
        public decimal CantidadUsada { get; set; }
        public decimal CostoActual { get; set; }
        public decimal TotalVentas { get; set; }
    }
}