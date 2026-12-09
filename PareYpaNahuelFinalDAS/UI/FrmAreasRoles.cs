using PareYpaNahuelFinalDAS.Entidades;
using PareYpaNahuelFinalDAS.Negocio;

namespace PareYpaNahuelFinalDAS.UI
{
    public partial class FrmAreasRoles : Form
    {
        private readonly AreaService _areaService = new();
        private readonly RolService _rolService = new();
        private int _areaIdEdicion;
        private int _rolIdEdicion;

        public FrmAreasRoles()
        {
            InitializeComponent();
        }

        private void FrmAreasRoles_Load(object? sender, EventArgs e)
        {
            RefrescarDatos();
        }

        private void RefrescarDatos()
        {
            CargarAreas();
            CargarGrillaRoles();
        }

        private void CargarAreas()
        {
            var areas = _areaService.ObtenerTodas();
            dgvAreas.DataSource = null;
            dgvAreas.DataSource = areas;

            if (dgvAreas.Columns["Id"] != null) dgvAreas.Columns["Id"]!.Visible = false;
            if (dgvAreas.Columns["Nombre"] != null) dgvAreas.Columns["Nombre"]!.FillWeight = 35;
            if (dgvAreas.Columns["Descripcion"] != null) dgvAreas.Columns["Descripcion"]!.FillWeight = 50;
            if (dgvAreas.Columns["Activo"] != null) dgvAreas.Columns["Activo"]!.FillWeight = 15;

            var areasActivas = areas.Where(a => a.Activo).ToList();
            cmbRolArea.DataSource = null;
            cmbRolArea.DisplayMember = "Nombre";
            cmbRolArea.ValueMember = "Id";
            cmbRolArea.DataSource = areasActivas;
        }

        private void CargarGrillaRoles()
        {
            int? areaIdFiltro = null;
            if (chkFiltrarPorArea.Checked && dgvAreas.CurrentRow?.DataBoundItem is Area areaSel)
            {
                areaIdFiltro = areaSel.Id;
            }

            var roles = _rolService.ObtenerTodos(areaIdFiltro);
            dgvRoles.DataSource = null;
            dgvRoles.DataSource = roles;

            if (dgvRoles.Columns["Id"] != null) dgvRoles.Columns["Id"]!.Visible = false;
            if (dgvRoles.Columns["AreaId"] != null) dgvRoles.Columns["AreaId"]!.Visible = false;
            if (dgvRoles.Columns["DescripcionConSueldo"] != null) dgvRoles.Columns["DescripcionConSueldo"]!.Visible = false;
            if (dgvRoles.Columns["AreaNombre"] != null) dgvRoles.Columns["AreaNombre"]!.HeaderText = "Área";
            if (dgvRoles.Columns["SueldoBase"] != null)
            {
                dgvRoles.Columns["SueldoBase"]!.HeaderText = "Sueldo Base";
                dgvRoles.Columns["SueldoBase"]!.DefaultCellStyle.Format = "C2";
                dgvRoles.Columns["SueldoBase"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        private void dgvAreas_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvAreas.CurrentRow?.DataBoundItem is Area area)
            {
                _areaIdEdicion = area.Id;
                txtAreaNombre.Text = area.Nombre;
                txtAreaDesc.Text = area.Descripcion;
                chkAreaActiva.Checked = area.Activo;

                if (_rolIdEdicion == 0 && area.Activo)
                    cmbRolArea.SelectedValue = area.Id;

                if (chkFiltrarPorArea.Checked)
                    CargarGrillaRoles();
            }
        }

        private void dgvRoles_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvRoles.CurrentRow?.DataBoundItem is Rol rol)
            {
                _rolIdEdicion = rol.Id;
                cmbRolArea.SelectedValue = rol.AreaId;
                txtRolNombre.Text = rol.Nombre;
                nudRolSueldo.Value = Math.Min(nudRolSueldo.Maximum, Math.Max(0, rol.SueldoBase));
                chkRolActivo.Checked = rol.Activo;
            }
        }

        private void chkFiltrarPorArea_CheckedChanged(object? sender, EventArgs e) => CargarGrillaRoles();

        private void btnNuevaArea_Click(object? sender, EventArgs e) => LimpiarFormArea();

        private void btnNuevoRol_Click(object? sender, EventArgs e) => LimpiarFormRol();

        private void LimpiarFormArea()
        {
            _areaIdEdicion = 0;
            txtAreaNombre.Clear();
            txtAreaDesc.Clear();
            chkAreaActiva.Checked = true;
            txtAreaNombre.Focus();
        }

        private void LimpiarFormRol()
        {
            _rolIdEdicion = 0;
            txtRolNombre.Clear();
            nudRolSueldo.Value = 0;
            chkRolActivo.Checked = true;
            if (dgvAreas.CurrentRow?.DataBoundItem is Area areaSel && areaSel.Activo)
                cmbRolArea.SelectedValue = areaSel.Id;
            txtRolNombre.Focus();
        }

        private void btnGuardarArea_Click(object? sender, EventArgs e)
        {
            try
            {
                var area = new Area
                {
                    Id = _areaIdEdicion,
                    Nombre = txtAreaNombre.Text,
                    Descripcion = txtAreaDesc.Text,
                    Activo = chkAreaActiva.Checked
                };
                _areaService.Guardar(area);
                UIHelper.MostrarInfo("Área guardada correctamente.");
                LimpiarFormArea();
                RefrescarDatos();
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

        private void btnEliminarArea_Click(object? sender, EventArgs e)
        {
            if (_areaIdEdicion == 0)
            {
                UIHelper.MostrarAdvertencia("Seleccione un área de la grilla.");
                return;
            }
            if (!UIHelper.Confirmar("¿Desea eliminar o dar de baja el área seleccionada?")) return;

            try
            {
                _areaService.Eliminar(_areaIdEdicion);
                UIHelper.MostrarInfo("Área eliminada correctamente.");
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
                LimpiarFormArea();
                RefrescarDatos();
            }
        }

        private void btnGuardarRol_Click(object? sender, EventArgs e)
        {
            try
            {
                if (cmbRolArea.SelectedValue is not int areaId)
                {
                    UIHelper.MostrarAdvertencia("Debe seleccionar un área activa.");
                    return;
                }

                var rol = new Rol
                {
                    Id = _rolIdEdicion,
                    AreaId = areaId,
                    Nombre = txtRolNombre.Text,
                    SueldoBase = nudRolSueldo.Value,
                    Activo = chkRolActivo.Checked
                };
                _rolService.Guardar(rol);
                UIHelper.MostrarInfo("Rol guardado correctamente.");
                LimpiarFormRol();
                CargarGrillaRoles();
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

        private void btnEliminarRol_Click(object? sender, EventArgs e)
        {
            if (_rolIdEdicion == 0)
            {
                UIHelper.MostrarAdvertencia("Seleccione un rol de la grilla.");
                return;
            }
            if (!UIHelper.Confirmar("¿Desea eliminar o dar de baja el rol seleccionado?")) return;

            try
            {
                _rolService.Eliminar(_rolIdEdicion);
                UIHelper.MostrarInfo("Rol eliminado correctamente.");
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
                LimpiarFormRol();
                CargarGrillaRoles();
            }
        }
    }
}
