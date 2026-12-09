using PareYpaNahuelFinalDAS.Datos;

namespace PareYpaNahuelFinalDAS.UI
{
    public partial class FrmConfiguracionBd : Form
    {
        public FrmConfiguracionBd()
        {
            InitializeComponent();
            txtServidor.Text = DatabaseConfig.ServidorActual;
            txtBaseDatos.Text = DatabaseConfig.BaseDatosActual;
        }

        private void FrmConfiguracionBd_Load(object? sender, EventArgs e)
        {
            EjecutarAutoDeteccion();
        }

        private void chkWindowsAuth_CheckedChanged(object? sender, EventArgs e)
        {
            bool sqlAuth = !chkWindowsAuth.Checked;
            txtUsuario.Enabled = sqlAuth;
            txtPassword.Enabled = sqlAuth;
        }

        private string ConstruirCadenaActual() => DatabaseConfig.ConstruirCadena(
            txtServidor.Text.Trim(),
            txtBaseDatos.Text.Trim(),
            chkWindowsAuth.Checked,
            txtUsuario.Text.Trim(),
            txtPassword.Text);

        private void AgregarLog(string msg)
        {
            if (InvokeRequired)
            {
                Invoke(() => AgregarLog(msg));
                return;
            }
            txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {msg}{Environment.NewLine}");
        }

        private void btnAutoDetectar_Click(object? sender, EventArgs e) => EjecutarAutoDeteccion();

        private void EjecutarAutoDeteccion()
        {
            txtLog.Clear();
            var progreso = new Progress<string>(AgregarLog);
            var res = DatabaseConfig.AutoDetectarServidor(progreso);
            if (!string.IsNullOrWhiteSpace(res.Servidor))
                txtServidor.Text = res.Servidor;
            AgregarLog(res.Mensaje);
        }

        private void btnProbar_Click(object? sender, EventArgs e)
        {
            var cadena = ConstruirCadenaActual();
            var (exito, mensaje) = DatabaseConfig.ProbarConexion(cadena);
            AgregarLog(mensaje);
            if (exito)
                UIHelper.MostrarInfo(mensaje, "Conexión Exitosa");
            else
                UIHelper.MostrarError(mensaje, "Error de Conexión");
        }

        private void btnCrearBd_Click(object? sender, EventArgs e)
        {
            string servidor = txtServidor.Text.Trim();
            if (string.IsNullOrWhiteSpace(servidor))
            {
                UIHelper.MostrarAdvertencia("Ingrese el nombre del servidor SQL Server.");
                return;
            }

            if (!UIHelper.Confirmar(
                $"Se creará/reinicializará la base de datos 'LiquidacionSueldosDB' en '{servidor}' con las tablas y datos iniciales.\n¿Desea continuar?"))
            {
                return;
            }

            var progreso = new Progress<string>(AgregarLog);
            var (exito, mensaje) = DatabaseConfig.CrearEInicializarBaseDeDatos(servidor, progreso);
            if (exito)
                UIHelper.MostrarInfo(mensaje, "Inicialización Completa");
            else
                UIHelper.MostrarError(mensaje, "Error al Inicializar");
        }

        private void btnAceptar_Click(object? sender, EventArgs e)
        {
            var cadena = ConstruirCadenaActual();
            var (exito, mensaje) = DatabaseConfig.ProbarConexion(cadena);
            if (!exito)
            {
                UIHelper.MostrarError($"No se pudo conectar con la base de datos:\n{mensaje}");
                return;
            }

            DatabaseConfig.ConnectionString = cadena;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
