using System.Windows.Forms;

namespace PareYpaNahuelFinalDAS.UI
{
    public static class UIHelper
    {
        public static void MostrarError(string mensaje, string titulo = "Error")
            => MessageBox.Show(mensaje, titulo, MessageBoxButtons.OK, MessageBoxIcon.Error);

        public static void MostrarAdvertencia(string mensaje, string titulo = "Validación")
            => MessageBox.Show(mensaje, titulo, MessageBoxButtons.OK, MessageBoxIcon.Warning);

        public static void MostrarInfo(string mensaje, string titulo = "Información")
            => MessageBox.Show(mensaje, titulo, MessageBoxButtons.OK, MessageBoxIcon.Information);

        public static bool Confirmar(string mensaje, string titulo = "Confirmar")
            => MessageBox.Show(mensaje, titulo, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
    }
}
