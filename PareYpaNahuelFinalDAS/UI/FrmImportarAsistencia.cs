using System.Globalization;
using PareYpaNahuelFinalDAS.Entidades;
using PareYpaNahuelFinalDAS.Negocio;

namespace PareYpaNahuelFinalDAS.UI
{
    public partial class FrmImportarAsistencia : Form
    {
        private readonly ExcelAsistenciaService _asistenciaService = new();
        private readonly EmpleadoService _empleadoService = new();

        private ResultadoLecturaExcel? _lecturaActual;
        private bool _cargandoFiltros;

        public FrmImportarAsistencia()
        {
            InitializeComponent();
            for (int m = 1; m <= 12; m++)
                cmbMes.Items.Add($"{m:00} - {new CultureInfo("es-AR").DateTimeFormat.GetMonthName(m)}");
            cmbMes.SelectedIndex = DateTime.Today.Month - 1;
            nudAnio.Value = DateTime.Today.Year;
            dtpManualEntrada.Value = DateTime.Today.AddHours(8);
            dtpManualSalida.Value = DateTime.Today.AddHours(17);
        }

        private void FrmImportarAsistencia_Load(object? sender, EventArgs e)
        {
            RefrescarDatos();
        }

        private void tabs_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (tabs.SelectedTab == tabBd)
                CargarAsistenciasBd();
        }

        private void cmbMes_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (!_cargandoFiltros) CargarAsistenciasBd();
        }

        private void nudAnio_ValueChanged(object? sender, EventArgs e)
        {
            if (!_cargandoFiltros) CargarAsistenciasBd();
        }

        private void cmbFiltroEmp_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (!_cargandoFiltros) CargarAsistenciasBd();
        }

        private void RefrescarDatos()
        {
            _cargandoFiltros = true;
            try
            {
                var empleados = _empleadoService.ObtenerTodos(soloActivos: true);

                var filtro = new List<Empleado> { new Empleado { Id = 0, Legajo = "*", Apellido = "Todos", Nombre = "los empleados" } };
                filtro.AddRange(empleados);

                cmbFiltroEmp.DataSource = null;
                cmbFiltroEmp.DisplayMember = "EtiquetaCombo";
                cmbFiltroEmp.ValueMember = "Id";
                cmbFiltroEmp.DataSource = filtro;

                cmbManualEmp.DataSource = null;
                cmbManualEmp.DisplayMember = "EtiquetaCombo";
                cmbManualEmp.ValueMember = "Id";
                cmbManualEmp.DataSource = empleados.ToList();
            }
            finally
            {
                _cargandoFiltros = false;
            }

            CargarAsistenciasBd();
        }

        private void btnEjemplo_Click(object? sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog
            {
                Filter = "Archivo Excel (*.xlsx)|*.xlsx",
                FileName = $"Asistencia_InfusionesDelLitoral_{DateTime.Today:yyyyMM}.xlsx",
                Title = "Guardar Excel de ejemplo"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                _asistenciaService.GenerarExcelEjemplo(sfd.FileName);
                UIHelper.MostrarInfo($"Plantilla Excel generada exitosamente en:\n{sfd.FileName}\n\nPuede abrirla o seleccionarla directamente para probar la importación.");
                CargarArchivoExcel(sfd.FileName);
            }
            catch (Exception ex)
            {
                UIHelper.MostrarError(ex.Message);
            }
        }

        private void btnSeleccionar_Click(object? sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Filter = "Archivos Excel (*.xlsx)|*.xlsx",
                Title = "Seleccionar archivo Excel de asistencia y empleados"
            };
            if (ofd.ShowDialog() != DialogResult.OK) return;
            CargarArchivoExcel(ofd.FileName);
        }

        private void CargarArchivoExcel(string ruta)
        {
            try
            {
                txtRutaExcel.Text = ruta;
                _lecturaActual = _asistenciaService.LeerYValidarExcel(ruta);

                dgvExcelAsistencia.DataSource = null;
                dgvExcelAsistencia.DataSource = _lecturaActual.Asistencias;
                ConfigurarColumnasPreviewAsistencia();

                dgvExcelEmpleados.DataSource = null;
                dgvExcelEmpleados.DataSource = _lecturaActual.Empleados;
                ConfigurarColumnasPreviewEmpleados();

                int asistOk = _lecturaActual.Asistencias.Count(a => a.EsValida);
                int asistErr = _lecturaActual.Asistencias.Count - asistOk;
                int empOk = _lecturaActual.Empleados.Count(e => e.EsValida);

                lblResumenExcel.Text =
                    $"Empleados detectados: {_lecturaActual.Empleados.Count} (válidos: {empOk}) | " +
                    $"Registros asistencia: {_lecturaActual.Asistencias.Count} (válidos: {asistOk}, con errores: {asistErr})";
                btnImportar.Enabled = asistOk > 0;
            }
            catch (ValidationException vex)
            {
                btnImportar.Enabled = false;
                UIHelper.MostrarAdvertencia(vex.Message);
            }
            catch (Exception ex)
            {
                btnImportar.Enabled = false;
                UIHelper.MostrarError($"Error al leer el archivo Excel: {ex.Message}");
            }
        }

        private void ConfigurarColumnasPreviewAsistencia()
        {
            string[] ocultar = { "EmpleadoIdResuelto", "EsValida" };
            foreach (var col in ocultar)
                if (dgvExcelAsistencia.Columns[col] != null) dgvExcelAsistencia.Columns[col]!.Visible = false;

            if (dgvExcelAsistencia.Columns["Fecha"] != null)
                dgvExcelAsistencia.Columns["Fecha"]!.DefaultCellStyle.Format = "dd/MM/yyyy";
        }

        private void ConfigurarColumnasPreviewEmpleados()
        {
            string[] ocultar = { "AreaIdResuelta", "RolIdResuelto", "EsValida" };
            foreach (var col in ocultar)
                if (dgvExcelEmpleados.Columns[col] != null) dgvExcelEmpleados.Columns[col]!.Visible = false;
        }

        private void dgvPreview_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (sender is not DataGridView dgv || e.RowIndex < 0) return;
            var item = dgv.Rows[e.RowIndex].DataBoundItem;
            bool valida = item switch
            {
                FilaAsistenciaExcel fa => fa.EsValida,
                FilaEmpleadoExcel fe => fe.EsValida,
                _ => true
            };
            if (!valida)
            {
                dgv.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(254, 226, 226);
                dgv.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.FromArgb(153, 27, 27);
            }
        }

        private void btnImportar_Click(object? sender, EventArgs e)
        {
            if (_lecturaActual == null) return;
            try
            {
                var res = _asistenciaService.ConfirmarImportacion(_lecturaActual, chkSincronizarEmp.Checked);
                UIHelper.MostrarInfo(
                    $"Importación completada en transacción SQL:\n\n" +
                    $"• Empleados nuevos: {res.EmpleadosInsertados}\n" +
                    $"• Empleados actualizados: {res.EmpleadosActualizados}\n" +
                    $"• Asistencias insertadas: {res.AsistenciasInsertadas}\n" +
                    $"• Asistencias actualizadas: {res.AsistenciasActualizadas}",
                    "Importación Exitosa");

                RefrescarDatos();
            }
            catch (Exception ex)
            {
                UIHelper.MostrarError(ex.Message);
            }
        }

        private void CargarAsistenciasBd()
        {
            int anio = (int)nudAnio.Value;
            int mes = cmbMes.SelectedIndex + 1;
            int? empId = cmbFiltroEmp.SelectedValue is int id && id > 0 ? id : null;

            var lista = _asistenciaService.ObtenerPorPeriodo(anio, mes, empId);
            dgvBdAsistencia.DataSource = null;
            dgvBdAsistencia.DataSource = lista;

            string[] ocultar = { "Id", "EmpleadoId", "HoraEntrada", "HoraSalida", "FechaImportacion" };
            foreach (var col in ocultar)
                if (dgvBdAsistencia.Columns[col] != null) dgvBdAsistencia.Columns[col]!.Visible = false;

            if (dgvBdAsistencia.Columns["Fecha"] != null) dgvBdAsistencia.Columns["Fecha"]!.DefaultCellStyle.Format = "dd/MM/yyyy";
            if (dgvBdAsistencia.Columns["HoraEntradaTexto"] != null) dgvBdAsistencia.Columns["HoraEntradaTexto"]!.HeaderText = "Entrada";
            if (dgvBdAsistencia.Columns["HoraSalidaTexto"] != null) dgvBdAsistencia.Columns["HoraSalidaTexto"]!.HeaderText = "Salida";
            if (dgvBdAsistencia.Columns["DiaSemana"] != null) dgvBdAsistencia.Columns["DiaSemana"]!.HeaderText = "Día";
        }

        private void btnAgregarManual_Click(object? sender, EventArgs e)
        {
            try
            {
                if (cmbManualEmp.SelectedValue is not int empId)
                {
                    UIHelper.MostrarAdvertencia("Seleccione un empleado.");
                    return;
                }

                var reg = new RegistroAsistencia
                {
                    EmpleadoId = empId,
                    Fecha = dtpManualFecha.Value.Date,
                    HoraEntrada = new TimeSpan(dtpManualEntrada.Value.Hour, dtpManualEntrada.Value.Minute, 0),
                    HoraSalida = new TimeSpan(dtpManualSalida.Value.Hour, dtpManualSalida.Value.Minute, 0),
                    Observacion = "Carga manual"
                };

                _asistenciaService.GuardarManual(reg);
                UIHelper.MostrarInfo("Registro de asistencia guardado.");
                nudAnio.Value = reg.Fecha.Year;
                cmbMes.SelectedIndex = reg.Fecha.Month - 1;
                CargarAsistenciasBd();
            }
            catch (ValidationException vex)
            {
                UIHelper.MostrarAdvertencia(vex.Message);
            }
            catch (Exception ex)
            {
                UIHelper.MostrarError(ex.Message);
            }
        }

        private void btnEliminarReg_Click(object? sender, EventArgs e)
        {
            if (dgvBdAsistencia.CurrentRow?.DataBoundItem is not RegistroAsistencia reg)
            {
                UIHelper.MostrarAdvertencia("Seleccione un registro de asistencia.");
                return;
            }
            if (!UIHelper.Confirmar($"¿Eliminar la asistencia de {reg.EmpleadoNombre} del {reg.Fecha:dd/MM/yyyy}?")) return;

            try
            {
                _asistenciaService.EliminarRegistro(reg.Id);
                CargarAsistenciasBd();
            }
            catch (Exception ex)
            {
                UIHelper.MostrarError(ex.Message);
            }
        }
    }
}
