using Microsoft.Data.SqlClient;
using PareYpaNahuelFinalDAS.Entidades;

namespace PareYpaNahuelFinalDAS.Datos
{
    public class EmpleadoDao
    {
        private const string SelectBase = @"
            SELECT e.Id, e.Legajo, e.Nombre, e.Apellido, e.Documento, e.Email, e.FechaIngreso,
                   e.AreaId, a.Nombre AS AreaNombre,
                   e.RolId, r.Nombre AS RolNombre, r.SueldoBase,
                   e.Activo
            FROM dbo.Empleados e
            INNER JOIN dbo.Areas a ON a.Id = e.AreaId
            INNER JOIN dbo.Roles r ON r.Id = e.RolId";

        public List<Empleado> ObtenerTodos(string? filtro = null, int? areaId = null, bool soloActivos = false)
        {
            var lista = new List<Empleado>();
            string sql = SelectBase + @"
                WHERE (@SoloActivos = 0 OR e.Activo = 1)
                  AND (@AreaId IS NULL OR e.AreaId = @AreaId)
                  AND (@Filtro IS NULL
                       OR e.Legajo LIKE '%' + @Filtro + '%'
                       OR e.Nombre LIKE '%' + @Filtro + '%'
                       OR e.Apellido LIKE '%' + @Filtro + '%'
                       OR e.Documento LIKE '%' + @Filtro + '%')
                ORDER BY e.Legajo;";

            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@SoloActivos", soloActivos ? 1 : 0);
            cmd.Parameters.AddWithValue("@AreaId", (object?)areaId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Filtro", string.IsNullOrWhiteSpace(filtro) ? DBNull.Value : filtro.Trim());

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(Mapear(reader));
            }
            return lista;
        }

        public Empleado? ObtenerPorId(int id)
        {
            string sql = SelectBase + " WHERE e.Id = @Id;";
            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", id);

            using var reader = cmd.ExecuteReader();
            return reader.Read() ? Mapear(reader) : null;
        }

        public Empleado? ObtenerPorLegajo(string legajo)
        {
            string sql = SelectBase + " WHERE LOWER(LTRIM(RTRIM(e.Legajo))) = LOWER(LTRIM(RTRIM(@Legajo)));";
            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Legajo", legajo);

            using var reader = cmd.ExecuteReader();
            return reader.Read() ? Mapear(reader) : null;
        }

        public bool ExisteLegajo(string legajo, int? excluirId = null)
        {
            const string sql = @"
                SELECT COUNT(1)
                FROM dbo.Empleados
                WHERE LOWER(LTRIM(RTRIM(Legajo))) = LOWER(LTRIM(RTRIM(@Legajo)))
                  AND (@ExcluirId IS NULL OR Id <> @ExcluirId);";

            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Legajo", legajo);
            cmd.Parameters.AddWithValue("@ExcluirId", (object?)excluirId ?? DBNull.Value);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public bool ExisteDocumento(string documento, int? excluirId = null)
        {
            const string sql = @"
                SELECT COUNT(1)
                FROM dbo.Empleados
                WHERE LOWER(LTRIM(RTRIM(Documento))) = LOWER(LTRIM(RTRIM(@Documento)))
                  AND (@ExcluirId IS NULL OR Id <> @ExcluirId);";

            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Documento", documento);
            cmd.Parameters.AddWithValue("@ExcluirId", (object?)excluirId ?? DBNull.Value);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public int Insertar(Empleado emp)
        {
            const string sql = @"
                INSERT INTO dbo.Empleados (Legajo, Nombre, Apellido, Documento, Email, FechaIngreso, AreaId, RolId, Activo)
                OUTPUT INSERTED.Id
                VALUES (@Legajo, @Nombre, @Apellido, @Documento, @Email, @FechaIngreso, @AreaId, @RolId, @Activo);";

            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            CargarParametros(cmd, emp);
            emp.Id = Convert.ToInt32(cmd.ExecuteScalar());
            return emp.Id;
        }

        public void Actualizar(Empleado emp)
        {
            const string sql = @"
                UPDATE dbo.Empleados
                SET Legajo = @Legajo,
                    Nombre = @Nombre,
                    Apellido = @Apellido,
                    Documento = @Documento,
                    Email = @Email,
                    FechaIngreso = @FechaIngreso,
                    AreaId = @AreaId,
                    RolId = @RolId,
                    Activo = @Activo
                WHERE Id = @Id;";

            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", emp.Id);
            CargarParametros(cmd, emp);
            cmd.ExecuteNonQuery();
        }

        public bool TieneMovimientosAsociados(int empleadoId)
        {
            const string sql = @"
                SELECT CASE WHEN EXISTS (SELECT 1 FROM dbo.RegistrosAsistencia WHERE EmpleadoId = @EmpleadoId)
                              OR EXISTS (SELECT 1 FROM dbo.Liquidaciones WHERE EmpleadoId = @EmpleadoId)
                       THEN 1 ELSE 0 END;";

            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@EmpleadoId", empleadoId);
            return Convert.ToInt32(cmd.ExecuteScalar()) == 1;
        }

        public void Eliminar(int empleadoId)
        {
            const string sql = "DELETE FROM dbo.Empleados WHERE Id = @Id;";
            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", empleadoId);
            cmd.ExecuteNonQuery();
        }

        private static void CargarParametros(SqlCommand cmd, Empleado emp)
        {
            cmd.Parameters.AddWithValue("@Legajo", emp.Legajo.Trim());
            cmd.Parameters.AddWithValue("@Nombre", emp.Nombre.Trim());
            cmd.Parameters.AddWithValue("@Apellido", emp.Apellido.Trim());
            cmd.Parameters.AddWithValue("@Documento", emp.Documento.Trim());
            cmd.Parameters.AddWithValue("@Email", (emp.Email ?? string.Empty).Trim());
            cmd.Parameters.AddWithValue("@FechaIngreso", emp.FechaIngreso.Date);
            cmd.Parameters.AddWithValue("@AreaId", emp.AreaId);
            cmd.Parameters.AddWithValue("@RolId", emp.RolId);
            cmd.Parameters.AddWithValue("@Activo", emp.Activo);
        }

        private static Empleado Mapear(SqlDataReader reader) => new Empleado
        {
            Id = reader.GetInt32(0),
            Legajo = reader.GetString(1),
            Nombre = reader.GetString(2),
            Apellido = reader.GetString(3),
            Documento = reader.GetString(4),
            Email = reader.GetString(5),
            FechaIngreso = reader.GetDateTime(6),
            AreaId = reader.GetInt32(7),
            AreaNombre = reader.GetString(8),
            RolId = reader.GetInt32(9),
            RolNombre = reader.GetString(10),
            SueldoBase = reader.GetDecimal(11),
            Activo = reader.GetBoolean(12)
        };
    }
}
