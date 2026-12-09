using Microsoft.Data.SqlClient;
using PareYpaNahuelFinalDAS.Entidades;

namespace PareYpaNahuelFinalDAS.Datos
{
    public class AreaDao
    {
        public List<Area> ObtenerTodas(bool soloActivas = false)
        {
            var lista = new List<Area>();
            string sql = @"
                SELECT Id, Nombre, Descripcion, Activo
                FROM dbo.Areas
                WHERE (@SoloActivas = 0 OR Activo = 1)
                ORDER BY Nombre;";

            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@SoloActivas", soloActivas ? 1 : 0);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(Mapear(reader));
            }
            return lista;
        }

        public Area? ObtenerPorId(int id)
        {
            const string sql = "SELECT Id, Nombre, Descripcion, Activo FROM dbo.Areas WHERE Id = @Id;";
            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", id);

            using var reader = cmd.ExecuteReader();
            return reader.Read() ? Mapear(reader) : null;
        }

        public Area? ObtenerPorNombre(string nombre)
        {
            const string sql = "SELECT Id, Nombre, Descripcion, Activo FROM dbo.Areas WHERE LOWER(LTRIM(RTRIM(Nombre))) = LOWER(LTRIM(RTRIM(@Nombre)));";
            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Nombre", nombre);

            using var reader = cmd.ExecuteReader();
            return reader.Read() ? Mapear(reader) : null;
        }

        public bool ExisteNombre(string nombre, int? excluirId = null)
        {
            const string sql = @"
                SELECT COUNT(1)
                FROM dbo.Areas
                WHERE LOWER(LTRIM(RTRIM(Nombre))) = LOWER(LTRIM(RTRIM(@Nombre)))
                  AND (@ExcluirId IS NULL OR Id <> @ExcluirId);";

            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Nombre", nombre);
            cmd.Parameters.AddWithValue("@ExcluirId", (object?)excluirId ?? DBNull.Value);

            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public int Insertar(Area area)
        {
            const string sql = @"
                INSERT INTO dbo.Areas (Nombre, Descripcion, Activo)
                OUTPUT INSERTED.Id
                VALUES (@Nombre, @Descripcion, @Activo);";

            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Nombre", area.Nombre.Trim());
            cmd.Parameters.AddWithValue("@Descripcion", (area.Descripcion ?? string.Empty).Trim());
            cmd.Parameters.AddWithValue("@Activo", area.Activo);

            area.Id = Convert.ToInt32(cmd.ExecuteScalar());
            return area.Id;
        }

        public void Actualizar(Area area)
        {
            const string sql = @"
                UPDATE dbo.Areas
                SET Nombre = @Nombre,
                    Descripcion = @Descripcion,
                    Activo = @Activo
                WHERE Id = @Id;";

            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", area.Id);
            cmd.Parameters.AddWithValue("@Nombre", area.Nombre.Trim());
            cmd.Parameters.AddWithValue("@Descripcion", (area.Descripcion ?? string.Empty).Trim());
            cmd.Parameters.AddWithValue("@Activo", area.Activo);

            cmd.ExecuteNonQuery();
        }

        public bool TieneRolesOEmpleados(int areaId)
        {
            const string sql = @"
                SELECT CASE WHEN EXISTS (SELECT 1 FROM dbo.Roles WHERE AreaId = @AreaId)
                              OR EXISTS (SELECT 1 FROM dbo.Empleados WHERE AreaId = @AreaId)
                       THEN 1 ELSE 0 END;";

            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@AreaId", areaId);
            return Convert.ToInt32(cmd.ExecuteScalar()) == 1;
        }

        public void Eliminar(int areaId)
        {
            const string sql = "DELETE FROM dbo.Areas WHERE Id = @Id;";
            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", areaId);
            cmd.ExecuteNonQuery();
        }

        private static Area Mapear(SqlDataReader reader) => new Area
        {
            Id = reader.GetInt32(0),
            Nombre = reader.GetString(1),
            Descripcion = reader.GetString(2),
            Activo = reader.GetBoolean(3)
        };
    }
}
