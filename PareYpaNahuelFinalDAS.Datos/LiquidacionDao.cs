using Microsoft.Data.SqlClient;
using PareYpaNahuelFinalDAS.Entidades;

namespace PareYpaNahuelFinalDAS.Datos
{
    public class LiquidacionDao
    {
        public bool ExisteLiquidacionActiva(int empleadoId, int anio, int mes)
        {
            const string sql = @"
                SELECT COUNT(1)
                FROM dbo.Liquidaciones
                WHERE EmpleadoId = @EmpleadoId
                  AND Anio = @Anio
                  AND Mes = @Mes
                  AND Anulada = 0;";

            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@EmpleadoId", empleadoId);
            cmd.Parameters.AddWithValue("@Anio", anio);
            cmd.Parameters.AddWithValue("@Mes", mes);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public HashSet<int> ObtenerEmpleadosYaLiquidados(int anio, int mes)
        {
            var ids = new HashSet<int>();
            const string sql = @"
                SELECT EmpleadoId
                FROM dbo.Liquidaciones
                WHERE Anio = @Anio AND Mes = @Mes AND Anulada = 0;";

            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Anio", anio);
            cmd.Parameters.AddWithValue("@Mes", mes);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                ids.Add(reader.GetInt32(0));
            }
            return ids;
        }

        public List<Liquidacion> GuardarLiquidacionesEnLote(List<Liquidacion> liquidaciones)
        {
            if (liquidaciones == null || liquidaciones.Count == 0)
                throw new InvalidOperationException("No hay liquidaciones para guardar.");

            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();
            using var tx = conn.BeginTransaction();
            try
            {
                foreach (var liq in liquidaciones)
                {
                    // Verificación transaccional anti-duplicados (con lock para concurrencia)
                    const string sqlCheck = @"
                        SELECT COUNT(1)
                        FROM dbo.Liquidaciones WITH (UPDLOCK, HOLDLOCK)
                        WHERE EmpleadoId = @EmpleadoId
                          AND Anio = @Anio
                          AND Mes = @Mes
                          AND Anulada = 0;";

                    using (var cmdCheck = new SqlCommand(sqlCheck, conn, tx))
                    {
                        cmdCheck.Parameters.AddWithValue("@EmpleadoId", liq.EmpleadoId);
                        cmdCheck.Parameters.AddWithValue("@Anio", liq.Anio);
                        cmdCheck.Parameters.AddWithValue("@Mes", liq.Mes);
                        if (Convert.ToInt32(cmdCheck.ExecuteScalar()) > 0)
                        {
                            throw new InvalidOperationException(
                                $"El empleado [{liq.EmpleadoLegajo}] {liq.EmpleadoNombre} ya posee una liquidación vigente para el período {liq.Mes:00}/{liq.Anio}.");
                        }
                    }

                    const string sqlCab = @"
                        INSERT INTO dbo.Liquidaciones (
                            EmpleadoId, Anio, Mes, FechaLiquidacion,
                            AreaNombre, RolNombre, SueldoBase,
                            TotalAdicionales, CantidadHorasExtras50, MontoHorasExtras50,
                            CantidadHorasExtras100, MontoHorasExtras100, TotalHorasExtras,
                            TotalDeducciones, CantidadDemoras, DescuentoDemoras,
                            SueldoNeto, Anulada, Observaciones)
                        OUTPUT INSERTED.Id
                        VALUES (
                            @EmpleadoId, @Anio, @Mes, @FechaLiquidacion,
                            @AreaNombre, @RolNombre, @SueldoBase,
                            @TotalAdicionales, @CantidadHorasExtras50, @MontoHorasExtras50,
                            @CantidadHorasExtras100, @MontoHorasExtras100, @TotalHorasExtras,
                            @TotalDeducciones, @CantidadDemoras, @DescuentoDemoras,
                            @SueldoNeto, 0, @Observaciones);";

                    using (var cmdCab = new SqlCommand(sqlCab, conn, tx))
                    {
                        cmdCab.Parameters.AddWithValue("@EmpleadoId", liq.EmpleadoId);
                        cmdCab.Parameters.AddWithValue("@Anio", liq.Anio);
                        cmdCab.Parameters.AddWithValue("@Mes", liq.Mes);
                        cmdCab.Parameters.AddWithValue("@FechaLiquidacion", liq.FechaLiquidacion);
                        cmdCab.Parameters.AddWithValue("@AreaNombre", liq.AreaNombre);
                        cmdCab.Parameters.AddWithValue("@RolNombre", liq.RolNombre);
                        cmdCab.Parameters.AddWithValue("@SueldoBase", liq.SueldoBase);
                        cmdCab.Parameters.AddWithValue("@TotalAdicionales", liq.TotalAdicionales);
                        cmdCab.Parameters.AddWithValue("@CantidadHorasExtras50", liq.CantidadHorasExtras50);
                        cmdCab.Parameters.AddWithValue("@MontoHorasExtras50", liq.MontoHorasExtras50);
                        cmdCab.Parameters.AddWithValue("@CantidadHorasExtras100", liq.CantidadHorasExtras100);
                        cmdCab.Parameters.AddWithValue("@MontoHorasExtras100", liq.MontoHorasExtras100);
                        cmdCab.Parameters.AddWithValue("@TotalHorasExtras", liq.TotalHorasExtras);
                        cmdCab.Parameters.AddWithValue("@TotalDeducciones", liq.TotalDeducciones);
                        cmdCab.Parameters.AddWithValue("@CantidadDemoras", liq.CantidadDemoras);
                        cmdCab.Parameters.AddWithValue("@DescuentoDemoras", liq.DescuentoDemoras);
                        cmdCab.Parameters.AddWithValue("@SueldoNeto", liq.SueldoNeto);
                        cmdCab.Parameters.AddWithValue("@Observaciones", (liq.Observaciones ?? string.Empty).Trim());

                        liq.Id = Convert.ToInt32(cmdCab.ExecuteScalar());
                    }

                    const string sqlDet = @"
                        INSERT INTO dbo.LiquidacionDetalles (
                            LiquidacionId, Categoria, Tipo, ConceptoId, Descripcion, Cantidad, ValorUnitario, Importe)
                        VALUES (
                            @LiquidacionId, @Categoria, @Tipo, @ConceptoId, @Descripcion, @Cantidad, @ValorUnitario, @Importe);";

                    foreach (var det in liq.Detalles)
                    {
                        using var cmdDet = new SqlCommand(sqlDet, conn, tx);
                        cmdDet.Parameters.AddWithValue("@LiquidacionId", liq.Id);
                        cmdDet.Parameters.AddWithValue("@Categoria", det.Categoria);
                        cmdDet.Parameters.AddWithValue("@Tipo", det.Tipo);
                        cmdDet.Parameters.AddWithValue("@ConceptoId", (object?)det.ConceptoId ?? DBNull.Value);
                        cmdDet.Parameters.AddWithValue("@Descripcion", det.Descripcion);
                        cmdDet.Parameters.AddWithValue("@Cantidad", det.Cantidad);
                        cmdDet.Parameters.AddWithValue("@ValorUnitario", det.ValorUnitario);
                        cmdDet.Parameters.AddWithValue("@Importe", det.Importe);
                        cmdDet.ExecuteNonQuery();
                    }
                }

                tx.Commit();
                return liquidaciones;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public List<Liquidacion> Buscar(int? anio = null, int? mes = null, int? areaId = null, int? empleadoId = null, bool incluirAnuladas = false)
        {
            var lista = new List<Liquidacion>();
            const string sql = @"
                SELECT l.Id, l.EmpleadoId, e.Legajo, e.Apellido + ', ' + e.Nombre AS EmpleadoNombre,
                       e.Documento, l.AreaNombre, l.RolNombre,
                       l.Anio, l.Mes, l.FechaLiquidacion,
                       l.SueldoBase, l.TotalAdicionales,
                       l.CantidadHorasExtras50, l.MontoHorasExtras50,
                       l.CantidadHorasExtras100, l.MontoHorasExtras100, l.TotalHorasExtras,
                       l.TotalDeducciones, l.CantidadDemoras, l.DescuentoDemoras,
                       l.SueldoNeto, l.Anulada, l.Observaciones
                FROM dbo.Liquidaciones l
                INNER JOIN dbo.Empleados e ON e.Id = l.EmpleadoId
                WHERE (@Anio IS NULL OR l.Anio = @Anio)
                  AND (@Mes IS NULL OR l.Mes = @Mes)
                  AND (@AreaId IS NULL OR e.AreaId = @AreaId)
                  AND (@EmpleadoId IS NULL OR l.EmpleadoId = @EmpleadoId)
                  AND (@IncluirAnuladas = 1 OR l.Anulada = 0)
                ORDER BY l.Anio DESC, l.Mes DESC, e.Legajo ASC;";

            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Anio", (object?)anio ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Mes", (object?)mes ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@AreaId", (object?)areaId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@EmpleadoId", (object?)empleadoId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@IncluirAnuladas", incluirAnuladas ? 1 : 0);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(MapearCabecera(reader));
            }
            return lista;
        }

        public Liquidacion? ObtenerConDetalle(int liquidacionId)
        {
            Liquidacion? liq = null;
            const string sqlCab = @"
                SELECT l.Id, l.EmpleadoId, e.Legajo, e.Apellido + ', ' + e.Nombre AS EmpleadoNombre,
                       e.Documento, l.AreaNombre, l.RolNombre,
                       l.Anio, l.Mes, l.FechaLiquidacion,
                       l.SueldoBase, l.TotalAdicionales,
                       l.CantidadHorasExtras50, l.MontoHorasExtras50,
                       l.CantidadHorasExtras100, l.MontoHorasExtras100, l.TotalHorasExtras,
                       l.TotalDeducciones, l.CantidadDemoras, l.DescuentoDemoras,
                       l.SueldoNeto, l.Anulada, l.Observaciones
                FROM dbo.Liquidaciones l
                INNER JOIN dbo.Empleados e ON e.Id = l.EmpleadoId
                WHERE l.Id = @Id;";

            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();

            using (var cmd = new SqlCommand(sqlCab, conn))
            {
                cmd.Parameters.AddWithValue("@Id", liquidacionId);
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    liq = MapearCabecera(reader);
                }
            }

            if (liq == null) return null;

            const string sqlDet = @"
                SELECT Id, LiquidacionId, Categoria, Tipo, ConceptoId, Descripcion, Cantidad, ValorUnitario, Importe
                FROM dbo.LiquidacionDetalles
                WHERE LiquidacionId = @LiquidacionId
                ORDER BY Id;";

            using (var cmdDet = new SqlCommand(sqlDet, conn))
            {
                cmdDet.Parameters.AddWithValue("@LiquidacionId", liquidacionId);
                using var reader = cmdDet.ExecuteReader();
                while (reader.Read())
                {
                    liq.Detalles.Add(new LiquidacionDetalle
                    {
                        Id = reader.GetInt32(0),
                        LiquidacionId = reader.GetInt32(1),
                        Categoria = reader.GetString(2),
                        Tipo = reader.GetString(3),
                        ConceptoId = reader.IsDBNull(4) ? null : reader.GetInt32(4),
                        Descripcion = reader.GetString(5),
                        Cantidad = reader.GetDecimal(6),
                        ValorUnitario = reader.GetDecimal(7),
                        Importe = reader.GetDecimal(8)
                    });
                }
            }

            return liq;
        }

        public void Anular(int liquidacionId)
        {
            const string sql = "UPDATE dbo.Liquidaciones SET Anulada = 1 WHERE Id = @Id AND Anulada = 0;";
            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", liquidacionId);
            int rows = cmd.ExecuteNonQuery();
            if (rows == 0)
            {
                throw new InvalidOperationException("La liquidación no existe o ya fue anulada.");
            }
        }

        private static Liquidacion MapearCabecera(SqlDataReader reader) => new Liquidacion
        {
            Id = reader.GetInt32(0),
            EmpleadoId = reader.GetInt32(1),
            EmpleadoLegajo = reader.GetString(2),
            EmpleadoNombre = reader.GetString(3),
            EmpleadoDocumento = reader.GetString(4),
            AreaNombre = reader.GetString(5),
            RolNombre = reader.GetString(6),
            Anio = reader.GetInt32(7),
            Mes = reader.GetInt32(8),
            FechaLiquidacion = reader.GetDateTime(9),
            SueldoBase = reader.GetDecimal(10),
            TotalAdicionales = reader.GetDecimal(11),
            CantidadHorasExtras50 = reader.GetDecimal(12),
            MontoHorasExtras50 = reader.GetDecimal(13),
            CantidadHorasExtras100 = reader.GetDecimal(14),
            MontoHorasExtras100 = reader.GetDecimal(15),
            TotalHorasExtras = reader.GetDecimal(16),
            TotalDeducciones = reader.GetDecimal(17),
            CantidadDemoras = reader.GetInt32(18),
            DescuentoDemoras = reader.GetDecimal(19),
            SueldoNeto = reader.GetDecimal(20),
            Anulada = reader.GetBoolean(21),
            Observaciones = reader.GetString(22)
        };
    }
}
