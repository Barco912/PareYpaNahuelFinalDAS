using Microsoft.Data.SqlClient;
using PareYpaNahuelFinalDAS.Entidades;

namespace PareYpaNahuelFinalDAS.Datos
{
    public class RolDao
    {
        public List<Rol> ObtenerTodos(int? areaId = null, bool soloActivos = false)
        {
            var lista = new List<Rol>();
            const string sql = @"
                SELECT r.Id, r.AreaId, a.Nombre AS AreaNombre, r.Nombre, r.SueldoBase, r.Activo
                FROM dbo.Roles r
                INNER JOIN dbo.Areas a ON a.Id = r.AreaId
                WHERE (@AreaId IS NULL OR r.AreaId = @AreaId)
                  AND (@SoloActivos = 0 OR r.Activo = 1)
                ORDER BY a.Nombre, r.Nombre;";

            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@AreaId", (object?)areaId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@SoloActivos", soloActivos ? 1 : 0);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(Mapear(reader));
            }
            return lista;
        }

        public Rol? ObtenerPorId(int id)
        {
            const string sql = @"
                SELECT r.Id, r.AreaId, a.Nombre AS AreaNombre, r.Nombre, r.SueldoBase, r.Activo
                FROM dbo.Roles r
                INNER JOIN dbo.Areas a ON a.Id = r.AreaId
                WHERE r.Id = @Id;";

            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", id);

            using var reader = cmd.ExecuteReader();
            return reader.Read() ? Mapear(reader) : null;
        }

        public bool ExisteNombreEnArea(int areaId, string nombre, int? excluirId = null)
        {
            const string sql = @"
                SELECT COUNT(1)
                FROM dbo.Roles
                WHERE AreaId = @AreaId
                  AND LOWER(LTRIM(RTRIM(Nombre))) = LOWER(LTRIM(RTRIM(@Nombre)))
                  AND (@ExcluirId IS NULL OR Id <> @ExcluirId);";

            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@AreaId", areaId);
            cmd.Parameters.AddWithValue("@Nombre", nombre);
            cmd.Parameters.AddWithValue("@ExcluirId", (object?)excluirId ?? DBNull.Value);

            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public bool TieneEmpleadosAsociados(int rolId)
        {
            const string sql = "SELECT COUNT(1) FROM dbo.Empleados WHERE RolId = @RolId;";
            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@RolId", rolId);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public int Insertar(Rol rol)
        {
            const string sql = @"
                INSERT INTO dbo.Roles (AreaId, Nombre, SueldoBase, Activo)
                OUTPUT INSERTED.Id
                VALUES (@AreaId, @Nombre, @SueldoBase, @Activo);";

            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@AreaId", rol.AreaId);
            cmd.Parameters.AddWithValue("@Nombre", rol.Nombre.Trim());
            cmd.Parameters.AddWithValue("@SueldoBase", rol.SueldoBase);
            cmd.Parameters.AddWithValue("@Activo", rol.Activo);

            rol.Id = Convert.ToInt32(cmd.ExecuteScalar());
            return rol.Id;
        }

        public void Actualizar(Rol rol)
        {
            const string sql = @"
                UPDATE dbo.Roles
                SET AreaId = @AreaId,
                    Nombre = @Nombre,
                    SueldoBase = @SueldoBase,
                    Activo = @Activo
                WHERE Id = @Id;";

            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", rol.Id);
            cmd.Parameters.AddWithValue("@AreaId", rol.AreaId);
            cmd.Parameters.AddWithValue("@Nombre", rol.Nombre.Trim());
            cmd.Parameters.AddWithValue("@SueldoBase", rol.SueldoBase);
            cmd.Parameters.AddWithValue("@Activo", rol.Activo);

            cmd.ExecuteNonQuery();
        }

        public void Eliminar(int rolId)
        {
            const string sql = "DELETE FROM dbo.Roles WHERE Id = @Id;";
            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", rolId);
            cmd.ExecuteNonQuery();
        }

        private static Rol Mapear(SqlDataReader reader) => new Rol
        {
            Id = reader.GetInt32(0),
            AreaId = reader.GetInt32(1),
            AreaNombre = reader.GetString(2),
            Nombre = reader.GetString(3),
            SueldoBase = reader.GetDecimal(4),
            Activo = reader.GetBoolean(5)
        };
    }
}
