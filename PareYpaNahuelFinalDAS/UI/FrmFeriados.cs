using PareYpaNahuelFinalDAS.Entidades;
using PareYpaNahuelFinalDAS.Negocio;

namespace PareYpaNahuelFinalDAS.UI
{
    public partial class FrmFeriados : Form
    {
        private readonly FeriadoService _feriadoService = new();
        private int _feriadoIdEdicion;

        public FrmFeriados()
        {
            InitializeComponent();
        }

        private void FrmFeriados_Load(object? sender, EventArgs e)
        {
            CargarFeriados();
        }

        private void CargarFeriados()
        {
            var lista = _feriadoService.ObtenerTodos();
            dgvFeriados.DataSource = null;
            dgvFeriados.DataSource = lista;

            if (dgvFeriados.Columns["Id"] != null) dgvFeriados.Columns["Id"]!.Visible = false;
            if (dgvFeriados.Columns["Fecha"] != null)
            {
                dgvFeriados.Columns["Fecha"]!.DefaultCellStyle.Format = "dd/MM/yyyy";
                dgvFeriados.Columns["Fecha"]!.FillWeight = 25;
            }
            if (dgvFeriados.Columns["Descripcion"] != null) dgvFeriados.Columns["Descripcion"]!.FillWeight = 60;
        }

        private void dgvFeriados_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvFeriados.CurrentRow?.DataBoundItem is not Feriado f) return;
            _feriadoIdEdicion = f.Id;
            dtpFeriado.Value = f.Fecha;
            txtFeriadoDesc.Text = f.Descripcion;
            chkFeriadoActivo.Checked = f.Activo;
        }

        private void btnNuevo_Click(object? sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            _feriadoIdEdicion = 0;
            dtpFeriado.Value = DateTime.Today;
            txtFeriadoDesc.Clear();
            chkFeriadoActivo.Checked = true;
            txtFeriadoDesc.Focus();
        }

        private void btnGuardar_Click(object? sender, EventArgs e)
        {
            try
            {
                var f = new Feriado
                {
                    Id = _feriadoIdEdicion,
                    Fecha = dtpFeriado.Value.Date,
                    Descripcion = txtFeriadoDesc.Text,
                    Activo = chkFeriadoActivo.Checked
                };
                _feriadoService.Guardar(f);
                UIHelper.MostrarInfo("Feriado guardado correctamente.");
                LimpiarFormulario();
                CargarFeriados();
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

        private void btnEliminar_Click(object? sender, EventArgs e)
        {
            if (_feriadoIdEdicion == 0)
            {
                UIHelper.MostrarAdvertencia("Seleccione un feriado de la grilla.");
                return;
            }
            if (!UIHelper.Confirmar("¿Desea eliminar el feriado seleccionado?")) return;

            try
            {
                _feriadoService.Eliminar(_feriadoIdEdicion);
                UIHelper.MostrarInfo("Feriado eliminado.");
                LimpiarFormulario();
                CargarFeriados();
            }
            catch (Exception ex)
            {
                UIHelper.MostrarError(ex.Message);
            }
        }
    }
}
