using Microsoft.Data.SqlClient;

namespace PareYpaNahuelFinalDAS.Datos
{
    public static class SqlExceptionHelper
    {
        public static string ObtenerMensajeAmigable(SqlException ex)
        {
            if (ex == null) return "Error desconocido de base de datos.";

            return ex.Number switch
            {
                -1 or 2 or 53 => "No se pudo establecer conexión con el servidor SQL Server. Verifique que el servicio esté iniciado y el nombre de instancia sea correcto.",
                4060 => "La base de datos no existe o no se tiene acceso a ella.",
                18456 => "Error de autenticación con SQL Server. Verifique usuario y contraseña.",
                547 => "No se puede completar la operación porque existen registros relacionados o se viola una restricción de integridad referencial (área/rol/empleado/liquidación).",
                2601 or 2627 => "Ya existe un registro con el mismo valor único (por ejemplo: legajo, documento, código, nombre único o liquidación duplicada para el empleado y período).",
                1205 => "Se produjo un bloqueo temporal (deadlock) en la base de datos. Intente nuevamente.",
                _ => $"Error de SQL Server ({ex.Number}): {ex.Message}"
            };
        }
    }
}
