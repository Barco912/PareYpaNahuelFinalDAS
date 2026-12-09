using System.Globalization;
using PareYpaNahuelFinalDAS.Entidades;
using PareYpaNahuelFinalDAS.Negocio;

namespace PareYpaNahuelFinalDAS.UI
{
    public partial class FrmLiquidacion : Form
    {
        private readonly LiquidacionService _liquidacionService = new();
        private readonly AreaService _areaService = new();
        private readonly EmpleadoService _empleadoService = new();

        private List<Liquidacion> _previsualizacion = new();
        private bool _cargando;

        public FrmLiquidacion()
        {
            InitializeComponent();
            for (int m = 1; m <= 12; m++)
                cmbMes.Items.Add($"{m:00} - {new CultureInfo("es-AR").DateTimeFormat.GetMonthName(m)}");
            cmbMes.SelectedIndex = DateTime.Today.Month - 1;
            nudAnio.Value = DateTime.Today.Year;
        }

        private void FrmLiquidacion_Load(object? sender, EventArgs e)
        {
            RefrescarDatos();
        }

        private void RefrescarDatos()
        {
            _cargando = true;
            try
            {
                var areas = new List<Area> { new Area { Id = 0, Nombre = "(Todas las áreas)" } };
                areas.AddRange(_areaService.ObtenerTodas(soloActivas: true));
                cmbArea.DataSource = null;
                cmbArea.DisplayMember = "Nombre";
                cmbArea.ValueMember = "Id";
                cmbArea.DataSource = areas;

                var emps = new List<Empleado> { new Empleado { Id = 0, Legajo = "*", Apellido = "Todos", Nombre = "los empleados" } };
                emps.AddRange(_empleadoService.ObtenerTodos(soloActivos: true));
                cmbEmpleado.DataSource = null;
                cmbEmpleado.DisplayMember = "EtiquetaCombo";
                cmbEmpleado.ValueMember = "Id";
                cmbEmpleado.DataSource = emps;
            }
            finally
            {
                _cargando = false;
            }
        }

        private void btnPrevisualizar_Click(object? sender, EventArgs e)
        {
            if (_cargando) return;
            try
            {
                int anio = (int)nudAnio.Value;
                int mes = cmbMes.SelectedIndex + 1;
                int? areaId = cmbArea.SelectedValue is int aid && aid > 0 ? aid : null;
                int? empId = cmbEmpleado.SelectedValue is int eid && eid > 0 ? eid : null;

                _previsualizacion = _liquidacionService.PrevisualizarLiquidaciones(anio, mes, empId, areaId);
                CargarGrillaPreview();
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

        private void CargarGrillaPreview()
        {
            dgvPreview.Columns.Clear();
            dgvPreview.DataSource = null;

            var colCheck = new DataGridViewCheckBoxColumn
            {
                Name = "Seleccionar",
                HeaderText = "Liquidar",
                Width = 65,
                FillWeight = 40
            };
            dgvPreview.Columns.Add(colCheck);

            dgvPreview.DataSource = _previsualizacion;

            string[] ocultar =
            {
                "Id", "EmpleadoId", "EmpleadoDocumento", "Anio", "Mes", "FechaLiquidacion",
                "Anulada", "YaLiquidadoEnPeriodo", "Observaciones", "PeriodoTexto"
            };
            foreach (var c in ocultar)
            {
                if (dgvPreview.Columns[c] != null) dgvPreview.Columns[c]!.Visible = false;
            }

            foreach (DataGridViewColumn col in dgvPreview.Columns)
            {
                col.ReadOnly = col.Name != "Seleccionar";
            }

            ConfigurarColMoneda("SueldoBase", "Sueldo Base");
            ConfigurarColMoneda("TotalAdicionales", "Adicionales");
            ConfigurarColMoneda("MontoHorasExtras50", "$ Hs 50%");
            ConfigurarColMoneda("MontoHorasExtras100", "$ Hs 100%");
            ConfigurarColMoneda("TotalHorasExtras", "Total Hs Ext.");
            ConfigurarColMoneda("TotalDeducciones", "Deducciones");
            ConfigurarColMoneda("DescuentoDemoras", "Desc. Demoras");
            ConfigurarColMoneda("SueldoNeto", "Sueldo Neto");

            if (dgvPreview.Columns["EmpleadoLegajo"] != null) dgvPreview.Columns["EmpleadoLegajo"]!.HeaderText = "Legajo";
            if (dgvPreview.Columns["EmpleadoNombre"] != null) dgvPreview.Columns["EmpleadoNombre"]!.HeaderText = "Empleado";
            if (dgvPreview.Columns["AreaNombre"] != null) dgvPreview.Columns["AreaNombre"]!.HeaderText = "Área";
            if (dgvPreview.Columns["RolNombre"] != null) dgvPreview.Columns["RolNombre"]!.HeaderText = "Rol";
            if (dgvPreview.Columns["DiasTrabajados"] != null) dgvPreview.Columns["DiasTrabajados"]!.HeaderText = "Días";
            if (dgvPreview.Columns["CantidadHorasExtras50"] != null) dgvPreview.Columns["CantidadHorasExtras50"]!.HeaderText = "Hs 50%";
            if (dgvPreview.Columns["CantidadHorasExtras100"] != null) dgvPreview.Columns["CantidadHorasExtras100"]!.HeaderText = "Hs 100%";
            if (dgvPreview.Columns["CantidadDemoras"] != null) dgvPreview.Columns["CantidadDemoras"]!.HeaderText = "Demoras";
            if (dgvPreview.Columns["EstadoTexto"] != null) dgvPreview.Columns["EstadoTexto"]!.HeaderText = "Estado";

            int pendientes = 0;
            for (int i = 0; i < _previsualizacion.Count; i++)
            {
                bool puedeLiquidar = !_previsualizacion[i].YaLiquidadoEnPeriodo;
                dgvPreview.Rows[i].Cells["Seleccionar"].Value = puedeLiquidar;
                if (!puedeLiquidar)
                {
                    dgvPreview.Rows[i].Cells["Seleccionar"].ReadOnly = true;
                }
                else
                {
                    pendientes++;
                }
            }

            decimal totalNeto = _previsualizacion.Sum(x => x.SueldoNeto);
            lblResumenTotales.Text = $"Empleados evaluados: {_previsualizacion.Count} | Pendientes de liquidar: {pendientes} | Total Neto estimado: ${totalNeto:N2}";
            btnConfirmar.Enabled = pendientes > 0;

            if (dgvPreview.Rows.Count > 0)
            {
                dgvPreview.Rows[0].Selected = true;
                MostrarDetalleFila(_previsualizacion[0]);
            }
            else
            {
                dgvDetalle.DataSource = null;
            }
        }

        private void ConfigurarColMoneda(string name, string header)
        {
            if (dgvPreview.Columns[name] == null) return;
            var col = dgvPreview.Columns[name]!;
            col.HeaderText = header;
            col.DefaultCellStyle.Format = "C2";
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            if (name == "SueldoNeto")
                col.DefaultCellStyle.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
        }

        private void dgvPreview_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _previsualizacion.Count) return;
            if (_previsualizacion[e.RowIndex].YaLiquidadoEnPeriodo)
            {
                dgvPreview.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(254, 243, 199);
                dgvPreview.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.FromArgb(146, 64, 14);
            }
        }

        private void dgvPreview_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvPreview.CurrentRow?.DataBoundItem is Liquidacion liq)
            {
                MostrarDetalleFila(liq);
            }
        }

        private void MostrarDetalleFila(Liquidacion liq)
        {
            lblDetalleTitulo.Text = $"Detalle de Conceptos: [{liq.EmpleadoLegajo}] {liq.EmpleadoNombre} — Período {liq.PeriodoTexto} — Sueldo Neto: ${liq.SueldoNeto:N2}";
            dgvDetalle.DataSource = null;
            dgvDetalle.DataSource = liq.Detalles;

            string[] ocultar = { "Id", "LiquidacionId", "ConceptoId" };
            foreach (var col in ocultar)
                if (dgvDetalle.Columns[col] != null) dgvDetalle.Columns[col]!.Visible = false;

            if (dgvDetalle.Columns["Descripcion"] != null) dgvDetalle.Columns["Descripcion"]!.FillWeight = 220;
            if (dgvDetalle.Columns["ValorUnitario"] != null)
            {
                dgvDetalle.Columns["ValorUnitario"]!.HeaderText = "Valor Unitario";
                dgvDetalle.Columns["ValorUnitario"]!.DefaultCellStyle.Format = "C2";
                dgvDetalle.Columns["ValorUnitario"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvDetalle.Columns["Importe"] != null)
            {
                dgvDetalle.Columns["Importe"]!.DefaultCellStyle.Format = "C2";
                dgvDetalle.Columns["Importe"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        private void btnConfirmar_Click(object? sender, EventArgs e)
        {
            dgvPreview.EndEdit();

            var seleccionadas = new List<Liquidacion>();
            for (int i = 0; i < dgvPreview.Rows.Count; i++)
            {
                bool marcado = Convert.ToBoolean(dgvPreview.Rows[i].Cells["Seleccionar"].Value ?? false);
                if (marcado)
                {
                    seleccionadas.Add(_previsualizacion[i]);
                }
            }

            if (seleccionadas.Count == 0)
            {
                UIHelper.MostrarAdvertencia("Marque al menos un empleado pendiente para confirmar la liquidación.");
                return;
            }

            decimal total = seleccionadas.Sum(x => x.SueldoNeto);
            if (!UIHelper.Confirmar(
                $"Se guardarán {seleccionadas.Count} liquidación(es) por un total neto de ${total:N2}.\n" +
                "La operación se ejecutará en una transacción SQL.\n¿Desea confirmar?"))
            {
                return;
            }

            try
            {
                var guardadas = _liquidacionService.ProcesarYGuardar(seleccionadas);
                UIHelper.MostrarInfo($"Se procesaron y guardaron {guardadas.Count} liquidación(es) exitosamente.");
                btnPrevisualizar_Click(null, EventArgs.Empty);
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
    }
}
