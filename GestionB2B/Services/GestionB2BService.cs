using GestionB2B.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace GestionB2B.Services
{
    public class GestionB2BService : IGestionB2BService
    {
        private readonly string _cn;

        public GestionB2BService(IConfiguration config)
        {
            _cn = config.GetConnectionString("CadenaSQL")!;
        }

        // RF01: Clientes Corporativos B2B
        public async Task<List<Cliente>> ListarClientesAsync()
        {
            var lista = new List<Cliente>();
            await using var cn = new SqlConnection(_cn);
            await using var cmd = new SqlCommand("SELECT IdCliente, RUC, RazonSocial, Contacto, Correo, Telefono, Activo FROM Clientes WHERE Activo = 1 ORDER BY RazonSocial", cn);
            await cn.OpenAsync();
            await using var dr = await cmd.ExecuteReaderAsync();
            while (await dr.ReadAsync())
            {
                lista.Add(new Cliente
                {
                    IdCliente = dr.GetInt32(0),
                    RUC = dr.GetString(1),
                    RazonSocial = dr.GetString(2),
                    Contacto = dr.GetString(3),
                    Correo = dr.GetString(4),
                    Telefono = dr.GetString(5),
                    Activo = dr.GetBoolean(6)
                });
            }
            return lista;
        }

        public async Task<bool> RegistrarClienteAsync(Cliente c)
        {
            await using var cn = new SqlConnection(_cn);
            await using var cmd = new SqlCommand("INSERT INTO Clientes (RUC, RazonSocial, Contacto, Correo, Telefono) VALUES (@RUC, @Razon, @Contacto, @Correo, @Tel)", cn);
            cmd.Parameters.AddWithValue("@RUC", c.RUC);
            cmd.Parameters.AddWithValue("@Razon", c.RazonSocial);
            cmd.Parameters.AddWithValue("@Contacto", c.Contacto);
            cmd.Parameters.AddWithValue("@Correo", c.Correo);
            cmd.Parameters.AddWithValue("@Tel", c.Telefono);
            await cn.OpenAsync();
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> ActualizarClienteAsync(Cliente c)
        {
            await using var cn = new SqlConnection(_cn);
            await using var cmd = new SqlCommand("UPDATE Clientes SET RUC=@RUC, RazonSocial=@Razon, Contacto=@Contacto, Correo=@Correo, Telefono=@Tel WHERE IdCliente=@Id", cn);
            cmd.Parameters.AddWithValue("@Id", c.IdCliente);
            cmd.Parameters.AddWithValue("@RUC", c.RUC);
            cmd.Parameters.AddWithValue("@Razon", c.RazonSocial);
            cmd.Parameters.AddWithValue("@Contacto", c.Contacto);
            cmd.Parameters.AddWithValue("@Correo", c.Correo);
            cmd.Parameters.AddWithValue("@Tel", c.Telefono);
            await cn.OpenAsync();
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        // RF01: Obtener cliente por identificador
        public async Task<Cliente?> ObtenerClientePorIdAsync(int id)
        {
            await using var cn = new SqlConnection(_cn);

            string sql = @"SELECT IdCliente, RUC, RazonSocial,
                          Contacto, Correo, Telefono, Activo
                   FROM Clientes
                   WHERE IdCliente = @Id AND Activo = 1";

            await using var cmd = new SqlCommand(sql, cn);

            cmd.Parameters.AddWithValue("@Id", id);

            await cn.OpenAsync();

            await using var dr = await cmd.ExecuteReaderAsync();

            if (await dr.ReadAsync())
            {
                return new Cliente
                {
                    IdCliente = dr.GetInt32(0),
                    RUC = dr.GetString(1),
                    RazonSocial = dr.GetString(2),
                    Contacto = dr.GetString(3),
                    Correo = dr.GetString(4),
                    Telefono = dr.GetString(5),
                    Activo = dr.GetBoolean(6)
                };
            }

            return null;
        }
        
        // RF01: Borrado lógico con validación de obligaciones
        public async Task<bool> DesactivarClienteAsync(int id)
        {
            await using var cn = new SqlConnection(_cn);

            string sql = @"UPDATE Clientes
                   SET Activo = 0
                   WHERE IdCliente = @Id
                   AND Activo = 1

                   AND NOT EXISTS (
                       SELECT 1
                       FROM Operaciones
                       WHERE IdCliente = @Id
                       AND Estado <> 'Cerrada'
                   )

                   AND NOT EXISTS (
                       SELECT 1
                       FROM Deudas d
                       INNER JOIN Operaciones o
                       ON d.IdOperacion = o.IdOperacion
                       WHERE o.IdCliente = @Id
                       AND d.Estado = 'Pagado'
                   )";

            await using var cmd = new SqlCommand(sql, cn);

            cmd.Parameters.AddWithValue("@Id", id);

            await cn.OpenAsync();

            return await cmd.ExecuteNonQueryAsync() > 0;
        }
        // RF02: Operaciones Correlativas (OP-001...)
        public async Task<List<Operacion>> ListarOperacionesAsync()
        {
            var lista = new List<Operacion>();
            await using var cn = new SqlConnection(_cn);
            string sql = @"SELECT o.IdOperacion, o.CodigoOperacion, o.Descripcion, o.IdCliente, 
                                  ISNULL(c.RazonSocial, 'Empresa B2B (Interna)') AS Propietario, o.FechaApertura, o.Estado
                           FROM Operaciones o LEFT JOIN Clientes c ON o.IdCliente = c.IdCliente ORDER BY o.IdOperacion DESC";
            await using var cmd = new SqlCommand(sql, cn);
            await cn.OpenAsync();
            await using var dr = await cmd.ExecuteReaderAsync();
            while (await dr.ReadAsync())
            {
                lista.Add(new Operacion
                {
                    IdOperacion = dr.GetInt32(0),
                    CodigoOperacion = dr.GetString(1),
                    Descripcion = dr.GetString(2),
                    IdCliente = dr.IsDBNull(3) ? null : dr.GetInt32(3),
                    RazonSocialCliente = dr.GetString(4),
                    FechaApertura = dr.GetDateTime(5),
                    Estado = dr.GetString(6)
                });
            }
            return lista;
        }

        public async Task<string> RegistrarOperacionAsync(string descripcion, int? idCliente)
        {
            await using var cn = new SqlConnection(_cn);
            await using var cmd = new SqlCommand("sp_RegistrarOperacionCorrelativa", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@Descripcion", descripcion);
            cmd.Parameters.AddWithValue("@IdCliente", (object?)idCliente ?? DBNull.Value);
            await cn.OpenAsync();
            var codigo = await cmd.ExecuteScalarAsync();
            return codigo?.ToString() ?? string.Empty;
        }

        // RF02: Cerrar operación aduanera
        public async Task<bool> CerrarOperacionAsync(int id)
        {
            await using var cn = new SqlConnection(_cn);

            string sql = @"UPDATE Operaciones
                   SET Estado = 'Cerrada'
                   WHERE IdOperacion = @Id
                   AND Estado = 'Activa'

                   AND NOT EXISTS (
                       SELECT 1
                       FROM Deudas
                       WHERE IdOperacion = @Id
                       AND Estado <> 'Pagado'
                   )";


            await using var cmd = new SqlCommand(sql, cn);

            cmd.Parameters.AddWithValue("@Id", id);

            await cn.OpenAsync();

            return await cmd.ExecuteNonQueryAsync() > 0;
        }


        // RF03: Tarifario Dinámico
        public async Task<List<Concepto>> ListarConceptosAsync()
        {
            var lista = new List<Concepto>();
            await using var cn = new SqlConnection(_cn);
            await using var cmd = new SqlCommand("SELECT IdConcepto, Nombre, MontoBase, EsMensual, Activo FROM ConceptosCobro WHERE Activo = 1 ORDER BY Nombre", cn);
            await cn.OpenAsync();
            await using var dr = await cmd.ExecuteReaderAsync();
            while (await dr.ReadAsync())
            {
                lista.Add(new Concepto
                {
                    IdConcepto = dr.GetInt32(0),
                    Nombre = dr.GetString(1),
                    MontoBase = dr.GetDecimal(2),
                    EsMensual = dr.GetBoolean(3),
                    Activo = dr.GetBoolean(4)
                });
            }
            return lista;
        }

        public async Task<bool> RegistrarConceptoAsync(Concepto c)
        {
            await using var cn = new SqlConnection(_cn);

            string sql = @"INSERT INTO ConceptosCobro
                   (Nombre, MontoBase, EsMensual)
                   VALUES (@Nombre, @Monto, @Mensual)";

            await using var cmd = new SqlCommand(sql, cn);

            cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 120)
                .Value = c.Nombre.Trim();

            var parametroMonto = cmd.Parameters.Add(
                "@Monto", SqlDbType.Decimal);

            parametroMonto.Precision = 10;
            parametroMonto.Scale = 2;
            parametroMonto.Value = c.MontoBase;

            cmd.Parameters.Add("@Mensual", SqlDbType.Bit)
                .Value = c.EsMensual;

            await cn.OpenAsync();

            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> ActualizarConceptoAsync(Concepto c)
        {
            await using var cn = new SqlConnection(_cn);

            string sql = @"UPDATE ConceptosCobro
                   SET Nombre = @Nombre,
                       MontoBase = @Monto,
                       EsMensual = @Mensual
                   WHERE IdConcepto = @Id
                   AND Activo = 1";

            await using var cmd = new SqlCommand(sql, cn);

            cmd.Parameters.Add("@Id", SqlDbType.Int)
                .Value = c.IdConcepto;

            cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 120)
                .Value = c.Nombre.Trim();

            var parametroMonto = cmd.Parameters.Add(
                "@Monto", SqlDbType.Decimal);

            parametroMonto.Precision = 10;
            parametroMonto.Scale = 2;
            parametroMonto.Value = c.MontoBase;

            cmd.Parameters.Add("@Mensual", SqlDbType.Bit)
                .Value = c.EsMensual;

            await cn.OpenAsync();

            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<Concepto?> ObtenerConceptoPorIdAsync(int id)
        {
            await using var cn = new SqlConnection(_cn);

            string sql = @"SELECT IdConcepto,
                          Nombre,
                          MontoBase,
                          EsMensual,
                          Activo
                   FROM ConceptosCobro
                   WHERE IdConcepto = @Id
                   AND Activo = 1";

            await using var cmd = new SqlCommand(sql, cn);

            cmd.Parameters.AddWithValue("@Id", id);

            await cn.OpenAsync();

            await using var dr = await cmd.ExecuteReaderAsync();

            if (await dr.ReadAsync())
            {
                return new Concepto
                {
                    IdConcepto = dr.GetInt32(0),
                    Nombre = dr.GetString(1),
                    MontoBase = dr.GetDecimal(2),
                    EsMensual = dr.GetBoolean(3),
                    Activo = dr.GetBoolean(4)
                };
            }

            return null;
        }

        public async Task<bool> DesactivarConceptoAsync(int id)
        {
            await using var cn = new SqlConnection(_cn);

            string sql = @"UPDATE ConceptosCobro
                   SET Activo = 0
                   WHERE IdConcepto = @Id
                   AND Activo = 1";

            await using var cmd = new SqlCommand(sql, cn);

            cmd.Parameters.AddWithValue("@Id", id);

            await cn.OpenAsync();

            return await cmd.ExecuteNonQueryAsync() > 0;
        }


        // RF04 - RF08: Deudas y Liquidación Total
        public async Task<List<Deuda>> ListarDeudasAsync()
        {
            var lista = new List<Deuda>();
            await using var cn = new SqlConnection(_cn);
            string sql = @"SELECT d.IdDeuda, d.IdOperacion, o.CodigoOperacion, ISNULL(c.RazonSocial, 'Empresa B2B') AS Cliente,
                                  d.IdConcepto, cc.Nombre, d.Periodo, d.Monto, d.FechaEmision, d.Estado
                           FROM Deudas d
                           INNER JOIN Operaciones o ON d.IdOperacion = o.IdOperacion
                           LEFT JOIN Clientes c ON o.IdCliente = c.IdCliente
                           INNER JOIN ConceptosCobro cc ON d.IdConcepto = cc.IdConcepto
                           ORDER BY d.Estado DESC, d.IdDeuda DESC";
            await using var cmd = new SqlCommand(sql, cn);
            await cn.OpenAsync();
            await using var dr = await cmd.ExecuteReaderAsync();
            while (await dr.ReadAsync())
            {
                lista.Add(new Deuda
                {
                    IdDeuda = dr.GetInt32(0),
                    IdOperacion = dr.GetInt32(1),
                    CodigoOperacion = dr.GetString(2),
                    RazonSocialCliente = dr.GetString(3),
                    IdConcepto = dr.GetInt32(4),
                    NombreConcepto = dr.GetString(5),
                    Periodo = dr.GetString(6),
                    Monto = dr.GetDecimal(7),
                    FechaEmision = dr.GetDateTime(8),
                    Estado = dr.GetString(9)
                });
            }
            return lista;
        }

        // RF04: Registrar una deuda individual
        // RF04: Registrar una deuda individual
        public async Task<bool> RegistrarDeudaPuntualAsync(
            int idOperacion,
            int idConcepto,
            bool confirmarDuplicado = false)
        {
            await using var cn = new SqlConnection(_cn);

            await using var cmd = new SqlCommand(
                "dbo.sp_RegistrarDeudaPuntual", cn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add("@IdOperacion",
                SqlDbType.Int).Value = idOperacion;

            cmd.Parameters.Add("@IdConcepto",
                SqlDbType.Int).Value = idConcepto;

            cmd.Parameters.Add("@ConfirmarDuplicado",
                SqlDbType.Bit).Value = confirmarDuplicado;

            await cn.OpenAsync();

            var resultado = await cmd.ExecuteScalarAsync();

            return resultado is bool registrado && registrado;
        }

        public async Task<int> GenerarCargosMasivosAsync(int idConcepto, string periodo)
        {
            await using var cn = new SqlConnection(_cn);
            await using var cmd = new SqlCommand("sp_GenerarCargosMasivos", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@IdConcepto", idConcepto);
            cmd.Parameters.AddWithValue("@Periodo", periodo);
            await cn.OpenAsync();
            var res = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(res);
        }

        public async Task<(int IdPago, decimal TotalCobrado)> LiquidarDeudasAsync(List<int> idsDeudas, string metodoPago, string? numOp, string? obs)
        {
            await using var cn = new SqlConnection(_cn);
            await using var cmd = new SqlCommand("sp_LiquidarDeudasSeleccionadas", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@IdsDeudas", string.Join(",", idsDeudas));
            cmd.Parameters.AddWithValue("@MetodoPago", metodoPago);
            cmd.Parameters.AddWithValue("@NumeroOperacion", (object?)numOp ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Observacion", (object?)obs ?? DBNull.Value);
            await cn.OpenAsync();
            await using var dr = await cmd.ExecuteReaderAsync();
            if (await dr.ReadAsync())
            {
                return (dr.GetInt32(0), dr.GetDecimal(1));
            }
            throw new Exception("No se pudo procesar la liquidación.");
        }

        // RF09 - RF12: Reportes y gRPC
        public async Task<List<PagoReporteDTO>> ReporteCajaAsync(DateTime inicio, DateTime fin)
        {
            var lista = new List<PagoReporteDTO>();
            await using var cn = new SqlConnection(_cn);
            await using var cmd = new SqlCommand("sp_ReporteCajaPorFechas", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@FechaInicio", inicio.Date);
            cmd.Parameters.AddWithValue("@FechaFin", fin.Date);
            await cn.OpenAsync();
            await using var dr = await cmd.ExecuteReaderAsync();
            while (await dr.ReadAsync())
            {
                lista.Add(new PagoReporteDTO
                {
                    IdPago = dr.GetInt32(0),
                    FechaPago = dr.GetDateTime(1),
                    MetodoPago = dr.GetString(2),
                    NumeroOperacion = dr.IsDBNull(3) ? "-" : dr.GetString(3),
                    MontoTotal = dr.GetDecimal(4),
                    Observacion = dr.IsDBNull(5) ? "" : dr.GetString(5)
                });
            }
            return lista;
        }

        public async Task<(ResumenClienteDTO? Resumen, List<Deuda> Detalle)> EstadoCuentaPorRucAsync(string ruc)
        {
            ResumenClienteDTO? resumen = null;
            var detalle = new List<Deuda>();

            await using var cn = new SqlConnection(_cn);
            await using var cmd = new SqlCommand("sp_EstadoCuentaClienteRUC", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@RUC", ruc);
            await cn.OpenAsync();
            await using var dr = await cmd.ExecuteReaderAsync();

            if (await dr.ReadAsync())
            {
                resumen = new ResumenClienteDTO
                {
                    IdCliente = dr.GetInt32(0),
                    RUC = dr.GetString(1),
                    RazonSocial = dr.GetString(2),
                    TotalOperaciones = dr.GetInt32(3),
                    CantidadDeudasPendientes = dr.GetInt32(4),
                    MontoTotalPendiente = dr.GetDecimal(5),
                    MontoTotalPagado = dr.GetDecimal(6)
                };
            }

            if (await dr.NextResultAsync())
            {
                while (await dr.ReadAsync())
                {
                    detalle.Add(new Deuda
                    {
                        CodigoOperacion = dr.GetString(0),
                        DescripcionOperacion = dr.GetString(1),
                        RazonSocialCliente = resumen?.RazonSocial,
                        NombreConcepto = dr.GetString(2),
                        Periodo = dr.GetString(3),
                        Monto = dr.GetDecimal(4),
                        Estado = dr.GetString(5),
                        FechaEmision = dr.GetDateTime(6),
                        FechaPago = dr.IsDBNull(7) ? null : dr.GetDateTime(7),
                        MetodoPago = dr.IsDBNull(8) ? null : dr.GetString(8)
                    });
                }
            }

            return (resumen, detalle);
        }
    }
}