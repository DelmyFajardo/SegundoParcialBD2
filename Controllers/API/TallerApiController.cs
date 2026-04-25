using Microsoft.AspNetCore.Mvc;
using TallerMecanico.Web.Services;
using TallerMecanico.Web.Models;

namespace TallerMecanico.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class TallerApiController : ControllerBase
    {
        private readonly ITallerServices _service;
        public TallerApiController(ITallerServices service) => _service = service;

        [HttpGet("ordenes/{placa}")]
        public async Task<IActionResult> GetOrdenes(string placa) => Ok(await _service.GetOrdenesPorPlaca(placa));

        [HttpGet("marcas")]
        public async Task<IActionResult> GetMarcas(DateTime inicio, DateTime fin) => Ok(await _service.GetMarcasMasAtendidas(inicio, fin));

        [HttpGet("material-utilizado")]
        public async Task<ActionResult<MaterialUtilizado>> GetMaterial(int sucursal, DateTime inicio, DateTime fin)
        {
            var result = await _service.GetMaterialMasUtilizado(sucursal, inicio, fin);
            return Ok(result);
        }

        [HttpGet("ventas-sucursales")]
        public async Task<ActionResult<List<SucursalVentas>>> GetVentas(DateTime inicio, DateTime fin)
        {
            var result = await _service.GetSucursalMasVentas(inicio, fin);
            return Ok(result);
        }

        [HttpGet("ventas-detalladas")]
        public async Task<IActionResult> GetVentasDetalladas(DateTime inicio, DateTime fin) 
            => Ok(await _service.GetVentasDetalladas(inicio, fin));

        [HttpGet("ventas-region")]
        public async Task<IActionResult> GetVentasRegion(DateTime inicio, DateTime fin) 
            => Ok(await _service.GetVentasPorRegion(inicio, fin));

        [HttpGet("ventas-marca-linea")]
        public async Task<IActionResult> GetVentasMarcaLinea(DateTime inicio, DateTime fin) 
            => Ok(await _service.GetVentasPorMarcaLinea(inicio, fin));

        [HttpGet("producto-mas-utilizado-periodo")]
        public async Task<IActionResult> GetProductoTop(DateTime inicio, DateTime fin) 
            => Ok(await _service.GetProductoMasUtilizado(inicio, fin));
    }


}