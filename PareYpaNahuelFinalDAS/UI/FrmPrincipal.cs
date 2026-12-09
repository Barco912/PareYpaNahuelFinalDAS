using PareYpaNahuelFinalDAS.Datos;
using PareYpaNahuelFinalDAS.Negocio;

namespace PareYpaNahuelFinalDAS.UI
{
    public partial class FrmPrincipal : Form
    {
        private readonly AreaService _areaService = new();
        private readonly RolService _rolService = new();
        private readonly EmpleadoService _empleadoService = new();
        private readonly ConceptoSalarialService _conceptoService = new();
        private readonly ExcelAsistenciaService _asistenciaService = new();
        private readonly LiquidacionService _liquidacionService = new();

        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void FrmPrincipal_Load(object? sender, EventArgs e)
        {
            ActualizarEstadoConexion();
            RefrescarDatos();
        }

        private void AbrirFormulario(Func<Form> factory)
        {
            using var frm = factory();
            frm.ShowDialog(this);
            RefrescarDatos();
        }

        private void AbrirConfigBd()
        {
            using var frm = new FrmConfiguracionBd();
            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                ActualizarEstadoConexion();
                RefrescarDatos();
            }
        }

        private void ActualizarEstadoConexion()
        {
            lblConexion.Text = $"SQL Server: {DatabaseConfig.ServidorActual} | BD: {DatabaseConfig.BaseDatosActual}";
        }

        private void RefrescarDatos()
        {
            try
            {
                var areas = _areaService.ObtenerTodas(soloActivas: true);
                var roles = _rolService.ObtenerTodos(soloActivos: true);
                var empleados = _empleadoService.ObtenerTodos(soloActivos: true);
                var conceptos = _conceptoService.ObtenerTodos(soloActivos: true);
                var hoy = DateTime.Today;
                var asistencias = _asistenciaService.ObtenerPorPeriodo(hoy.Year, hoy.Month);
                var liquidaciones = _liquidacionService.Buscar(hoy.Year, hoy.Month);

                lblAreasVal.Text = areas.Count.ToString();
                lblRolesVal.Text = roles.Count.ToString();
                lblEmpleadosVal.Text = empleados.Count.ToString();
                lblConceptosVal.Text = conceptos.Count.ToString();
                lblAsistenciasVal.Text = asistencias.Count.ToString();
                lblLiquidacionesVal.Text = liquidaciones.Count.ToString();
                lblNetoMesVal.Text = $"${liquidaciones.Sum(l => l.SueldoNeto):N2}";
            }
            catch
            {
                // Ignorar si aún no hay conexión configurada
            }
        }

        private void AbrirAreasRoles(object? sender, EventArgs e) => AbrirFormulario(() => new FrmAreasRoles());
        private void AbrirEmpleados(object? sender, EventArgs e) => AbrirFormulario(() => new FrmEmpleados());
        private void AbrirConceptos(object? sender, EventArgs e) => AbrirFormulario(() => new FrmConceptos());
        private void AbrirFeriados(object? sender, EventArgs e) => AbrirFormulario(() => new FrmFeriados());
        private void AbrirImportar(object? sender, EventArgs e) => AbrirFormulario(() => new FrmImportarAsistencia());
        private void AbrirLiquidacion(object? sender, EventArgs e) => AbrirFormulario(() => new FrmLiquidacion());
        private void AbrirConsultar(object? sender, EventArgs e) => AbrirFormulario(() => new FrmConsultarLiquidaciones());
        private void btnConfigBd_Click(object? sender, EventArgs e) => AbrirConfigBd();
        private void mnuSalir_Click(object? sender, EventArgs e) => Close();
    }
}
