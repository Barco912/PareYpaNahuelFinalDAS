using Microsoft.Data.SqlClient;
using PareYpaNahuelFinalDAS.Entidades;

namespace PareYpaNahuelFinalDAS.Datos
{
    public class AsistenciaDao
    {
        public List<RegistroAsistencia> ObtenerPorPeriodo(int anio, int mes, int? empleadoId = null)
        {
            var lista = new List<RegistroAsistencia>();
            const string sql = @"
                SELECT ra.Id, ra.EmpleadoId, e.Legajo,
                       e.Apellido + ', ' + e.Nombre AS EmpleadoNombre,
                       ra.Fecha, ra.HoraEntrada, ra.HoraSalida, ra.Observacion, ra.FechaImportacion
                FROM dbo.RegistrosAsistencia ra
                INNER JOIN dbo.Empleados e ON e.Id = ra.EmpleadoId
                WHERE YEAR(ra.Fecha) = @Anio
                  AND MONTH(ra.Fecha) = @Mes
                  AND (@EmpleadoId IS NULL OR ra.EmpleadoId = @EmpleadoId)
                ORDER BY ra.Fecha, e.Legajo;";

            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Anio", anio);
            cmd.Parameters.AddWithValue("@Mes", mes);
            cmd.Parameters.AddWithValue("@EmpleadoId", (object?)empleadoId ?? DBNull.Value);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new RegistroAsistencia
                {
                    Id = reader.GetInt32(0),
                    EmpleadoId = reader.GetInt32(1),
                    Legajo = reader.GetString(2),
                    EmpleadoNombre = reader.GetString(3),
                    Fecha = reader.GetDateTime(4),
                    HoraEntrada = reader.GetTimeSpan(5),
                    HoraSalida = reader.GetTimeSpan(6),
                    Observacion = reader.GetString(7),
                    FechaImportacion = reader.GetDateTime(8)
                });
            }
            return lista;
        }

        public void InsertarOActualizar(RegistroAsistencia registro)
        {
            const string sql = @"
                IF EXISTS (SELECT 1 FROM dbo.RegistrosAsistencia WHERE EmpleadoId = @EmpleadoId AND Fecha = @Fecha)
                BEGIN
                    UPDATE dbo.RegistrosAsistencia
                    SET HoraEntrada = @HoraEntrada,
                        HoraSalida = @HoraSalida,
                        Observacion = @Observacion,
                        FechaImportacion = GETDATE()
                    WHERE EmpleadoId = @EmpleadoId AND Fecha = @Fecha;
                END
                ELSE
                BEGIN
                    INSERT INTO dbo.RegistrosAsistencia (EmpleadoId, Fecha, HoraEntrada, HoraSalida, Observacion, FechaImportacion)
                    VALUES (@EmpleadoId, @Fecha, @HoraEntrada, @HoraSalida, @Observacion, GETDATE());
                END";

            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@EmpleadoId", registro.EmpleadoId);
            cmd.Parameters.AddWithValue("@Fecha", registro.Fecha.Date);
            cmd.Parameters.AddWithValue("@HoraEntrada", registro.HoraEntrada);
            cmd.Parameters.AddWithValue("@HoraSalida", registro.HoraSalida);
            cmd.Parameters.AddWithValue("@Observacion", (registro.Observacion ?? string.Empty).Trim());
            cmd.ExecuteNonQuery();
        }

        public void Eliminar(int id)
        {
            const string sql = "DELETE FROM dbo.RegistrosAsistencia WHERE Id = @Id;";
            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.ExecuteNonQuery();
        }

        /// <summary>
        /// Importa empleados (si corresponde) y registros de asistencia en una única transacción.
        /// </summary>
        public ResultadoImportacionDb ImportarDesdeExcelTransaccional(
            List<FilaEmpleadoExcel> empleadosValidos,
            List<FilaAsistenciaExcel> asistenciasValidas,
            bool sincronizarEmpleados)
        {
            var resultado = new ResultadoImportacionDb();

            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();
            using var tx = conn.BeginTransaction();
            try
            {
                var mapaLegajoEmpleadoId = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

                // Cargar mapa inicial de empleados existentes
                using (var cmdMapa = new SqlCommand("SELECT Id, Legajo FROM dbo.Empleados;", conn, tx))
                using (var reader = cmdMapa.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        mapaLegajoEmpleadoId[reader.GetString(1).Trim()] = reader.GetInt32(0);
                    }
                }

                // 1. Sincronizar empleados desde la planilla "Listado de empleados"
                if (sincronizarEmpleados && empleadosValidos.Count > 0)
                {
                    foreach (var fila in empleadosValidos)
                    {
                        if (!fila.EsValida || !fila.AreaIdResuelta.HasValue || !fila.RolIdResuelto.HasValue)
                            continue;

                        string legajoKey = fila.Legajo.Trim();
                        if (mapaLegajoEmpleadoId.TryGetValue(legajoKey, out int empIdExistente))
                        {
                            const string sqlUpdEmp = @"
                                UPDATE dbo.Empleados
                                SET Nombre = @Nombre,
                                    Apellido = @Apellido,
                                    Documento = @Documento,
                                    Email = @Email,
                                    AreaId = @AreaId,
                                    RolId = @RolId,
                                    Activo = 1
                                WHERE Id = @Id;";

                            using var cmdUpd = new SqlCommand(sqlUpdEmp, conn, tx);
                            cmdUpd.Parameters.AddWithValue("@Id", empIdExistente);
                            cmdUpd.Parameters.AddWithValue("@Nombre", fila.Nombre.Trim());
                            cmdUpd.Parameters.AddWithValue("@Apellido", fila.Apellido.Trim());
                            cmdUpd.Parameters.AddWithValue("@Documento", fila.Documento.Trim());
                            cmdUpd.Parameters.AddWithValue("@Email", (fila.Email ?? string.Empty).Trim());
                            cmdUpd.Parameters.AddWithValue("@AreaId", fila.AreaIdResuelta.Value);
                            cmdUpd.Parameters.AddWithValue("@RolId", fila.RolIdResuelto.Value);
                            cmdUpd.ExecuteNonQuery();
                            resultado.EmpleadosActualizados++;
                        }
                        else
                        {
                            const string sqlInsEmp = @"
                                INSERT INTO dbo.Empleados (Legajo, Nombre, Apellido, Documento, Email, FechaIngreso, AreaId, RolId, Activo)
                                OUTPUT INSERTED.Id
                                VALUES (@Legajo, @Nombre, @Apellido, @Documento, @Email, CAST(GETDATE() AS DATE), @AreaId, @RolId, 1);";

                            using var cmdIns = new SqlCommand(sqlInsEmp, conn, tx);
                            cmdIns.Parameters.AddWithValue("@Legajo", legajoKey);
                            cmdIns.Parameters.AddWithValue("@Nombre", fila.Nombre.Trim());
                            cmdIns.Parameters.AddWithValue("@Apellido", fila.Apellido.Trim());
                            cmdIns.Parameters.AddWithValue("@Documento", fila.Documento.Trim());
                            cmdIns.Parameters.AddWithValue("@Email", (fila.Email ?? string.Empty).Trim());
                            cmdIns.Parameters.AddWithValue("@AreaId", fila.AreaIdResuelta.Value);
                            cmdIns.Parameters.AddWithValue("@RolId", fila.RolIdResuelto.Value);
                            int nuevoId = Convert.ToInt32(cmdIns.ExecuteScalar());
                            mapaLegajoEmpleadoId[legajoKey] = nuevoId;
                            resultado.EmpleadosInsertados++;
                        }
                    }
                }

                // 2. Importar registros de asistencia ("Registro de asistencia")
                foreach (var filaAsist in asistenciasValidas)
                {
                    if (!filaAsist.EsValida) continue;

                    string legajoKey = filaAsist.Legajo.Trim();
                    if (!mapaLegajoEmpleadoId.TryGetValue(legajoKey, out int empleadoId))
                    {
                        throw new InvalidOperationException($"No se encontró en la base de datos el legajo '{legajoKey}' (fila {filaAsist.NumeroFila}).");
                    }

                    const string sqlCheck = "SELECT Id FROM dbo.RegistrosAsistencia WHERE EmpleadoId = @EmpleadoId AND Fecha = @Fecha;";
                    object? existenteId;
                    using (var cmdCheck = new SqlCommand(sqlCheck, conn, tx))
                    {
                        cmdCheck.Parameters.AddWithValue("@EmpleadoId", empleadoId);
                        cmdCheck.Parameters.AddWithValue("@Fecha", filaAsist.Fecha.Date);
                        existenteId = cmdCheck.ExecuteScalar();
                    }

                    if (existenteId != null && existenteId != DBNull.Value)
                    {
                        const string sqlUpdAsist = @"
                            UPDATE dbo.RegistrosAsistencia
                            SET HoraEntrada = @HoraEntrada,
                                HoraSalida = @HoraSalida,
                                Observacion = N'Importado desde Excel',
                                FechaImportacion = GETDATE()
                            WHERE Id = @Id;";

                        using var cmdUpd = new SqlCommand(sqlUpdAsist, conn, tx);
                        cmdUpd.Parameters.AddWithValue("@Id", Convert.ToInt32(existenteId));
                        cmdUpd.Parameters.AddWithValue("@HoraEntrada", filaAsist.HoraEntrada);
                        cmdUpd.Parameters.AddWithValue("@HoraSalida", filaAsist.HoraSalida);
                        cmdUpd.ExecuteNonQuery();
                        resultado.AsistenciasActualizadas++;
                    }
                    else
                    {
                        const string sqlInsAsist = @"
                            INSERT INTO dbo.RegistrosAsistencia (EmpleadoId, Fecha, HoraEntrada, HoraSalida, Observacion, FechaImportacion)
                            VALUES (@EmpleadoId, @Fecha, @HoraEntrada, @HoraSalida, N'Importado desde Excel', GETDATE());";

                        using var cmdIns = new SqlCommand(sqlInsAsist, conn, tx);
                        cmdIns.Parameters.AddWithValue("@EmpleadoId", empleadoId);
                        cmdIns.Parameters.AddWithValue("@Fecha", filaAsist.Fecha.Date);
                        cmdIns.Parameters.AddWithValue("@HoraEntrada", filaAsist.HoraEntrada);
                        cmdIns.Parameters.AddWithValue("@HoraSalida", filaAsist.HoraSalida);
                        cmdIns.ExecuteNonQuery();
                        resultado.AsistenciasInsertadas++;
                    }
                }

                tx.Commit();
                return resultado;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }
    }
}
