using TallerMecanico.Web.Models;

namespace TallerMecanico.Web.Services
{
    public interface ITallerServices
    {
        Task<List<OrdenAbierta>> GetOrdenesPorPlaca(string placa);
        Task<List<MarcaAtendida>> GetMarcasMasAtendidas(DateTime inicio, DateTime fin);
        Task<MaterialUtilizado> GetMaterialMasUtilizado(int sucursal, DateTime inicio, DateTime fin);
        Task<List<SucursalVentas>> GetSucursalMasVentas(DateTime inicio, DateTime fin);
        Task<List<VentaDetallada>> GetVentasDetalladas(DateTime inicio, DateTime fin);
        Task<List<VentaRegion>> GetVentasPorRegion(DateTime inicio, DateTime fin);
        Task<List<VentaMarcaLinea>> GetVentasPorMarcaLinea(DateTime inicio, DateTime fin);
        Task<ProductoTop> GetProductoMasUtilizado(DateTime inicio, DateTime fin);
    }
}