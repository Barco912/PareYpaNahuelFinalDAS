using PareYpaNahuelFinalDAS.Datos;
using PareYpaNahuelFinalDAS.UI;

namespace PareYpaNahuelFinalDAS
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal de la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Intentar detectar automáticamente SQL Server y LiquidacionSueldosDB al iniciar
            var detect = DatabaseConfig.AutoDetectarServidor();
            if (!detect.Exito || !detect.BaseDatosExiste)
            {
                using var frmConfig = new FrmConfiguracionBd();
                if (frmConfig.ShowDialog() != DialogResult.OK)
                {
                    return;
                }
            }

            Application.Run(new FrmPrincipal());
        }
    }
}
