using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Text;
using PareYpaNahuelFinalDAS.Entidades;
using PareYpaNahuelFinalDAS.Negocio;

namespace PareYpaNahuelFinalDAS.UI
{
    public partial class FrmConsultarLiquidaciones : Form
    {
        private readonly LiquidacionService _liquidacionService = new();
        private readonly AreaService _areaService = new();
        private readonly EmpleadoService _empleadoService = new();

        private Liquidacion? _liquidacionActual;
        private bool _cargando;

        public FrmConsultarLiquidaciones()
        {
            InitializeComponent();
            cmbMes.Items.Add("(Todos)");
            for (int m = 1; m <= 12; m++)
                cmbMes.Items.Add($"{m:00} - {new CultureInfo("es-AR").DateTimeFormat.GetMonthName(m)}");
            cmbMes.SelectedIndex = DateTime.Today.Month;
            nudAnio.Value = DateTime.Today.Year;
        }

        private void FrmConsultarLiquidaciones_Load(object? sender, EventArgs e)
        {
            RefrescarDatos();
        }

        private void RefrescarDatos()
        {
            _cargando = true;
            try
            {
                var areas = new List<Area> { new Area { Id = 0, Nombre = "(Todas las áreas)" } };
                areas.AddRange(_areaService.ObtenerTodas());
                cmbArea.DataSource = null;
                cmbArea.DisplayMember = "Nombre";
                cmbArea.ValueMember = "Id";
                cmbArea.DataSource = areas;

                var emps = new List<Empleado> { new Empleado { Id = 0, Legajo = "*", Apellido = "Todos", Nombre = "los empleados" } };
                emps.AddRange(_empleadoService.ObtenerTodos());
                cmbEmpleado.DataSource = null;
                cmbEmpleado.DisplayMember = "EtiquetaCombo";
                cmbEmpleado.ValueMember = "Id";
                cmbEmpleado.DataSource = emps;
            }
            finally
            {
                _cargando = false;
            }

            Buscar();
        }

        private void Filtro_Changed(object? sender, EventArgs e)
        {
            if (!_cargando) Buscar();
        }

        private void chkTodosAnios_CheckedChanged(object? sender, EventArgs e)
        {
            nudAnio.Enabled = !chkTodosAnios.Checked;
            if (!_cargando) Buscar();
        }

        private void Buscar()
        {
            try
            {
                int? anio = chkTodosAnios.Checked ? null : (int)nudAnio.Value;
                int? mes = cmbMes.SelectedIndex > 0 ? cmbMes.SelectedIndex : null;
                int? areaId = cmbArea.SelectedValue is int aid && aid > 0 ? aid : null;
                int? empId = cmbEmpleado.SelectedValue is int eid && eid > 0 ? eid : null;

                var lista = _liquidacionService.Buscar(anio, mes, areaId, empId, chkIncluirAnuladas.Checked);
                dgvLiquidaciones.DataSource = null;
                dgvLiquidaciones.DataSource = lista;

                string[] ocultar =
                {
                    "Id", "EmpleadoId", "EmpleadoDocumento", "Anio", "Mes",
                    "Anulada", "YaLiquidadoEnPeriodo", "DiasTrabajados", "Observaciones"
                };
                foreach (var c in ocultar)
                    if (dgvLiquidaciones.Columns[c] != null) dgvLiquidaciones.Columns[c]!.Visible = false;

                if (dgvLiquidaciones.Columns["PeriodoTexto"] != null) dgvLiquidaciones.Columns["PeriodoTexto"]!.HeaderText = "Período";
                if (dgvLiquidaciones.Columns["EmpleadoLegajo"] != null) dgvLiquidaciones.Columns["EmpleadoLegajo"]!.HeaderText = "Legajo";
                if (dgvLiquidaciones.Columns["EmpleadoNombre"] != null) dgvLiquidaciones.Columns["EmpleadoNombre"]!.HeaderText = "Empleado";
                if (dgvLiquidaciones.Columns["AreaNombre"] != null) dgvLiquidaciones.Columns["AreaNombre"]!.HeaderText = "Área";
                if (dgvLiquidaciones.Columns["RolNombre"] != null) dgvLiquidaciones.Columns["RolNombre"]!.HeaderText = "Rol";
                if (dgvLiquidaciones.Columns["FechaLiquidacion"] != null)
                {
                    dgvLiquidaciones.Columns["FechaLiquidacion"]!.HeaderText = "Fecha Liq.";
                    dgvLiquidaciones.Columns["FechaLiquidacion"]!.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                }
                if (dgvLiquidaciones.Columns["CantidadHorasExtras50"] != null) dgvLiquidaciones.Columns["CantidadHorasExtras50"]!.HeaderText = "Hs 50%";
                if (dgvLiquidaciones.Columns["CantidadHorasExtras100"] != null) dgvLiquidaciones.Columns["CantidadHorasExtras100"]!.HeaderText = "Hs 100%";
                if (dgvLiquidaciones.Columns["CantidadDemoras"] != null) dgvLiquidaciones.Columns["CantidadDemoras"]!.HeaderText = "Demoras";
                if (dgvLiquidaciones.Columns["EstadoTexto"] != null) dgvLiquidaciones.Columns["EstadoTexto"]!.HeaderText = "Estado";

                FormatearMoneda("SueldoBase", "Sueldo Base");
                FormatearMoneda("TotalAdicionales", "Adicionales");
                FormatearMoneda("MontoHorasExtras50", "$ Hs 50%");
                FormatearMoneda("MontoHorasExtras100", "$ Hs 100%");
                FormatearMoneda("TotalHorasExtras", "Total Hs Ext.");
                FormatearMoneda("TotalDeducciones", "Deducciones");
                FormatearMoneda("DescuentoDemoras", "Desc. Demoras");
                FormatearMoneda("SueldoNeto", "Sueldo Neto");

                var vigentes = lista.Where(l => !l.Anulada).ToList();
                lblTotales.Text = $"Liquidaciones mostradas: {lista.Count} (Vigentes: {vigentes.Count}) | Total Neto a Pagar: ${vigentes.Sum(v => v.SueldoNeto):N2}";

                if (lista.Count == 0)
                {
                    _liquidacionActual = null;
                    dgvDetalles.DataSource = null;
                    lblDetalleTit.Text = "Detalle de Liquidación Seleccionada";
                }
            }
            catch (Exception ex)
            {
                UIHelper.MostrarError(ex.Message);
            }
        }

        private void FormatearMoneda(string colName, string header)
        {
            if (dgvLiquidaciones.Columns[colName] == null) return;
            var col = dgvLiquidaciones.Columns[colName]!;
            col.HeaderText = header;
            col.DefaultCellStyle.Format = "C2";
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            if (colName == "SueldoNeto")
                col.DefaultCellStyle.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
        }

        private void dgvLiquidaciones_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvLiquidaciones.Rows[e.RowIndex].DataBoundItem is Liquidacion liq && liq.Anulada)
            {
                dgvLiquidaciones.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(254, 226, 226);
                dgvLiquidaciones.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.FromArgb(153, 27, 27);
            }
        }

        private void dgvLiquidaciones_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvLiquidaciones.CurrentRow?.DataBoundItem is not Liquidacion row) return;

            try
            {
                _liquidacionActual = _liquidacionService.ObtenerConDetalle(row.Id);
                if (_liquidacionActual == null) return;

                lblDetalleTit.Text =
                    $"Recibo N° {_liquidacionActual.Id:00000} — [{_liquidacionActual.EmpleadoLegajo}] {_liquidacionActual.EmpleadoNombre} " +
                    $"({_liquidacionActual.AreaNombre} / {_liquidacionActual.RolNombre}) — Período {_liquidacionActual.PeriodoTexto} — Neto: ${_liquidacionActual.SueldoNeto:N2}";

                dgvDetalles.DataSource = null;
                dgvDetalles.DataSource = _liquidacionActual.Detalles;

                string[] ocultar = { "Id", "LiquidacionId", "ConceptoId" };
                foreach (var c in ocultar)
                    if (dgvDetalles.Columns[c] != null) dgvDetalles.Columns[c]!.Visible = false;

                if (dgvDetalles.Columns["Descripcion"] != null) dgvDetalles.Columns["Descripcion"]!.FillWeight = 230;
                if (dgvDetalles.Columns["ValorUnitario"] != null)
                {
                    dgvDetalles.Columns["ValorUnitario"]!.HeaderText = "Valor Unitario";
                    dgvDetalles.Columns["ValorUnitario"]!.DefaultCellStyle.Format = "C2";
                    dgvDetalles.Columns["ValorUnitario"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (dgvDetalles.Columns["Importe"] != null)
                {
                    dgvDetalles.Columns["Importe"]!.DefaultCellStyle.Format = "C2";
                    dgvDetalles.Columns["Importe"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }
            catch (Exception ex)
            {
                UIHelper.MostrarError(ex.Message);
            }
        }

        private void btnAnular_Click(object? sender, EventArgs e)
        {
            if (_liquidacionActual == null)
            {
                UIHelper.MostrarAdvertencia("Seleccione una liquidación.");
                return;
            }
            if (_liquidacionActual.Anulada)
            {
                UIHelper.MostrarAdvertencia("La liquidación ya se encuentra anulada.");
                return;
            }
            if (!UIHelper.Confirmar(
                $"¿Desea anular la liquidación de [{_liquidacionActual.EmpleadoLegajo}] {_liquidacionActual.EmpleadoNombre} " +
                $"del período {_liquidacionActual.PeriodoTexto}?"))
            {
                return;
            }

            try
            {
                _liquidacionService.Anular(_liquidacionActual.Id);
                UIHelper.MostrarInfo("Liquidación anulada correctamente.");
                Buscar();
            }
            catch (Exception ex)
            {
                UIHelper.MostrarError(ex.Message);
            }
        }

        private void btnExportarRecibo_Click(object? sender, EventArgs e)
        {
            if (_liquidacionActual == null)
            {
                UIHelper.MostrarAdvertencia("Seleccione una liquidación para exportar su recibo.");
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "Recibo HTML imprimible (*.html)|*.html",
                FileName = $"Recibo_{_liquidacionActual.EmpleadoLegajo}_{_liquidacionActual.Anio}{_liquidacionActual.Mes:00}.html"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                string html = GenerarHtmlRecibo(_liquidacionActual);
                File.WriteAllText(sfd.FileName, html, Encoding.UTF8);

                if (UIHelper.Confirmar($"Recibo exportado en:\n{sfd.FileName}\n\n¿Desea abrirlo ahora en el navegador para verlo/imprimirlo?"))
                {
                    Process.Start(new ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
                }
            }
            catch (Exception ex)
            {
                UIHelper.MostrarError(ex.Message);
            }
        }

        private static string GenerarHtmlRecibo(Liquidacion liq)
        {
            var filas = new StringBuilder();
            foreach (var d in liq.Detalles)
            {
                bool esDeduccion = d.Tipo.Contains("Deducción", StringComparison.OrdinalIgnoreCase);
                string haberes = !esDeduccion ? $"${d.Importe:N2}" : "";
                string deducciones = esDeduccion ? $"${d.Importe:N2}" : "";

                filas.AppendLine($@"
                <tr>
                    <td>{WebUtility.HtmlEncode(d.Categoria)}</td>
                    <td>{WebUtility.HtmlEncode(d.Descripcion)}</td>
                    <td class=""num"">{d.Cantidad:N2}</td>
                    <td class=""num"">${d.ValorUnitario:N2}</td>
                    <td class=""num"">{haberes}</td>
                    <td class=""num ded"">{deducciones}</td>
                </tr>");
            }

            string estadoBadge = liq.Anulada
                ? @"<span style=""color:#b91c1c;font-weight:bold;"">ANULADA</span>"
                : @"<span style=""color:#15803d;font-weight:bold;"">VIGENTE</span>";

            return $@"<!DOCTYPE html>
<html lang=""es"">
<head>
<meta charset=""utf-8"">
<title>Recibo de Sueldo - {WebUtility.HtmlEncode(liq.EmpleadoNombre)}</title>
<style>
  body {{ font-family: 'Segoe UI', Arial, sans-serif; margin: 32px; color: #1e293b; }}
  .box {{ max-width: 880px; margin: auto; border: 1px solid #cbd5e1; padding: 24px; border-radius: 6px; }}
  .header {{ display: flex; justify-content: space-between; border-bottom: 2px solid #1b5e20; padding-bottom: 12px; margin-bottom: 16px; }}
  h1 {{ margin: 0; font-size: 20px; color: #1b5e20; }}
  .meta {{ display: grid; grid-template-columns: 1fr 1fr; gap: 8px 24px; background: #f8fafc; padding: 12px; border-radius: 4px; margin-bottom: 16px; font-size: 14px; }}
  table {{ width: 100%; border-collapse: collapse; margin-top: 8px; font-size: 13.5px; }}
  th, td {{ border-bottom: 1px solid #e2e8f0; padding: 8px; text-align: left; }}
  th {{ background: #f1f5f9; }}
  td.num, th.num {{ text-align: right; }}
  td.ded {{ color: #b91c1c; }}
  .totales {{ margin-top: 18px; display: flex; justify-content: space-between; align-items: center; background: #f0fdf4; border: 1px solid #bbf7d0; padding: 14px; border-radius: 4px; }}
  .neto {{ font-size: 20px; font-weight: bold; color: #1b5e20; }}
  @media print {{ button {{ display: none; }} }}
</style>
</head>
<body>
<div class=""box"">
  <div class=""header"">
    <div>
      <h1>INFUSIONES DEL LITORAL S.A.</h1>
      <div>Recibo de Liquidación Mensual de Haberes</div>
    </div>
    <div style=""text-align:right;font-size:13px;"">
      <div><strong>Comprobante N°:</strong> {liq.Id:00000}</div>
      <div><strong>Período:</strong> {liq.PeriodoTexto} | {estadoBadge}</div>
      <div><strong>Fecha de emisión:</strong> {liq.FechaLiquidacion:dd/MM/yyyy HH:mm}</div>
    </div>
  </div>
  <div class=""meta"">
    <div><strong>Empleado:</strong> {WebUtility.HtmlEncode(liq.EmpleadoNombre)}</div>
    <div><strong>Legajo:</strong> {WebUtility.HtmlEncode(liq.EmpleadoLegajo)} | <strong>DNI:</strong> {WebUtility.HtmlEncode(liq.EmpleadoDocumento)}</div>
    <div><strong>Área:</strong> {WebUtility.HtmlEncode(liq.AreaNombre)}</div>
    <div><strong>Rol / Puesto:</strong> {WebUtility.HtmlEncode(liq.RolNombre)}</div>
  </div>
  <table>
    <thead>
      <tr>
        <th>Categoría</th>
        <th>Concepto / Descripción</th>
        <th class=""num"">Cant.</th>
        <th class=""num"">Valor Unit.</th>
        <th class=""num"">Haberes (+)</th>
        <th class=""num"">Deducciones (-)</th>
      </tr>
    </thead>
    <tbody>
      {filas}
    </tbody>
  </table>
  <div class=""totales"">
    <div style=""font-size:13px;"">
      <strong>Sueldo Base:</strong> ${liq.SueldoBase:N2} &nbsp;|&nbsp;
      <strong>Adicionales:</strong> ${liq.TotalAdicionales:N2} &nbsp;|&nbsp;
      <strong>Hs Extras:</strong> ${liq.TotalHorasExtras:N2} &nbsp;|&nbsp;
      <strong>Deducciones:</strong> ${liq.TotalDeducciones:N2} &nbsp;|&nbsp;
      <strong>Demoras ({liq.CantidadDemoras}):</strong> ${liq.DescuentoDemoras:N2}
    </div>
    <div class=""neto"">SUELDO NETO: ${liq.SueldoNeto:N2}</div>
  </div>
  <div style=""margin-top:16px;text-align:right;"">
    <button onclick=""window.print()"" style=""padding:8px 16px;cursor:pointer;"">Imprimir Recibo</button>
  </div>
</div>
</body>
</html>";
        }
    }
}
