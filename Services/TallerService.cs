using Microsoft.Data.SqlClient;
using System.Data;
using TallerMecanico.Web.Models; // <-- ESTA LÍNEA ES VITAL

namespace TallerMecanico.Web.Services
{
    public class TallerService : ITallerServices
    {
        private readonly string _connectionString;

        public TallerService(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DefaultConnection");
        }

        public async Task<List<OrdenAbierta>> GetOrdenesPorPlaca(string placa)
        {
            var lista = new List<OrdenAbierta>();
            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("Ps_Ordenes_Abiertas_Por_Placa", conn) { CommandType = CommandType.StoredProcedure })
                {
                    cmd.Parameters.AddWithValue("@Placa", placa);
                    await conn.OpenAsync();
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            lista.Add(new OrdenAbierta
                            {
                                Estado = reader["Estado"].ToString(),
                                FechaOrden = Convert.ToDateTime(reader["FechaOrden"]),
                                NumeroCita = Convert.ToInt32(reader["NumeroCita"]),
                                NumeroOrden = Convert.ToInt32(reader["NumeroOrden"]),
                                Placa = reader["Placa"].ToString()
                            });
                        }
                    }
                }
            }
            return lista;
        }

        public async Task<List<MarcaAtendida>> GetMarcasMasAtendidas(DateTime inicio, DateTime fin)
        {
            var lista = new List<MarcaAtendida>();
            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("Sp_Marcas_Mas_Atendidas", conn) { CommandType = CommandType.StoredProcedure })
                {
                    cmd.Parameters.AddWithValue("@FechaInicio", inicio);
                    cmd.Parameters.AddWithValue("@FechaFin", fin);
                    await conn.OpenAsync();
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            lista.Add(new MarcaAtendida
                            {
                                Cantidad_Atenciones = Convert.ToInt32(reader["Cantidad_Atenciones"]),
                                Descripcion = reader["Descripcion"].ToString()
                            });
                        }
                    }
                }
            }
            return lista;
        }

        public async Task<MaterialUtilizado> GetMaterialMasUtilizado(int sucursal, DateTime inicio, DateTime fin)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("Sp_Material_Mas_Utilizado", conn) { CommandType = CommandType.StoredProcedure })
                {
                    cmd.Parameters.AddWithValue("@CodigoSucursal", sucursal);
                    cmd.Parameters.AddWithValue("@FechaInicio", inicio);
                    cmd.Parameters.AddWithValue("@FechaFin", fin);
                    await conn.OpenAsync();
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            return new MaterialUtilizado
                            {
                                Cantidad = Convert.ToDecimal(reader["Cantidad"]),
                                Descripcion = reader["Descripcion"].ToString()
                            };
                        }
                    }
                }
            }
            return null;
        }

        public async Task<List<SucursalVentas>> GetSucursalMasVentas(DateTime inicio, DateTime fin)
        {
            var lista = new List<SucursalVentas>();
            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("Sp_Sucursal_Con_Mas_Ventas_Mes", conn) { CommandType = CommandType.StoredProcedure })
                {
                    cmd.Parameters.AddWithValue("@FechaInicio", inicio);
                    cmd.Parameters.AddWithValue("@FechaFin", fin);
                    await conn.OpenAsync();
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            lista.Add(new SucursalVentas
                            {
                                Mes = reader["Mes"].ToString(),
                                NombreSucursal = reader["NombreSucursal"].ToString(),
                                cantidad_De_Pedido = Convert.ToInt32(reader["cantidad_De_Pedido"])
                            });
                        }
                    }
                }
            }
            return lista;
        }
        public async Task<List<VentaDetallada>> GetVentasDetalladas(DateTime inicio, DateTime fin) {
            var lista = new List<VentaDetallada>();
            using (var conn = new SqlConnection(_connectionString)) {
                using (var cmd = new SqlCommand("SP_ReporteVentasDetallado", conn) { CommandType = CommandType.StoredProcedure }) {
                    cmd.Parameters.AddWithValue("@FechaInicio", inicio);
                    cmd.Parameters.AddWithValue("@FechaFin", fin);
                    await conn.OpenAsync();
                    using (var reader = await cmd.ExecuteReaderAsync()) {
                        while (await reader.ReadAsync()) {
                            lista.Add(new VentaDetallada {
                                Taller = reader["Taller"].ToString(),
                                Sucursal = reader["Sucursal"].ToString(),
                                TipoCliente = reader["TipoCliente"].ToString(),
                                Mes = reader["Mes"].ToString(),
                                VentaTotal = Convert.ToDecimal(reader["VentaTotal"])
                            });
                        }
                    }
                }
            }
            return lista;
        }

        public async Task<List<VentaRegion>> GetVentasPorRegion(DateTime inicio, DateTime fin) {
            var lista = new List<VentaRegion>();
            using (var conn = new SqlConnection(_connectionString)) {
                using (var cmd = new SqlCommand("sp_ReporteVentasPorRegion", conn) { CommandType = CommandType.StoredProcedure }) {
                    cmd.Parameters.AddWithValue("@FechaInicio", inicio);
                    cmd.Parameters.AddWithValue("@FechaFin", fin);
                    await conn.OpenAsync();
                    using (var reader = await cmd.ExecuteReaderAsync()) {
                        while (await reader.ReadAsync()) {
                            lista.Add(new VentaRegion {
                                Departamento = reader["Departamento"].ToString(),
                                Municipio = reader["Municipio"].ToString(),
                                GranTotal = Convert.ToDecimal(reader["GranTotal"])
                            });
                        }
                    }
                }
            }
            return lista;
        }

        public async Task<List<VentaMarcaLinea>> GetVentasPorMarcaLinea(DateTime inicio, DateTime fin) {
            var lista = new List<VentaMarcaLinea>();
            using (var conn = new SqlConnection(_connectionString)) {
                using (var cmd = new SqlCommand("SP_ReporteDeVentasPorMarcaYLinea", conn) { CommandType = CommandType.StoredProcedure }) {
                    cmd.Parameters.AddWithValue("@FechaInicio", inicio);
                    cmd.Parameters.AddWithValue("@FechaFin", fin);
                    await conn.OpenAsync();
                    using (var reader = await cmd.ExecuteReaderAsync()) {
                        while (await reader.ReadAsync()) {
                            lista.Add(new VentaMarcaLinea {
                                Marca = reader["Marca"].ToString(),
                                Linea = reader["Linea"].ToString(),
                                TotalVentas = Convert.ToDecimal(reader["TotalVentas"])
                            });
                        }
                    }
                }
            }
            return lista;
        }

        public async Task<ProductoTop> GetProductoMasUtilizado(DateTime inicio, DateTime fin) {
            using (var conn = new SqlConnection(_connectionString)) {
                using (var cmd = new SqlCommand("SP_ProductoMasUtilizado", conn) { CommandType = CommandType.StoredProcedure }) {
                    cmd.Parameters.AddWithValue("@FechaInicio", inicio);
                    cmd.Parameters.AddWithValue("@FechaFin", fin);
                    await conn.OpenAsync();
                    using (var reader = await cmd.ExecuteReaderAsync()) {
                        if (await reader.ReadAsync()) {
                            return new ProductoTop {
                                CodigoMaterial = Convert.ToInt32(reader["CodigoMaterial"]),
                                Material = reader["Material"].ToString(),
                                CantidadUsada = Convert.ToDecimal(reader["CantidadUsada"]),
                                CostoActual = Convert.ToDecimal(reader["CostoActual"]),
                                TotalVentas = Convert.ToDecimal(reader["TotalVentas"])
                            };
                        }
                    }
                }
            }
            return null;
        }
    }
}