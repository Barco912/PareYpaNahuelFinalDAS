using PareYpaNahuelFinalDAS.Entidades;
using PareYpaNahuelFinalDAS.Negocio;

namespace PareYpaNahuelFinalDAS.UI
{
    public partial class FrmConceptos : Form
    {
        private readonly ConceptoSalarialService _conceptoService = new();
        private int _conceptoIdEdicion;

        public FrmConceptos()
        {
            InitializeComponent();
            cmbTipo.SelectedIndex = 0;
            cmbCalculo.SelectedIndex = 0;
        }

        private void FrmConceptos_Load(object? sender, EventArgs e)
        {
            CargarConceptos();
        }

        private void CargarConceptos()
        {
            var lista = _conceptoService.ObtenerTodos();
            dgvConceptos.DataSource = null;
            dgvConceptos.DataSource = lista;

            string[] ocultar = { "Id", "Tipo", "TipoCalculo", "Valor" };
            foreach (var col in ocultar)
            {
                if (dgvConceptos.Columns[col] != null) dgvConceptos.Columns[col]!.Visible = false;
            }
            if (dgvConceptos.Columns["TipoDescripcion"] != null) dgvConceptos.Columns["TipoDescripcion"]!.HeaderText = "Tipo";
            if (dgvConceptos.Columns["CalculoDescripcion"] != null) dgvConceptos.Columns["CalculoDescripcion"]!.HeaderText = "Valor / Fórmula";
            if (dgvConceptos.Columns["AplicaATodos"] != null) dgvConceptos.Columns["AplicaATodos"]!.HeaderText = "Global (Todos)";
        }

        private void dgvConceptos_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvConceptos.CurrentRow?.DataBoundItem is not ConceptoSalarial c) return;

            _conceptoIdEdicion = c.Id;
            txtCodigo.Text = c.Codigo;
            txtNombre.Text = c.Nombre;
            cmbTipo.SelectedIndex = c.Tipo == TipoConcepto.Adicional ? 0 : 1;
            cmbCalculo.SelectedIndex = c.TipoCalculo == TipoCalculoConcepto.MontoFijo ? 0 : 1;
            nudValor.Value = Math.Min(nudValor.Maximum, Math.Max(0, c.Valor));
            chkAplicaATodos.Checked = c.AplicaATodos;
            chkConceptoActivo.Checked = c.Activo;
        }

        private void btnNuevo_Click(object? sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            _conceptoIdEdicion = 0;
            txtCodigo.Clear();
            txtNombre.Clear();
            cmbTipo.SelectedIndex = 0;
            cmbCalculo.SelectedIndex = 0;
            nudValor.Value = 0;
            chkAplicaATodos.Checked = false;
            chkConceptoActivo.Checked = true;
            txtCodigo.Focus();
        }

        private void btnGuardar_Click(object? sender, EventArgs e)
        {
            try
            {
                var c = new ConceptoSalarial
                {
                    Id = _conceptoIdEdicion,
                    Codigo = txtCodigo.Text,
                    Nombre = txtNombre.Text,
                    Tipo = cmbTipo.SelectedIndex == 0 ? TipoConcepto.Adicional : TipoConcepto.Deduccion,
                    TipoCalculo = cmbCalculo.SelectedIndex == 0 ? TipoCalculoConcepto.MontoFijo : TipoCalculoConcepto.Porcentaje,
                    Valor = nudValor.Value,
                    AplicaATodos = chkAplicaATodos.Checked,
                    Activo = chkConceptoActivo.Checked
                };
                _conceptoService.Guardar(c);
                UIHelper.MostrarInfo("Concepto salarial guardado correctamente.");
                LimpiarFormulario();
                CargarConceptos();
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
            if (_conceptoIdEdicion == 0)
            {
                UIHelper.MostrarAdvertencia("Seleccione un concepto de la grilla.");
                return;
            }
            if (!UIHelper.Confirmar("¿Desea eliminar o desactivar el concepto seleccionado?")) return;

            try
            {
                _conceptoService.Eliminar(_conceptoIdEdicion);
                UIHelper.MostrarInfo("Concepto eliminado correctamente.");
            }
            catch (ValidationException vex)
            {
                UIHelper.MostrarAdvertencia(vex.Message);
            }
            catch (Exception ex)
            {
                UIHelper.MostrarError(ex.Message);
            }
            finally
            {
                LimpiarFormulario();
                CargarConceptos();
            }
        }
    }
}
