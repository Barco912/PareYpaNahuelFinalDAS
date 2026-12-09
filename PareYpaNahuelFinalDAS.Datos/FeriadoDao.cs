using Microsoft.Data.SqlClient;
using PareYpaNahuelFinalDAS.Entidades;

namespace PareYpaNahuelFinalDAS.Datos
{
    public class FeriadoDao
    {
        public List<Feriado> ObtenerTodos(bool soloActivos = false)
        {
            var lista = new List<Feriado>();
            const string sql = @"
                SELECT Id, Fecha, Descripcion, Activo
                FROM dbo.Feriados
                WHERE (@SoloActivos = 0 OR Activo = 1)
                ORDER BY Fecha;";

            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@SoloActivos", soloActivos ? 1 : 0);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Feriado
                {
                    Id = reader.GetInt32(0),
                    Fecha = reader.GetDateTime(1),
                    Descripcion = reader.GetString(2),
                    Activo = reader.GetBoolean(3)
                });
            }
            return lista;
        }

        public bool ExisteFecha(DateTime fecha, int? excluirId = null)
        {
            const string sql = @"
                SELECT COUNT(1)
                FROM dbo.Feriados
                WHERE Fecha = @Fecha
                  AND (@ExcluirId IS NULL OR Id <> @ExcluirId);";

            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Fecha", fecha.Date);
            cmd.Parameters.AddWithValue("@ExcluirId", (object?)excluirId ?? DBNull.Value);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public int Insertar(Feriado feriado)
        {
            const string sql = @"
                INSERT INTO dbo.Feriados (Fecha, Descripcion, Activo)
                OUTPUT INSERTED.Id
                VALUES (@Fecha, @Descripcion, @Activo);";

            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Fecha", feriado.Fecha.Date);
            cmd.Parameters.AddWithValue("@Descripcion", feriado.Descripcion.Trim());
            cmd.Parameters.AddWithValue("@Activo", feriado.Activo);
            feriado.Id = Convert.ToInt32(cmd.ExecuteScalar());
            return feriado.Id;
        }

        public void Actualizar(Feriado feriado)
        {
            const string sql = @"
                UPDATE dbo.Feriados
                SET Fecha = @Fecha,
                    Descripcion = @Descripcion,
                    Activo = @Activo
                WHERE Id = @Id;";

            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", feriado.Id);
            cmd.Parameters.AddWithValue("@Fecha", feriado.Fecha.Date);
            cmd.Parameters.AddWithValue("@Descripcion", feriado.Descripcion.Trim());
            cmd.Parameters.AddWithValue("@Activo", feriado.Activo);
            cmd.ExecuteNonQuery();
        }

        public void Eliminar(int id)
        {
            const string sql = "DELETE FROM dbo.Feriados WHERE Id = @Id;";
            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.ExecuteNonQuery();
        }
    }
}
