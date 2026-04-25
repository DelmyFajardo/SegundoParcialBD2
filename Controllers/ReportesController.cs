using Microsoft.AspNetCore.Mvc;
using TallerMecanico.Web.Models;  
using TallerMecanico.Web.Services;


namespace TallerMecanico.Controllers
{
    public class ReportesController : Controller
    {
        private readonly ITallerServices _service;
        public ReportesController(ITallerServices service) => _service = service;

            public async Task<IActionResult> Marcas(DateTime? inicio, DateTime? fin)
            {
                var model = (inicio.HasValue && fin.HasValue) 
                    ? await _service.GetMarcasMasAtendidas(inicio.Value, fin.Value) 
                    : new List<TallerMecanico.Web.Models.MarcaAtendida>();
                return View(model);
            }

            public async Task<IActionResult> Ordenes(string placa)
            {
                var model = !string.IsNullOrEmpty(placa) 
                    ? await _service.GetOrdenesPorPlaca(placa) 
                    : new List<TallerMecanico.Web.Models.OrdenAbierta>();
                return View(model);
            }

            public async Task<IActionResult> Materiales(int? sucursal, DateTime? inicio, DateTime? fin)
            {
            var model = (sucursal.HasValue && inicio.HasValue && fin.HasValue)
                ? await _service.GetMaterialMasUtilizado(sucursal.Value, inicio.Value, fin.Value)
                    : null;

                return View(model);
            }

            public async Task<IActionResult> Ventas(DateTime? inicio, DateTime? fin)
            {
                var model = (inicio.HasValue && fin.HasValue)
                    ? await _service.GetSucursalMasVentas(inicio.Value, fin.Value)
                    : new List<TallerMecanico.Web.Models.SucursalVentas>();

                return View(model);
            }

            public async Task<IActionResult> VentasDetalladas(DateTime? inicio, DateTime? fin)
            {
                var model = (inicio.HasValue && fin.HasValue) 
                    ? await _service.GetVentasDetalladas(inicio.Value, fin.Value) 
                    : new List<VentaDetallada>();
                return View(model);
            }

            public async Task<IActionResult> VentasRegion(DateTime? inicio, DateTime? fin)
            {
                var model = (inicio.HasValue && fin.HasValue) 
                    ? await _service.GetVentasPorRegion(inicio.Value, fin.Value) 
                    : new List<VentaRegion>();
                return View(model);
            }

            public async Task<IActionResult> VentasMarcaLinea(DateTime? inicio, DateTime? fin)
            {
                var model = (inicio.HasValue && fin.HasValue) 
                    ? await _service.GetVentasPorMarcaLinea(inicio.Value, fin.Value) 
                    : new List<VentaMarcaLinea>();
                return View(model);
            }

            public async Task<IActionResult> ProductoTop(DateTime? inicio, DateTime? fin)
            {
                ProductoTop model = null;
                if (inicio.HasValue && fin.HasValue)
                {
                    model = await _service.GetProductoMasUtilizado(inicio.Value, fin.Value);
                }
                return View(model);
            }
    
        }

    }