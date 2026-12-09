using System.Configuration;
using Microsoft.Data.SqlClient;

namespace PareYpaNahuelFinalDAS.Datos
{
    public class AutoDetectResult
    {
        public bool Exito { get; set; }
        public string? Servidor { get; set; }
        public bool BaseDatosExiste { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public List<string> ServidoresProbados { get; set; } = new List<string>();
    }

    public static class DatabaseConfig
    {
        private const string DefaultServer = @".\SQLEXPRESS";
        private const string DefaultDatabase = "LiquidacionSueldosDB";

        private static string? _customConnectionString;

        public static string ConnectionString
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(_customConnectionString))
                {
                    return _customConnectionString;
                }

                try
                {
                    var configString = ConfigurationManager.ConnectionStrings["LiquidacionDB"]?.ConnectionString;
                    if (!string.IsNullOrWhiteSpace(configString))
                    {
                        return configString;
                    }
                }
                catch
                {
                    // Fallback predeterminado si no hay App.config
                }

                return ConstruirCadena(DefaultServer, DefaultDatabase);
            }
            set => _customConnectionString = value;
        }

        public static string ServidorActual
        {
            get
            {
                try
                {
                    var builder = new SqlConnectionStringBuilder(ConnectionString);
                    return string.IsNullOrWhiteSpace(builder.DataSource) ? DefaultServer : builder.DataSource;
                }
                catch
                {
                    return DefaultServer;
                }
            }
        }

        public static string BaseDatosActual
        {
            get
            {
                try
                {
                    var builder = new SqlConnectionStringBuilder(ConnectionString);
                    return string.IsNullOrWhiteSpace(builder.InitialCatalog) ? DefaultDatabase : builder.InitialCatalog;
                }
                catch
                {
                    return DefaultDatabase;
                }
            }
        }

        public static string ConstruirCadena(
            string servidor,
            string baseDatos = DefaultDatabase,
            bool autenticacionWindows = true,
            string? usuario = null,
            string? password = null,
            int timeoutSegundos = 5)
        {
            var builder = new SqlConnectionStringBuilder
            {
                DataSource = servidor,
                InitialCatalog = baseDatos,
                TrustServerCertificate = true,
                ConnectTimeout = timeoutSegundos
            };

            if (autenticacionWindows)
            {
                builder.IntegratedSecurity = true;
            }
            else
            {
                builder.IntegratedSecurity = false;
                builder.UserID = usuario ?? string.Empty;
                builder.Password = password ?? string.Empty;
            }

            return builder.ConnectionString;
        }

        public static (bool Exito, string Mensaje) ProbarConexion(string? connectionStringPrueba = null)
        {
            var strToTest = connectionStringPrueba ?? ConnectionString;
            try
            {
                using var conn = new SqlConnection(strToTest);
                conn.Open();
                using var cmd = new SqlCommand("SELECT @@VERSION;", conn);
                var version = cmd.ExecuteScalar()?.ToString();
                return (true, $"Conexión exitosa a SQL Server.\nVersión: {version?.Split('\n')[0]}");
            }
            catch (SqlException sqlEx)
            {
                return (false, SqlExceptionHelper.ObtenerMensajeAmigable(sqlEx));
            }
            catch (Exception ex)
            {
                return (false, $"Error al intentar conectar: {ex.Message}");
            }
        }

        public static List<string> ObtenerCandidatosServidor()
        {
            var candidatos = new List<string>();

            try
            {
                var actual = ServidorActual;
                if (!string.IsNullOrWhiteSpace(actual))
                {
                    candidatos.Add(actual);
                }
            }
            catch { }

            candidatos.AddRange(ObtenerInstanciasDesdeRegistro());

            candidatos.AddRange(new[]
            {
                @".\SQLEXPRESS",
                @"(localdb)\mssqllocaldb",
                @"localhost",
                @".",
                @"(local)",
                @"127.0.0.1",
                @"localhost\SQLEXPRESS",
                @"(local)\SQLEXPRESS",
                @"(localdb)\ProjectsV13"
            });

            return candidatos
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .Select(c => c.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        private static List<string> ObtenerInstanciasDesdeRegistro()
        {
            var instancias = new List<string>();
            if (!OperatingSystem.IsWindows()) return instancias;

            string[] paths =
            {
                @"SOFTWARE\Microsoft\Microsoft SQL Server\Instance Names\SQL",
                @"SOFTWARE\WOW6432Node\Microsoft SQL Server\Instance Names\SQL"
            };

            foreach (var path in paths)
            {
                try
                {
                    using var key = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(path);
                    if (key == null) continue;

                    foreach (var valueName in key.GetValueNames())
                    {
                        if (string.Equals(valueName, "MSSQLSERVER", StringComparison.OrdinalIgnoreCase))
                        {
                            instancias.Add("localhost");
                            instancias.Add(".");
                        }
                        else
                        {
                            instancias.Add($@".\{valueName}");
                            instancias.Add($@"localhost\{valueName}");
                        }
                    }
                }
                catch
                {
                    // Continuar con candidatos comunes
                }
            }

            return instancias;
        }

        public static (bool RespondeServidor, bool ExisteBaseDatos, string? Version) ProbarServidorCandidato(string servidor, int timeoutSegundos = 2)
        {
            try
            {
                var connStrDirecta = ConstruirCadena(servidor, DefaultDatabase, true, timeoutSegundos: timeoutSegundos);
                using var conn = new SqlConnection(connStrDirecta);
                conn.Open();
                using var cmd = new SqlCommand("SELECT @@VERSION;", conn);
                var version = cmd.ExecuteScalar()?.ToString()?.Split('\n')[0];
                return (true, true, version);
            }
            catch (SqlException ex) when (ex.Number == 4060)
            {
                return (true, false, null);
            }
            catch
            {
            }

            try
            {
                var connStrMaster = ConstruirCadena(servidor, "master", true, timeoutSegundos: timeoutSegundos);
                using var conn = new SqlConnection(connStrMaster);
                conn.Open();
                using var cmdVersion = new SqlCommand("SELECT @@VERSION;", conn);
                var version = cmdVersion.ExecuteScalar()?.ToString()?.Split('\n')[0];

                using var cmdDb = new SqlCommand($"SELECT DB_ID('{DefaultDatabase}');", conn);
                var dbId = cmdDb.ExecuteScalar();
                bool existeDb = dbId != null && dbId != DBNull.Value;
                return (true, existeDb, version);
            }
            catch
            {
                return (false, false, null);
            }
        }

        public static AutoDetectResult AutoDetectarServidor(IProgress<string>? progreso = null)
        {
            var candidatos = ObtenerCandidatosServidor();
            var resultado = new AutoDetectResult();

            string? primerServidorActivoSinBd = null;
            string? versionServidorSinBd = null;

            foreach (var candidato in candidatos)
            {
                resultado.ServidoresProbados.Add(candidato);
                progreso?.Report($"Probando {candidato}...");

                var (responde, existeBd, version) = ProbarServidorCandidato(candidato, timeoutSegundos: 2);

                if (responde && existeBd)
                {
                    ConnectionString = ConstruirCadena(candidato, DefaultDatabase);
                    resultado.Exito = true;
                    resultado.Servidor = candidato;
                    resultado.BaseDatosExiste = true;
                    resultado.Mensaje = $"Motor SQL Server y base de datos '{DefaultDatabase}' detectados en '{candidato}'.\nVersión: {version}";
                    progreso?.Report($"✔ Conectado exitosamente a {candidato}");
                    return resultado;
                }

                if (responde && !existeBd && primerServidorActivoSinBd == null)
                {
                    primerServidorActivoSinBd = candidato;
                    versionServidorSinBd = version;
                }
            }

            if (!string.IsNullOrWhiteSpace(primerServidorActivoSinBd))
            {
                ConnectionString = ConstruirCadena(primerServidorActivoSinBd, DefaultDatabase);
                resultado.Exito = true;
                resultado.Servidor = primerServidorActivoSinBd;
                resultado.BaseDatosExiste = false;
                resultado.Mensaje = $"Motor SQL Server detectado en '{primerServidorActivoSinBd}', pero la base de datos '{DefaultDatabase}' aún no ha sido creada.\nVersión: {versionServidorSinBd}";
                progreso?.Report($"⚠ Motor SQL Server detectado en {primerServidorActivoSinBd} (falta inicializar BD)");
                return resultado;
            }

            resultado.Exito = false;
            resultado.Mensaje = $"No se encontró ningún motor SQL Server activo en las {candidatos.Count} instancias evaluadas.\n" +
                                $"Instancias probadas: {string.Join(", ", candidatos)}.\n" +
                                "Asegúrese de tener iniciado el servicio de SQL Server o SQL Server Express.";
            progreso?.Report("✖ No se pudo detectar ningún servidor SQL Server activo.");
            return resultado;
        }

        public static (bool Exito, string Mensaje) CrearEInicializarBaseDeDatos(string servidor, IProgress<string>? progreso = null)
        {
            try
            {
                progreso?.Report("Conectando a SQL Server (master)...");

                var connStrMaster = ConstruirCadena(servidor, "master", true, timeoutSegundos: 10);
                using (var connMaster = new SqlConnection(connStrMaster))
                {
                    connMaster.Open();
                    using var cmd = new SqlCommand(DatabaseInitScript.ScriptCrearBaseDatos, connMaster);
                    cmd.ExecuteNonQuery();
                }

                progreso?.Report("Base de datos creada. Creando tablas, restricciones e índices...");

                var connStrDb = ConstruirCadena(servidor, DefaultDatabase, true, timeoutSegundos: 10);
                using (var connDb = new SqlConnection(connStrDb))
                {
                    connDb.Open();

                    using (var cmdTablas = new SqlCommand(DatabaseInitScript.ScriptCrearTablasEIndices, connDb))
                    {
                        cmdTablas.ExecuteNonQuery();
                    }

                    progreso?.Report("Insertando áreas, roles, empleados, conceptos y feriados iniciales...");

                    using (var cmdDatos = new SqlCommand(DatabaseInitScript.ScriptDatosIniciales, connDb))
                    {
                        cmdDatos.ExecuteNonQuery();
                    }
                }

                ConnectionString = connStrDb;
                progreso?.Report("✔ Base de datos inicializada correctamente.");
                return (true, $"La base de datos '{DefaultDatabase}' fue creada e inicializada exitosamente en '{servidor}'.");
            }
            catch (Exception ex)
            {
                var error = $"Error al crear/inicializar la base de datos: {ex.Message}";
                progreso?.Report("✖ " + error);
                return (false, error);
            }
        }
    }
}
