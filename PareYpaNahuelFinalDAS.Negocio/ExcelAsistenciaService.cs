using System.Globalization;
using System.IO.Compression;
using System.Text;
using System.Xml.Linq;
using PareYpaNahuelFinalDAS.Datos;
using PareYpaNahuelFinalDAS.Entidades;

namespace PareYpaNahuelFinalDAS.Negocio
{
    public class ExcelAsistenciaService
    {
        private readonly AreaDao _areaDao = new();
        private readonly RolDao _rolDao = new();
        private readonly EmpleadoDao _empleadoDao = new();
        private readonly AsistenciaDao _asistenciaDao = new();
        private readonly FeriadoDao _feriadoDao = new();

        public List<RegistroAsistencia> ObtenerPorPeriodo(int anio, int mes, int? empleadoId = null)
            => _asistenciaDao.ObtenerPorPeriodo(anio, mes, empleadoId);

        public void GuardarManual(RegistroAsistencia registro)
        {
            if (registro == null) throw new ArgumentNullException(nameof(registro));
            if (registro.EmpleadoId <= 0)
                throw new ValidationException("Debe seleccionar un empleado.");
            if (registro.HoraSalida < registro.HoraEntrada)
                throw new ValidationException("El horario de salida no puede ser anterior al horario de entrada.");

            _asistenciaDao.InsertarOActualizar(registro);
        }

        public void EliminarRegistro(int id) => _asistenciaDao.Eliminar(id);

        public ResultadoLecturaExcel LeerYValidarExcel(string rutaArchivo)
        {
            if (string.IsNullOrWhiteSpace(rutaArchivo) || !File.Exists(rutaArchivo))
                throw new ValidationException("El archivo Excel seleccionado no existe.");

            if (!string.Equals(Path.GetExtension(rutaArchivo), ".xlsx", StringComparison.OrdinalIgnoreCase))
                throw new ValidationException("El archivo debe tener formato Excel moderno (.xlsx).");

            var hojas = LeerHojasXlsx(rutaArchivo);
            if (hojas.Count == 0)
                throw new ValidationException("El archivo Excel no contiene hojas de cálculo.");

            var resultado = new ResultadoLecturaExcel { RutaArchivo = rutaArchivo };

            // Identificar hojas ("Listado de empleados" y "Registro de asistencia")
            var hojaEmpleados = BuscarHoja(hojas, new[] { "listado de empleados", "empleados", "listado" },
                new[] { "legajo", "rol" });
            var hojaAsistencia = BuscarHoja(hojas, new[] { "registro de asistencia", "asistencia", "asistencias" },
                new[] { "fecha", "entrada", "salida" });

            if (hojaAsistencia == null && hojas.Count == 1)
                hojaAsistencia = hojas[0];

            if (hojaAsistencia == null)
                throw new ValidationException("No se encontró la planilla 'Registro de asistencia' en el archivo Excel.");

            var areas = _areaDao.ObtenerTodas(soloActivas: false);
            var roles = _rolDao.ObtenerTodos(soloActivos: false);
            var empleadosDb = _empleadoDao.ObtenerTodos(soloActivos: false);

            var legajosEnExcel = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            // 1. Procesar hoja de empleados si existe
            if (hojaEmpleados != null && !ReferenceEquals(hojaEmpleados, hojaAsistencia))
            {
                resultado.NombreHojaEmpleados = hojaEmpleados.Nombre;
                ProcesarHojaEmpleados(hojaEmpleados, areas, roles, resultado, legajosEnExcel);
            }
            else
            {
                resultado.Advertencias.Add("No se detectó hoja separada de 'Listado de empleados'; se usarán los empleados existentes en la base de datos.");
            }

            // 2. Procesar hoja de asistencia
            resultado.NombreHojaAsistencia = hojaAsistencia.Nombre;
            ProcesarHojaAsistencia(hojaAsistencia, empleadosDb, resultado, legajosEnExcel);

            return resultado;
        }

        public ResultadoImportacionDb ConfirmarImportacion(ResultadoLecturaExcel lectura, bool sincronizarEmpleados)
        {
            if (lectura == null) throw new ArgumentNullException(nameof(lectura));

            var asistenciasValidas = lectura.Asistencias.Where(a => a.EsValida).ToList();
            if (asistenciasValidas.Count == 0)
                throw new ValidationException("No hay registros de asistencia válidos para importar.");

            var empleadosValidos = sincronizarEmpleados
                ? lectura.Empleados.Where(e => e.EsValida).ToList()
                : new List<FilaEmpleadoExcel>();

            return _asistenciaDao.ImportarDesdeExcelTransaccional(empleadosValidos, asistenciasValidas, sincronizarEmpleados);
        }

        public void GenerarExcelEjemplo(string rutaDestino)
        {
            if (string.IsNullOrWhiteSpace(rutaDestino))
                throw new ValidationException("Debe indicar una ruta de destino.");

            var empleados = _empleadoDao.ObtenerTodos(soloActivos: true);
            if (empleados.Count == 0)
                throw new ValidationException("No hay empleados activos en la base de datos para generar la plantilla.");

            var filasEmpleados = new List<string[]>
            {
                new[] { "Legajo", "Nombre", "Apellido", "Documento", "Email", "Area", "Rol" }
            };
            foreach (var e in empleados)
            {
                filasEmpleados.Add(new[]
                {
                    e.Legajo, e.Nombre, e.Apellido, e.Documento, e.Email, e.AreaNombre, e.RolNombre
                });
            }

            var hoy = DateTime.Today;
            int anio = hoy.Year;
            int mes = hoy.Month;
            var feriados = _feriadoDao.ObtenerTodos(soloActivos: true)
                .Select(f => f.Fecha.Date)
                .ToHashSet();

            // Elegir hasta 5 días hábiles no feriados del mes actual y el primer sábado del mes
            int diasMes = DateTime.DaysInMonth(anio, mes);
            var diasHabiles = Enumerable.Range(1, diasMes)
                .Select(d => new DateTime(anio, mes, d))
                .Where(d => d.DayOfWeek != DayOfWeek.Saturday && d.DayOfWeek != DayOfWeek.Sunday && !feriados.Contains(d))
                .Take(5)
                .ToList();
            var primerSabado = Enumerable.Range(1, diasMes)
                .Select(d => new DateTime(anio, mes, d))
                .First(d => d.DayOfWeek == DayOfWeek.Saturday);

            var filasAsistencia = new List<string[]>
            {
                new[] { "Fecha", "Legajo", "Horario de entrada", "Horario de salida" }
            };

            // Generar días representativos para cada empleado (puntual, demora >= 15 min, hora extra 50%, sábado 100%)
            for (int i = 0; i < empleados.Count; i++)
            {
                string leg = empleados[i].Legajo;
                // Día 1 hábil: normal o con demora >= 15 min
                filasAsistencia.Add(new[] { diasHabiles[0].ToString("yyyy-MM-dd"), leg, i % 2 == 0 ? "08:20" : "08:00", "17:00" });
                // Día 2 hábil: demora < 15 min (no descuenta) + 2 hs extras
                filasAsistencia.Add(new[] { diasHabiles[1].ToString("yyyy-MM-dd"), leg, "08:10", "19:00" });
                // Día 3 hábil: puntual
                filasAsistencia.Add(new[] { diasHabiles[2].ToString("yyyy-MM-dd"), leg, "07:58", "17:00" });
                // Día 4 hábil: demora 08:25 + 1.5 hs extras
                filasAsistencia.Add(new[] { diasHabiles[3].ToString("yyyy-MM-dd"), leg, i == 0 ? "08:25" : "08:00", "18:30" });
                // Día 5 hábil: puntual
                filasAsistencia.Add(new[] { diasHabiles[4].ToString("yyyy-MM-dd"), leg, "08:00", "17:00" });

                // Sábado para los primeros 2 empleados: horas extras 100%
                if (i < 2)
                {
                    filasAsistencia.Add(new[] { primerSabado.ToString("yyyy-MM-dd"), leg, "08:00", "12:00" });
                }
            }

            EscribirXlsx(rutaDestino, new List<(string Nombre, List<string[]> Filas)>
            {
                ("Listado de empleados", filasEmpleados),
                ("Registro de asistencia", filasAsistencia)
            });
        }

        private static void ProcesarHojaEmpleados(
            HojaExcel hoja,
            List<Area> areas,
            List<Rol> roles,
            ResultadoLecturaExcel resultado,
            HashSet<string> legajosEnExcel)
        {
            if (hoja.Filas.Count < 2) return;

            var headers = hoja.Filas[0];
            int idxLegajo = BuscarIndiceColumna(headers, "legajo");
            int idxNombre = BuscarIndiceColumna(headers, "nombre");
            int idxApellido = BuscarIndiceColumna(headers, "apellido");
            int idxNombreCompleto = BuscarIndiceColumna(headers, "nombre y apellido", "apellido y nombre", "empleado", "datos personales");
            int idxDocumento = BuscarIndiceColumna(headers, "documento", "dni", "cuit", "nro documento");
            int idxEmail = BuscarIndiceColumna(headers, "email", "correo", "mail");
            int idxArea = BuscarIndiceColumna(headers, "area", "sector");
            int idxRol = BuscarIndiceColumna(headers, "rol", "puesto", "cargo");

            for (int r = 1; r < hoja.Filas.Count; r++)
            {
                var row = hoja.Filas[r];
                if (row.All(string.IsNullOrWhiteSpace)) continue;

                string legajo = LeerCelda(row, idxLegajo);
                string nombre = LeerCelda(row, idxNombre);
                string apellido = LeerCelda(row, idxApellido);
                if (string.IsNullOrWhiteSpace(nombre) && string.IsNullOrWhiteSpace(apellido) && idxNombreCompleto >= 0)
                {
                    var completo = LeerCelda(row, idxNombreCompleto);
                    SepararNombreYApellido(completo, out nombre, out apellido);
                }

                string documento = LeerCelda(row, idxDocumento);
                string email = LeerCelda(row, idxEmail);
                string areaNombre = LeerCelda(row, idxArea);
                string rolNombre = LeerCelda(row, idxRol);

                var fila = new FilaEmpleadoExcel
                {
                    NumeroFila = r + 1,
                    Legajo = legajo,
                    Nombre = nombre,
                    Apellido = apellido,
                    Documento = documento,
                    Email = email,
                    AreaNombre = areaNombre,
                    RolNombre = rolNombre
                };

                var errores = new List<string>();
                if (string.IsNullOrWhiteSpace(legajo)) errores.Add("Falta legajo");
                if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(apellido)) errores.Add("Falta nombre/apellido");
                if (string.IsNullOrWhiteSpace(documento)) errores.Add("Falta documento");

                var areaMatch = areas.FirstOrDefault(a => Normalizar(a.Nombre) == Normalizar(areaNombre));
                if (areaMatch == null)
                {
                    errores.Add($"Área inexistente: '{areaNombre}'");
                }
                else
                {
                    fila.AreaIdResuelta = areaMatch.Id;
                    var rolMatch = roles.FirstOrDefault(rol =>
                        rol.AreaId == areaMatch.Id && Normalizar(rol.Nombre) == Normalizar(rolNombre));
                    if (rolMatch == null)
                        errores.Add($"Rol '{rolNombre}' no existe en área '{areaMatch.Nombre}'");
                    else
                        fila.RolIdResuelto = rolMatch.Id;
                }

                if (errores.Count == 0)
                {
                    fila.EsValida = true;
                    fila.Estado = "OK";
                    legajosEnExcel.Add(legajo.Trim());
                }
                else
                {
                    fila.EsValida = false;
                    fila.Estado = string.Join("; ", errores);
                }

                resultado.Empleados.Add(fila);
            }
        }

        private static void ProcesarHojaAsistencia(
            HojaExcel hoja,
            List<Empleado> empleadosDb,
            ResultadoLecturaExcel resultado,
            HashSet<string> legajosEnExcel)
        {
            if (hoja.Filas.Count < 2)
            {
                resultado.Advertencias.Add("La hoja de asistencia no contiene filas de datos.");
                return;
            }

            var headers = hoja.Filas[0];
            int idxFecha = BuscarIndiceColumna(headers, "fecha", "dia");
            int idxLegajo = BuscarIndiceColumna(headers, "legajo", "legajo del empleado", "nro legajo");
            int idxEntrada = BuscarIndiceColumna(headers, "horario de entrada", "hora de entrada", "hora entrada", "entrada", "ingreso");
            int idxSalida = BuscarIndiceColumna(headers, "horario de salida", "hora de salida", "hora salida", "salida", "egreso");

            if (idxFecha < 0 || idxLegajo < 0 || idxEntrada < 0 || idxSalida < 0)
            {
                throw new ValidationException(
                    "La hoja 'Registro de asistencia' debe contener las columnas: Fecha, Legajo, Horario de entrada y Horario de salida.");
            }

            var mapaDb = empleadosDb.ToDictionary(e => e.Legajo.Trim(), e => e, StringComparer.OrdinalIgnoreCase);

            for (int r = 1; r < hoja.Filas.Count; r++)
            {
                var row = hoja.Filas[r];
                if (row.All(string.IsNullOrWhiteSpace)) continue;

                string rawFecha = LeerCelda(row, idxFecha);
                string legajo = LeerCelda(row, idxLegajo);
                string rawEntrada = LeerCelda(row, idxEntrada);
                string rawSalida = LeerCelda(row, idxSalida);

                var fila = new FilaAsistenciaExcel
                {
                    NumeroFila = r + 1,
                    Legajo = legajo
                };

                var errores = new List<string>();
                if (!IntentarParsearFechaExcel(rawFecha, out DateTime fecha))
                    errores.Add($"Fecha inválida ('{rawFecha}')");
                else
                    fila.Fecha = fecha;

                if (!IntentarParsearHoraExcel(rawEntrada, out TimeSpan entrada))
                    errores.Add($"Entrada inválida ('{rawEntrada}')");
                else
                    fila.HoraEntrada = entrada;

                if (!IntentarParsearHoraExcel(rawSalida, out TimeSpan salida))
                    errores.Add($"Salida inválida ('{rawSalida}')");
                else
                    fila.HoraSalida = salida;

                if (errores.Count == 0 && salida < entrada)
                    errores.Add("La salida es anterior a la entrada");

                if (string.IsNullOrWhiteSpace(legajo))
                {
                    errores.Add("Falta legajo");
                }
                else if (mapaDb.TryGetValue(legajo.Trim(), out var emp))
                {
                    fila.EmpleadoIdResuelto = emp.Id;
                    fila.EmpleadoNombre = emp.NombreCompleto;
                }
                else if (legajosEnExcel.Contains(legajo.Trim()))
                {
                    var empExcel = resultado.Empleados.FirstOrDefault(e =>
                        string.Equals(e.Legajo.Trim(), legajo.Trim(), StringComparison.OrdinalIgnoreCase));
                    fila.EmpleadoNombre = empExcel != null ? $"{empExcel.Apellido}, {empExcel.Nombre} (nuevo)" : "(desde Excel)";
                }
                else
                {
                    errores.Add($"Legajo '{legajo}' no registrado");
                }

                fila.EsValida = errores.Count == 0;
                fila.Estado = fila.EsValida ? "OK" : string.Join("; ", errores);
                resultado.Asistencias.Add(fila);
            }
        }

        private static void SepararNombreYApellido(string completo, out string nombre, out string apellido)
        {
            nombre = string.Empty;
            apellido = string.Empty;
            if (string.IsNullOrWhiteSpace(completo)) return;

            if (completo.Contains(','))
            {
                var partes = completo.Split(',', 2, StringSplitOptions.TrimEntries);
                apellido = partes[0];
                nombre = partes.Length > 1 ? partes[1] : string.Empty;
            }
            else
            {
                var partes = completo.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (partes.Length == 1)
                {
                    nombre = partes[0];
                    apellido = partes[0];
                }
                else
                {
                    nombre = string.Join(' ', partes.Take(partes.Length - 1));
                    apellido = partes[^1];
                }
            }
        }

        private static string LeerCelda(List<string> row, int idx)
            => idx >= 0 && idx < row.Count ? row[idx].Trim() : string.Empty;

        private static int BuscarIndiceColumna(List<string> headers, params string[] nombresPosibles)
        {
            var normalizados = headers.Select(Normalizar).ToList();
            foreach (var candidato in nombresPosibles.Select(Normalizar))
            {
                int exact = normalizados.FindIndex(h => h == candidato);
                if (exact >= 0) return exact;
            }
            foreach (var candidato in nombresPosibles.Select(Normalizar))
            {
                int partial = normalizados.FindIndex(h => h.Contains(candidato));
                if (partial >= 0) return partial;
            }
            return -1;
        }

        private static HojaExcel? BuscarHoja(List<HojaExcel> hojas, string[] nombresPreferidos, string[] columnasClave)
        {
            foreach (var pref in nombresPreferidos)
            {
                var porNombre = hojas.FirstOrDefault(h => Normalizar(h.Nombre).Contains(Normalizar(pref)));
                if (porNombre != null) return porNombre;
            }

            foreach (var hoja in hojas)
            {
                if (hoja.Filas.Count == 0) continue;
                var headersNorm = hoja.Filas[0].Select(Normalizar).ToList();
                if (columnasClave.All(c => headersNorm.Any(h => h.Contains(Normalizar(c)))))
                    return hoja;
            }

            return null;
        }

        private static string Normalizar(string? texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) return string.Empty;
            string formD = texto.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(formD.Length);
            foreach (char ch in formD)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                    sb.Append(ch);
            }
            return sb.ToString().Normalize(NormalizationForm.FormC);
        }

        private static bool IntentarParsearFechaExcel(string raw, out DateTime fecha)
        {
            fecha = default;
            if (string.IsNullOrWhiteSpace(raw)) return false;

            if (double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out double oaDate) &&
                oaDate >= 20000 && oaDate <= 80000)
            {
                fecha = DateTime.FromOADate(oaDate).Date;
                return true;
            }

            string[] formatos = { "yyyy-MM-dd", "dd/MM/yyyy", "d/M/yyyy", "dd-MM-yyyy", "MM/dd/yyyy" };
            if (DateTime.TryParseExact(raw.Trim(), formatos, new CultureInfo("es-AR"), DateTimeStyles.None, out DateTime dtExact))
            {
                fecha = dtExact.Date;
                return true;
            }

            if (DateTime.TryParse(raw.Trim(), new CultureInfo("es-AR"), DateTimeStyles.None, out DateTime dtAr))
            {
                fecha = dtAr.Date;
                return true;
            }

            return false;
        }

        private static bool IntentarParsearHoraExcel(string raw, out TimeSpan hora)
        {
            hora = default;
            if (string.IsNullOrWhiteSpace(raw)) return false;

            string limpio = raw.Trim().ToLowerInvariant()
                .Replace("hs.", "")
                .Replace("hs", "")
                .Replace("h", "")
                .Trim();

            if (double.TryParse(limpio, NumberStyles.Float, CultureInfo.InvariantCulture, out double num))
            {
                if (num >= 0 && num < 1.0)
                {
                    var ts = TimeSpan.FromDays(num);
                    hora = new TimeSpan(ts.Hours, ts.Minutes, ts.Seconds);
                    return true;
                }
                if (num >= 1.0 && num < 80000)
                {
                    var ts = DateTime.FromOADate(num).TimeOfDay;
                    hora = new TimeSpan(ts.Hours, ts.Minutes, ts.Seconds);
                    return true;
                }
            }

            string[] formatos = { @"h\:mm", @"hh\:mm", @"h\:mm\:ss", @"hh\:mm\:ss" };
            if (TimeSpan.TryParseExact(limpio, formatos, CultureInfo.InvariantCulture, out TimeSpan tsExact))
            {
                hora = tsExact;
                return true;
            }

            if (DateTime.TryParse(limpio, CultureInfo.InvariantCulture, DateTimeStyles.NoCurrentDateDefault, out DateTime dt))
            {
                hora = dt.TimeOfDay;
                return true;
            }

            return false;
        }

        // =====================================================================
        // Lector y escritor nativo OpenXML (.xlsx) usando ZipArchive + XDocument
        // =====================================================================

        private sealed class HojaExcel
        {
            public string Nombre { get; set; } = string.Empty;
            public List<List<string>> Filas { get; set; } = new List<List<string>>();
        }

        private static List<HojaExcel> LeerHojasXlsx(string ruta)
        {
            using var fs = new FileStream(ruta, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var zip = new ZipArchive(fs, ZipArchiveMode.Read);

            var sharedStrings = LeerSharedStrings(zip);
            var rels = LeerWorkbookRels(zip);

            var wbEntry = zip.GetEntry("xl/workbook.xml")
                ?? throw new ValidationException("El archivo .xlsx no contiene xl/workbook.xml válido.");

            XDocument wbDoc;
            using (var s = wbEntry.Open()) wbDoc = XDocument.Load(s);

            XNamespace mainNs = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
            XNamespace relNs = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";

            var resultado = new List<HojaExcel>();
            foreach (var sheetElem in wbDoc.Descendants(mainNs + "sheet"))
            {
                string name = sheetElem.Attribute("name")?.Value ?? "Hoja";
                string? rid = sheetElem.Attribute(relNs + "id")?.Value;
                if (string.IsNullOrEmpty(rid) || !rels.TryGetValue(rid, out string? target))
                    continue;

                string entryPath = target.StartsWith('/')
                    ? target.TrimStart('/')
                    : (target.StartsWith("xl/", StringComparison.OrdinalIgnoreCase) ? target : "xl/" + target.TrimStart('/'));

                var sheetEntry = zip.GetEntry(entryPath);
                if (sheetEntry == null) continue;

                var filas = LeerFilasHoja(sheetEntry, mainNs, sharedStrings);
                resultado.Add(new HojaExcel { Nombre = name, Filas = filas });
            }

            return resultado;
        }

        private static List<string> LeerSharedStrings(ZipArchive zip)
        {
            var lista = new List<string>();
            var entry = zip.GetEntry("xl/sharedStrings.xml");
            if (entry == null) return lista;

            using var s = entry.Open();
            var doc = XDocument.Load(s);
            XNamespace ns = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";

            foreach (var si in doc.Descendants(ns + "si"))
            {
                var texto = string.Concat(si.Descendants(ns + "t").Select(t => t.Value));
                lista.Add(texto);
            }
            return lista;
        }

        private static Dictionary<string, string> LeerWorkbookRels(ZipArchive zip)
        {
            var mapa = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var entry = zip.GetEntry("xl/_rels/workbook.xml.rels");
            if (entry == null) return mapa;

            using var s = entry.Open();
            var doc = XDocument.Load(s);
            foreach (var rel in doc.Root?.Elements() ?? Enumerable.Empty<XElement>())
            {
                string? id = rel.Attribute("Id")?.Value;
                string? target = rel.Attribute("Target")?.Value;
                if (!string.IsNullOrEmpty(id) && !string.IsNullOrEmpty(target))
                    mapa[id] = target;
            }
            return mapa;
        }

        private static List<List<string>> LeerFilasHoja(ZipArchiveEntry sheetEntry, XNamespace ns, List<string> sharedStrings)
        {
            var filas = new List<List<string>>();
            using var s = sheetEntry.Open();
            var doc = XDocument.Load(s);

            foreach (var rowElem in doc.Descendants(ns + "row"))
            {
                var fila = new List<string>();
                int colFallback = 0;

                foreach (var c in rowElem.Elements(ns + "c"))
                {
                    string? cellRef = c.Attribute("r")?.Value;
                    int colIdx = !string.IsNullOrEmpty(cellRef) ? ObtenerIndiceColumna(cellRef) : colFallback;
                    colFallback = colIdx + 1;

                    while (fila.Count <= colIdx) fila.Add(string.Empty);

                    string tipo = c.Attribute("t")?.Value ?? string.Empty;
                    string valor = string.Empty;

                    if (tipo == "s")
                    {
                        string? v = c.Element(ns + "v")?.Value;
                        if (int.TryParse(v, out int idx) && idx >= 0 && idx < sharedStrings.Count)
                            valor = sharedStrings[idx];
                    }
                    else if (tipo == "inlineStr")
                    {
                        valor = string.Concat(c.Descendants(ns + "t").Select(t => t.Value));
                    }
                    else
                    {
                        valor = c.Element(ns + "v")?.Value ?? string.Empty;
                    }

                    fila[colIdx] = valor;
                }

                filas.Add(fila);
            }

            return filas;
        }

        private static int ObtenerIndiceColumna(string cellRef)
        {
            int col = 0;
            foreach (char ch in cellRef)
            {
                if (char.IsLetter(ch))
                {
                    col = col * 26 + (char.ToUpperInvariant(ch) - 'A' + 1);
                }
                else
                {
                    break;
                }
            }
            return Math.Max(0, col - 1);
        }

        private static void EscribirXlsx(string rutaDestino, List<(string Nombre, List<string[]> Filas)> hojas)
        {
            if (File.Exists(rutaDestino)) File.Delete(rutaDestino);

            using var fs = new FileStream(rutaDestino, FileMode.Create, FileAccess.ReadWrite);
            using var zip = new ZipArchive(fs, ZipArchiveMode.Create);

            // [Content_Types].xml
            var overrides = new StringBuilder();
            for (int i = 1; i <= hojas.Count; i++)
            {
                overrides.Append($@"<Override PartName=""/xl/worksheets/sheet{i}.xml"" ContentType=""application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml""/>");
            }
            EscribirEntradaZip(zip, "[Content_Types].xml",
                $@"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>
<Types xmlns=""http://schemas.openxmlformats.org/package/2006/content-types"">
  <Default Extension=""rels"" ContentType=""application/vnd.openxmlformats-package.relationships+xml""/>
  <Default Extension=""xml"" ContentType=""application/xml""/>
  <Override PartName=""/xl/workbook.xml"" ContentType=""application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml""/>
  {overrides}
</Types>");

            // _rels/.rels
            EscribirEntradaZip(zip, "_rels/.rels",
                @"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>
<Relationships xmlns=""http://schemas.openxmlformats.org/package/2006/relationships"">
  <Relationship Id=""rId1"" Type=""http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument"" Target=""xl/workbook.xml""/>
</Relationships>");

            // xl/workbook.xml & xl/_rels/workbook.xml.rels
            var sheetsXml = new StringBuilder();
            var relsXml = new StringBuilder();
            for (int i = 0; i < hojas.Count; i++)
            {
                int id = i + 1;
                string safeName = EscaparXml(hojas[i].Nombre);
                sheetsXml.Append($@"<sheet name=""{safeName}"" sheetId=""{id}"" r:id=""rId{id}""/>");
                relsXml.Append($@"<Relationship Id=""rId{id}"" Type=""http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet"" Target=""worksheets/sheet{id}.xml""/>");
            }

            EscribirEntradaZip(zip, "xl/workbook.xml",
                $@"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>
<workbook xmlns=""http://schemas.openxmlformats.org/spreadsheetml/2006/main"" xmlns:r=""http://schemas.openxmlformats.org/officeDocument/2006/relationships"">
  <sheets>{sheetsXml}</sheets>
</workbook>");

            EscribirEntradaZip(zip, "xl/_rels/workbook.xml.rels",
                $@"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>
<Relationships xmlns=""http://schemas.openxmlformats.org/package/2006/relationships"">
  {relsXml}
</Relationships>");

            for (int i = 0; i < hojas.Count; i++)
            {
                var sbSheet = new StringBuilder();
                sbSheet.Append(@"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?><worksheet xmlns=""http://schemas.openxmlformats.org/spreadsheetml/2006/main""><sheetData>");
                var filas = hojas[i].Filas;
                for (int r = 0; r < filas.Count; r++)
                {
                    int rowNum = r + 1;
                    sbSheet.Append($@"<row r=""{rowNum}"">");
                    for (int c = 0; c < filas[r].Length; c++)
                    {
                        string colRef = NombreColumna(c) + rowNum;
                        string val = EscaparXml(filas[r][c] ?? string.Empty);
                        sbSheet.Append($@"<c r=""{colRef}"" t=""inlineStr""><is><t>{val}</t></is></c>");
                    }
                    sbSheet.Append("</row>");
                }
                sbSheet.Append("</sheetData></worksheet>");
                EscribirEntradaZip(zip, $"xl/worksheets/sheet{i + 1}.xml", sbSheet.ToString());
            }
        }

        private static void EscribirEntradaZip(ZipArchive zip, string path, string content)
        {
            var entry = zip.CreateEntry(path);
            using var writer = new StreamWriter(entry.Open(), new UTF8Encoding(false));
            writer.Write(content);
        }

        private static string NombreColumna(int index)
        {
            var sb = new StringBuilder();
            int n = index + 1;
            while (n > 0)
            {
                int rem = (n - 1) % 26;
                sb.Insert(0, (char)('A' + rem));
                n = (n - 1) / 26;
            }
            return sb.ToString();
        }

        private static string EscaparXml(string text) => text
            .Replace("&", "&amp;")
            .Replace("<", "&lt;")
            .Replace(">", "&gt;")
            .Replace("\"", "&quot;")
            .Replace("'", "&apos;");
    }
}
