using PareYpaNahuelFinalDAS.Datos;
using PareYpaNahuelFinalDAS.Entidades;

namespace PareYpaNahuelFinalDAS.Negocio
{
    public class LiquidacionService
    {
        private static readonly TimeSpan HoraInicioJornada = new(8, 0, 0);
        private static readonly TimeSpan HoraFinJornada = new(17, 0, 0);
        private const int ToleranciaDemoraMinutos = 15;

        private readonly EmpleadoDao _empleadoDao = new();
        private readonly ConceptoSalarialDao _conceptoDao = new();
        private readonly AsistenciaDao _asistenciaDao = new();
        private readonly FeriadoDao _feriadoDao = new();
        private readonly LiquidacionDao _liquidacionDao = new();

        public List<Liquidacion> Buscar(int? anio = null, int? mes = null, int? areaId = null, int? empleadoId = null, bool incluirAnuladas = false)
            => _liquidacionDao.Buscar(anio, mes, areaId, empleadoId, incluirAnuladas);

        public Liquidacion? ObtenerConDetalle(int liquidacionId)
            => _liquidacionDao.ObtenerConDetalle(liquidacionId);

        public void Anular(int liquidacionId)
            => _liquidacionDao.Anular(liquidacionId);

        public List<Liquidacion> PrevisualizarLiquidaciones(int anio, int mes, int? empleadoIdFiltro = null, int? areaIdFiltro = null)
        {
            ValidarPeriodo(anio, mes);

            var empleados = _empleadoDao.ObtenerTodos(areaId: areaIdFiltro, soloActivos: true);
            if (empleadoIdFiltro.HasValue)
            {
                empleados = empleados.Where(e => e.Id == empleadoIdFiltro.Value).ToList();
            }

            if (empleados.Count == 0)
                throw new ValidationException("No hay empleados activos que coincidan con el filtro seleccionado.");

            var conceptosActivos = _conceptoDao.ObtenerTodos(soloActivos: true);
            var conceptosGlobales = conceptosActivos.Where(c => c.AplicaATodos).ToList();
            var feriados = _feriadoDao.ObtenerTodos(soloActivos: true)
                .Select(f => f.Fecha.Date)
                .ToHashSet();
            var yaLiquidados = _liquidacionDao.ObtenerEmpleadosYaLiquidados(anio, mes);

            var resultado = new List<Liquidacion>();
            foreach (var emp in empleados)
            {
                var asistencias = _asistenciaDao.ObtenerPorPeriodo(anio, mes, emp.Id);
                var asignaciones = _conceptoDao.ObtenerAsignacionesPorEmpleado(emp.Id);
                bool yaLiquidado = yaLiquidados.Contains(emp.Id);

                var liq = CalcularLiquidacionEmpleado(emp, anio, mes, asistencias, conceptosGlobales, asignaciones, feriados, yaLiquidado);
                resultado.Add(liq);
            }

            return resultado;
        }

        public List<Liquidacion> ProcesarYGuardar(List<Liquidacion> liquidacionesSeleccionadas)
        {
            if (liquidacionesSeleccionadas == null || liquidacionesSeleccionadas.Count == 0)
                throw new ValidationException("Debe seleccionar al menos un empleado para liquidar.");

            var aGuardar = new List<Liquidacion>();
            foreach (var liq in liquidacionesSeleccionadas)
            {
                ValidarPeriodo(liq.Anio, liq.Mes);

                if (liq.YaLiquidadoEnPeriodo || _liquidacionDao.ExisteLiquidacionActiva(liq.EmpleadoId, liq.Anio, liq.Mes))
                {
                    throw new ValidationException(
                        $"El empleado [{liq.EmpleadoLegajo}] {liq.EmpleadoNombre} ya posee una liquidación vigente para {liq.Mes:00}/{liq.Anio}. " +
                        "No se permiten liquidaciones duplicadas para el mismo empleado y período.");
                }

                aGuardar.Add(liq);
            }

            return _liquidacionDao.GuardarLiquidacionesEnLote(aGuardar);
        }

        private static Liquidacion CalcularLiquidacionEmpleado(
            Empleado emp,
            int anio,
            int mes,
            List<RegistroAsistencia> asistencias,
            List<ConceptoSalarial> conceptosGlobales,
            List<EmpleadoConcepto> asignacionesEmpleado,
            HashSet<DateTime> feriados,
            bool yaLiquidado)
        {
            decimal sueldoBase = emp.SueldoBase;
            decimal sueldoDiario = sueldoBase / 30m;
            decimal valorHoraNormal = sueldoBase / 200m;
            decimal valorHoraExtra50 = Math.Round(valorHoraNormal * 1.50m, 2);
            decimal valorHoraExtra100 = Math.Round(valorHoraNormal * 2.00m, 2);

            var detalles = new List<LiquidacionDetalle>
            {
                new LiquidacionDetalle
                {
                    Categoria = nameof(CategoriaDetalleLiquidacion.SueldoBase),
                    Tipo = "Haber",
                    ConceptoId = null,
                    Descripcion = $"Sueldo base mensual ({emp.RolNombre} - {emp.AreaNombre})",
                    Cantidad = 1m,
                    ValorUnitario = sueldoBase,
                    Importe = sueldoBase
                }
            };

            // 1. Unificar conceptos aplicables al empleado (globales + asignados, sin duplicar)
            var conceptosAplicables = new Dictionary<int, (ConceptoSalarial? Global, EmpleadoConcepto? Asignado)>();
            foreach (var g in conceptosGlobales)
            {
                conceptosAplicables[g.Id] = (g, null);
            }
            foreach (var a in asignacionesEmpleado.Where(x => x.Activo))
            {
                conceptosAplicables[a.ConceptoId] = (null, a);
            }

            decimal totalAdicionales = 0m;
            decimal totalDeducciones = 0m;

            foreach (var (_, (global, asignado)) in conceptosAplicables)
            {
                TipoConcepto tipo = global?.Tipo ?? asignado!.Tipo;
                TipoCalculoConcepto tipoCalculo = global?.TipoCalculo ?? asignado!.TipoCalculo;
                decimal valorConfigurado = global?.Valor ?? asignado!.ValorEfectivo;
                string codigo = global?.Codigo ?? asignado!.ConceptoCodigo;
                string nombre = global?.Nombre ?? asignado!.ConceptoNombre;
                int conceptoId = global?.Id ?? asignado!.ConceptoId;

                decimal importe = tipoCalculo == TipoCalculoConcepto.MontoFijo
                    ? Math.Round(valorConfigurado, 2)
                    : Math.Round(sueldoBase * (valorConfigurado / 100m), 2);

                string descCalculo = tipoCalculo == TipoCalculoConcepto.MontoFijo
                    ? $"[{codigo}] {nombre}"
                    : $"[{codigo}] {nombre} ({valorConfigurado:N2}% s/ sueldo base)";

                if (tipo == TipoConcepto.Adicional)
                {
                    totalAdicionales += importe;
                    detalles.Add(new LiquidacionDetalle
                    {
                        Categoria = nameof(CategoriaDetalleLiquidacion.Adicional),
                        Tipo = "Adicional",
                        ConceptoId = conceptoId,
                        Descripcion = descCalculo,
                        Cantidad = 1m,
                        ValorUnitario = importe,
                        Importe = importe
                    });
                }
                else
                {
                    totalDeducciones += importe;
                    detalles.Add(new LiquidacionDetalle
                    {
                        Categoria = nameof(CategoriaDetalleLiquidacion.Deduccion),
                        Tipo = "Deducción",
                        ConceptoId = conceptoId,
                        Descripcion = descCalculo,
                        Cantidad = 1m,
                        ValorUnitario = importe,
                        Importe = importe
                    });
                }
            }

            // 2. Calcular demoras y horas extras a partir de la asistencia del período
            int cantidadDemoras = 0;
            var fechasDemora = new List<string>();
            decimal horasExtras50 = 0m;
            decimal horasExtras100 = 0m;

            foreach (var reg in asistencias)
            {
                bool esFinDeSemana = reg.Fecha.DayOfWeek == DayOfWeek.Saturday || reg.Fecha.DayOfWeek == DayOfWeek.Sunday;
                bool esFeriado = feriados.Contains(reg.Fecha.Date);

                if (esFinDeSemana || esFeriado)
                {
                    // Sábados, domingos y feriados: horas trabajadas se abonan con 100% adicional
                    if (reg.HoraSalida > reg.HoraEntrada)
                    {
                        horasExtras100 += (decimal)(reg.HoraSalida - reg.HoraEntrada).TotalHours;
                    }
                }
                else
                {
                    // Día hábil (Lunes a Viernes): jornada habitual 08:00 a 17:00
                    double minutosTarde = (reg.HoraEntrada - HoraInicioJornada).TotalMinutes;
                    if (minutosTarde >= ToleranciaDemoraMinutos)
                    {
                        cantidadDemoras++;
                        fechasDemora.Add($"{reg.Fecha:dd/MM} ({reg.HoraEntrada:hh\\:mm})");
                    }

                    if (reg.HoraSalida > HoraFinJornada)
                    {
                        TimeSpan inicioExtra = reg.HoraEntrada > HoraFinJornada ? reg.HoraEntrada : HoraFinJornada;
                        if (reg.HoraSalida > inicioExtra)
                        {
                            horasExtras50 += (decimal)(reg.HoraSalida - inicioExtra).TotalHours;
                        }
                    }
                }
            }

            horasExtras50 = Math.Round(horasExtras50, 2);
            horasExtras100 = Math.Round(horasExtras100, 2);

            decimal montoExtras50 = Math.Round(horasExtras50 * (valorHoraNormal * 1.50m), 2);
            decimal montoExtras100 = Math.Round(horasExtras100 * (valorHoraNormal * 2.00m), 2);
            decimal totalHorasExtras = montoExtras50 + montoExtras100;

            decimal descuentoPorDemoraUnitario = Math.Round(sueldoDiario * 0.10m, 2);
            decimal descuentoDemoras = Math.Round(cantidadDemoras * (sueldoDiario * 0.10m), 2);

            if (horasExtras50 > 0)
            {
                detalles.Add(new LiquidacionDetalle
                {
                    Categoria = nameof(CategoriaDetalleLiquidacion.HoraExtra50),
                    Tipo = "Adicional",
                    ConceptoId = null,
                    Descripcion = $"Horas extras al 50% (Lunes a Viernes post 17:00 hs) - Valor hora: ${valorHoraExtra50:N2}",
                    Cantidad = horasExtras50,
                    ValorUnitario = valorHoraExtra50,
                    Importe = montoExtras50
                });
            }

            if (horasExtras100 > 0)
            {
                detalles.Add(new LiquidacionDetalle
                {
                    Categoria = nameof(CategoriaDetalleLiquidacion.HoraExtra100),
                    Tipo = "Adicional",
                    ConceptoId = null,
                    Descripcion = $"Horas extras al 100% (Sábados, Domingos y Feriados) - Valor hora: ${valorHoraExtra100:N2}",
                    Cantidad = horasExtras100,
                    ValorUnitario = valorHoraExtra100,
                    Importe = montoExtras100
                });
            }

            if (cantidadDemoras > 0)
            {
                string detalleFechas = string.Join(", ", fechasDemora);
                detalles.Add(new LiquidacionDetalle
                {
                    Categoria = nameof(CategoriaDetalleLiquidacion.DescuentoDemora),
                    Tipo = "Deducción",
                    ConceptoId = null,
                    Descripcion = $"Descuento por demoras >= 15 min (10% sueldo diario) - Días: {detalleFechas}",
                    Cantidad = cantidadDemoras,
                    ValorUnitario = descuentoPorDemoraUnitario,
                    Importe = descuentoDemoras
                });
            }

            // Fórmula exacta: Sueldo neto = Sueldo base + Adicionales + Horas extras - Deducciones - Descuentos por demoras
            decimal sueldoNeto = Math.Round(
                sueldoBase + totalAdicionales + totalHorasExtras - totalDeducciones - descuentoDemoras,
                2);

            return new Liquidacion
            {
                EmpleadoId = emp.Id,
                EmpleadoLegajo = emp.Legajo,
                EmpleadoNombre = emp.NombreCompleto,
                EmpleadoDocumento = emp.Documento,
                AreaNombre = emp.AreaNombre,
                RolNombre = emp.RolNombre,
                Anio = anio,
                Mes = mes,
                FechaLiquidacion = DateTime.Now,
                SueldoBase = sueldoBase,
                TotalAdicionales = totalAdicionales,
                CantidadHorasExtras50 = horasExtras50,
                MontoHorasExtras50 = montoExtras50,
                CantidadHorasExtras100 = horasExtras100,
                MontoHorasExtras100 = montoExtras100,
                TotalHorasExtras = totalHorasExtras,
                TotalDeducciones = totalDeducciones,
                CantidadDemoras = cantidadDemoras,
                DescuentoDemoras = descuentoDemoras,
                SueldoNeto = sueldoNeto,
                YaLiquidadoEnPeriodo = yaLiquidado,
                DiasTrabajados = asistencias.Count,
                Observaciones = asistencias.Count == 0
                    ? "Liquidación sin registros de asistencia en el período."
                    : $"Asistencias evaluadas: {asistencias.Count} día(s).",
                Detalles = detalles
            };
        }

        private static void ValidarPeriodo(int anio, int mes)
        {
            if (anio < 2000 || anio > 2100)
                throw new ValidationException("El año del período debe estar entre 2000 y 2100.");
            if (mes < 1 || mes > 12)
                throw new ValidationException("El mes del período debe estar entre 1 y 12.");
        }
    }
}
