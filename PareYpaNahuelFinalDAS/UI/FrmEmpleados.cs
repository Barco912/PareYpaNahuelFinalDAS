using PareYpaNahuelFinalDAS.Entidades;
using PareYpaNahuelFinalDAS.Negocio;

namespace PareYpaNahuelFinalDAS.UI
{
    public partial class FrmEmpleados : Form
    {
        private readonly EmpleadoService _empleadoService = new();
        private readonly AreaService _areaService = new();
        private readonly RolService _rolService = new();
        private readonly ConceptoSalarialService _conceptoService = new();

        private List<ConceptoSalarial> _conceptosEspecificos = new();
        private bool _cargandoCombos;
        private int _empleadoIdEdicion;

        public FrmEmpleados()
        {
            InitializeComponent();
        }

        private void FrmEmpleados_Load(object? sender, EventArgs e)
        {
            RefrescarDatos();
        }

        private void RefrescarDatos()
        {
            _cargandoCombos = true;
            try
            {
                var areasTodas = _areaService.ObtenerTodas(soloActivas: false);
                var filtroLista = new List<Area> { new Area { Id = 0, Nombre = "(Todas las áreas)" } };
                filtroLista.AddRange(areasTodas);
                cmbFiltroArea.DataSource = null;
                cmbFiltroArea.DisplayMember = "Nombre";
                cmbFiltroArea.ValueMember = "Id";
                cmbFiltroArea.DataSource = filtroLista;

                var areasActivas = areasTodas.Where(a => a.Activo).ToList();
                cmbArea.DataSource = null;
                cmbArea.DisplayMember = "Nombre";
                cmbArea.ValueMember = "Id";
                cmbArea.DataSource = areasActivas;
            }
            finally
            {
                _cargandoCombos = false;
            }

            CargarRolesPorAreaSeleccionada();
            CargarListaConceptos();
            CargarGrilla();
        }

        private void CargarListaConceptos()
        {
            var todos = _conceptoService.ObtenerTodos(soloActivos: true);
            var globales = todos.Where(c => c.AplicaATodos).ToList();
            lblGlobales.Text = globales.Count == 0
                ? "No hay conceptos globales configurados."
                : "Se aplican automáticamente a todos: " + string.Join(", ", globales.Select(g => $"{g.Nombre} ({g.CalculoDescripcion})"));

            _conceptosEspecificos = todos.Where(c => !c.AplicaATodos).ToList();
            clbConceptos.Items.Clear();
            foreach (var c in _conceptosEspecificos)
            {
                clbConceptos.Items.Add($"[{c.TipoDescripcion}] {c.Nombre} ({c.CalculoDescripcion})");
            }
        }

        private void CargarGrilla()
        {
            int? areaId = cmbFiltroArea.SelectedValue is int id && id > 0 ? id : null;
            var lista = _empleadoService.ObtenerTodos(txtBuscar.Text, areaId, chkSoloActivos.Checked);
            dgvEmpleados.DataSource = null;
            dgvEmpleados.DataSource = lista;

            string[] ocultar = { "Id", "AreaId", "RolId", "NombreCompleto", "EtiquetaCombo", "Email", "FechaIngreso" };
            foreach (var col in ocultar)
            {
                if (dgvEmpleados.Columns[col] != null) dgvEmpleados.Columns[col]!.Visible = false;
            }

            if (dgvEmpleados.Columns["AreaNombre"] != null) dgvEmpleados.Columns["AreaNombre"]!.HeaderText = "Área";
            if (dgvEmpleados.Columns["RolNombre"] != null) dgvEmpleados.Columns["RolNombre"]!.HeaderText = "Rol";
            if (dgvEmpleados.Columns["SueldoBase"] != null)
            {
                dgvEmpleados.Columns["SueldoBase"]!.HeaderText = "Sueldo Base";
                dgvEmpleados.Columns["SueldoBase"]!.DefaultCellStyle.Format = "C2";
                dgvEmpleados.Columns["SueldoBase"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        private void txtBuscar_TextChanged(object? sender, EventArgs e) => CargarGrilla();

        private void cmbFiltroArea_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (!_cargandoCombos) CargarGrilla();
        }

        private void chkSoloActivos_CheckedChanged(object? sender, EventArgs e) => CargarGrilla();

        private void cmbArea_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (!_cargandoCombos)
                CargarRolesPorAreaSeleccionada();
        }

        private void CargarRolesPorAreaSeleccionada(int? rolIdDeseado = null)
        {
            if (cmbArea.SelectedValue is not int areaId)
            {
                cmbRol.DataSource = null;
                txtSueldoBase.Text = "$0,00";
                return;
            }

            var roles = _rolService.ObtenerTodos(areaId, soloActivos: true);
            cmbRol.DataSource = null;
            cmbRol.DisplayMember = "DescripcionConSueldo";
            cmbRol.ValueMember = "Id";
            cmbRol.DataSource = roles;

            if (rolIdDeseado.HasValue && roles.Any(r => r.Id == rolIdDeseado.Value))
                cmbRol.SelectedValue = rolIdDeseado.Value;

            ActualizarSueldoBaseDesdeRol();
        }

        private void cmbRol_SelectedIndexChanged(object? sender, EventArgs e) => ActualizarSueldoBaseDesdeRol();

        private void ActualizarSueldoBaseDesdeRol()
        {
            if (cmbRol.SelectedItem is Rol rol)
                txtSueldoBase.Text = $"${rol.SueldoBase:N2}";
            else
                txtSueldoBase.Text = "$0,00";
        }

        private void dgvEmpleados_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvEmpleados.CurrentRow?.DataBoundItem is not Empleado emp) return;

            _empleadoIdEdicion = emp.Id;
            txtLegajo.Text = emp.Legajo;
            txtNombre.Text = emp.Nombre;
            txtApellido.Text = emp.Apellido;
            txtDocumento.Text = emp.Documento;
            txtEmail.Text = emp.Email;
            dtpIngreso.Value = emp.FechaIngreso < dtpIngreso.MinDate ? DateTime.Today : emp.FechaIngreso;
            chkActivo.Checked = emp.Activo;

            _cargandoCombos = true;
            cmbArea.SelectedValue = emp.AreaId;
            _cargandoCombos = false;
            CargarRolesPorAreaSeleccionada(emp.RolId);

            MarcarConceptosDeEmpleado(emp.Id);
        }

        private void MarcarConceptosDeEmpleado(int empleadoId)
        {
            var asignados = _conceptoService.ObtenerAsignacionesPorEmpleado(empleadoId)
                .Where(a => a.Activo)
                .Select(a => a.ConceptoId)
                .ToHashSet();

            for (int i = 0; i < _conceptosEspecificos.Count; i++)
            {
                clbConceptos.SetItemChecked(i, asignados.Contains(_conceptosEspecificos[i].Id));
            }
        }

        private void btnNuevo_Click(object? sender, EventArgs e) => LimpiarFormulario();

        private void LimpiarFormulario()
        {
            _empleadoIdEdicion = 0;
            txtLegajo.Clear();
            txtNombre.Clear();
            txtApellido.Clear();
            txtDocumento.Clear();
            txtEmail.Clear();
            dtpIngreso.Value = DateTime.Today;
            chkActivo.Checked = true;
            for (int i = 0; i < clbConceptos.Items.Count; i++)
                clbConceptos.SetItemChecked(i, false);
            txtLegajo.Focus();
        }

        private void btnGuardar_Click(object? sender, EventArgs e)
        {
            try
            {
                if (cmbArea.SelectedValue is not int areaId)
                {
                    UIHelper.MostrarAdvertencia("Debe seleccionar un área.");
                    return;
                }
                if (cmbRol.SelectedValue is not int rolId)
                {
                    UIHelper.MostrarAdvertencia("Debe seleccionar un rol perteneciente al área.");
                    return;
                }

                var emp = new Empleado
                {
                    Id = _empleadoIdEdicion,
                    Legajo = txtLegajo.Text,
                    Nombre = txtNombre.Text,
                    Apellido = txtApellido.Text,
                    Documento = txtDocumento.Text,
                    Email = txtEmail.Text,
                    FechaIngreso = dtpIngreso.Value.Date,
                    AreaId = areaId,
                    RolId = rolId,
                    Activo = chkActivo.Checked
                };

                _empleadoService.Guardar(emp);
                _empleadoIdEdicion = emp.Id;
                UIHelper.MostrarInfo("Empleado guardado correctamente. Sueldo base asignado automáticamente desde el rol.");
                CargarGrilla();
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
            if (_empleadoIdEdicion == 0)
            {
                UIHelper.MostrarAdvertencia("Seleccione un empleado de la grilla.");
                return;
            }
            if (!UIHelper.Confirmar("¿Desea dar de baja o eliminar al empleado seleccionado?")) return;

            try
            {
                _empleadoService.DarDeBajaOEliminar(_empleadoIdEdicion);
                UIHelper.MostrarInfo("Empleado eliminado correctamente.");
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
                CargarGrilla();
            }
        }

        private void btnGuardarConceptos_Click(object? sender, EventArgs e)
        {
            if (_empleadoIdEdicion == 0)
            {
                UIHelper.MostrarAdvertencia("Seleccione o guarde primero un empleado para asignarle conceptos.");
                return;
            }

            try
            {
                var lista = new List<(int ConceptoId, decimal? ValorPersonalizado)>();
                for (int i = 0; i < _conceptosEspecificos.Count; i++)
                {
                    if (clbConceptos.GetItemChecked(i))
                    {
                        lista.Add((_conceptosEspecificos[i].Id, null));
                    }
                }

                _conceptoService.GuardarAsignacionesEmpleado(_empleadoIdEdicion, lista);
                UIHelper.MostrarInfo("Conceptos asignados al empleado actualizados correctamente.");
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
