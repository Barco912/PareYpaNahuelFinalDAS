using Microsoft.Data.SqlClient;
using PareYpaNahuelFinalDAS.Entidades;

namespace PareYpaNahuelFinalDAS.Datos
{
    public class ConceptoSalarialDao
    {
        public List<ConceptoSalarial> ObtenerTodos(bool soloActivos = false)
        {
            var lista = new List<ConceptoSalarial>();
            const string sql = @"
                SELECT Id, Codigo, Nombre, Tipo, TipoCalculo, Valor, AplicaATodos, Activo
                FROM dbo.ConceptosSalariales
                WHERE (@SoloActivos = 0 OR Activo = 1)
                ORDER BY Tipo, Nombre;";

            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@SoloActivos", soloActivos ? 1 : 0);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(Mapear(reader));
            }
            return lista;
        }

        public ConceptoSalarial? ObtenerPorId(int id)
        {
            const string sql = @"
                SELECT Id, Codigo, Nombre, Tipo, TipoCalculo, Valor, AplicaATodos, Activo
                FROM dbo.ConceptosSalariales
                WHERE Id = @Id;";

            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", id);

            using var reader = cmd.ExecuteReader();
            return reader.Read() ? Mapear(reader) : null;
        }

        public bool ExisteCodigo(string codigo, int? excluirId = null)
        {
            const string sql = @"
                SELECT COUNT(1)
                FROM dbo.ConceptosSalariales
                WHERE LOWER(LTRIM(RTRIM(Codigo))) = LOWER(LTRIM(RTRIM(@Codigo)))
                  AND (@ExcluirId IS NULL OR Id <> @ExcluirId);";

            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Codigo", codigo);
            cmd.Parameters.AddWithValue("@ExcluirId", (object?)excluirId ?? DBNull.Value);

            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public int Insertar(ConceptoSalarial concepto)
        {
            const string sql = @"
                INSERT INTO dbo.ConceptosSalariales (Codigo, Nombre, Tipo, TipoCalculo, Valor, AplicaATodos, Activo)
                OUTPUT INSERTED.Id
                VALUES (@Codigo, @Nombre, @Tipo, @TipoCalculo, @Valor, @AplicaATodos, @Activo);";

            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            CargarParametros(cmd, concepto);
            concepto.Id = Convert.ToInt32(cmd.ExecuteScalar());
            return concepto.Id;
        }

        public void Actualizar(ConceptoSalarial concepto)
        {
            const string sql = @"
                UPDATE dbo.ConceptosSalariales
                SET Codigo = @Codigo,
                    Nombre = @Nombre,
                    Tipo = @Tipo,
                    TipoCalculo = @TipoCalculo,
                    Valor = @Valor,
                    AplicaATodos = @AplicaATodos,
                    Activo = @Activo
                WHERE Id = @Id;";

            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", concepto.Id);
            CargarParametros(cmd, concepto);
            cmd.ExecuteNonQuery();
        }

        public bool EstaEnUsoEnLiquidaciones(int conceptoId)
        {
            const string sql = "SELECT COUNT(1) FROM dbo.LiquidacionDetalles WHERE ConceptoId = @ConceptoId;";
            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ConceptoId", conceptoId);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public void Eliminar(int conceptoId)
        {
            const string sql = "DELETE FROM dbo.ConceptosSalariales WHERE Id = @Id;";
            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", conceptoId);
            cmd.ExecuteNonQuery();
        }

        public List<EmpleadoConcepto> ObtenerAsignacionesPorEmpleado(int empleadoId)
        {
            var lista = new List<EmpleadoConcepto>();
            const string sql = @"
                SELECT ec.Id, ec.EmpleadoId, ec.ConceptoId,
                       c.Codigo, c.Nombre, c.Tipo, c.TipoCalculo, c.Valor,
                       ec.ValorPersonalizado, ec.Activo
                FROM dbo.EmpleadoConceptos ec
                INNER JOIN dbo.ConceptosSalariales c ON c.Id = ec.ConceptoId
                WHERE ec.EmpleadoId = @EmpleadoId
                  AND c.Activo = 1
                ORDER BY c.Tipo, c.Nombre;";

            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@EmpleadoId", empleadoId);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new EmpleadoConcepto
                {
                    Id = reader.GetInt32(0),
                    EmpleadoId = reader.GetInt32(1),
                    ConceptoId = reader.GetInt32(2),
                    ConceptoCodigo = reader.GetString(3),
                    ConceptoNombre = reader.GetString(4),
                    Tipo = (TipoConcepto)reader.GetByte(5),
                    TipoCalculo = (TipoCalculoConcepto)reader.GetByte(6),
                    ValorConcepto = reader.GetDecimal(7),
                    ValorPersonalizado = reader.IsDBNull(8) ? null : reader.GetDecimal(8),
                    Activo = reader.GetBoolean(9)
                });
            }
            return lista;
        }

        public void GuardarAsignacionesEmpleado(int empleadoId, List<(int ConceptoId, decimal? ValorPersonalizado)> asignaciones)
        {
            using var conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();
            using var tx = conn.BeginTransaction();
            try
            {
                const string deleteSql = "DELETE FROM dbo.EmpleadoConceptos WHERE EmpleadoId = @EmpleadoId;";
                using (var cmdDel = new SqlCommand(deleteSql, conn, tx))
                {
                    cmdDel.Parameters.AddWithValue("@EmpleadoId", empleadoId);
                    cmdDel.ExecuteNonQuery();
                }

                const string insertSql = @"
                    INSERT INTO dbo.EmpleadoConceptos (EmpleadoId, ConceptoId, ValorPersonalizado, Activo)
                    VALUES (@EmpleadoId, @ConceptoId, @ValorPersonalizado, 1);";

                foreach (var (conceptoId, valorPersonalizado) in asignaciones)
                {
                    using var cmdIns = new SqlCommand(insertSql, conn, tx);
                    cmdIns.Parameters.AddWithValue("@EmpleadoId", empleadoId);
                    cmdIns.Parameters.AddWithValue("@ConceptoId", conceptoId);
                    cmdIns.Parameters.AddWithValue("@ValorPersonalizado", (object?)valorPersonalizado ?? DBNull.Value);
                    cmdIns.ExecuteNonQuery();
                }

                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        private static void CargarParametros(SqlCommand cmd, ConceptoSalarial c)
        {
            cmd.Parameters.AddWithValue("@Codigo", c.Codigo.Trim().ToUpperInvariant());
            cmd.Parameters.AddWithValue("@Nombre", c.Nombre.Trim());
            cmd.Parameters.AddWithValue("@Tipo", (byte)c.Tipo);
            cmd.Parameters.AddWithValue("@TipoCalculo", (byte)c.TipoCalculo);
            cmd.Parameters.AddWithValue("@Valor", c.Valor);
            cmd.Parameters.AddWithValue("@AplicaATodos", c.AplicaATodos);
            cmd.Parameters.AddWithValue("@Activo", c.Activo);
        }

        private static ConceptoSalarial Mapear(SqlDataReader reader) => new ConceptoSalarial
        {
            Id = reader.GetInt32(0),
            Codigo = reader.GetString(1),
            Nombre = reader.GetString(2),
            Tipo = (TipoConcepto)reader.GetByte(3),
            TipoCalculo = (TipoCalculoConcepto)reader.GetByte(4),
            Valor = reader.GetDecimal(5),
            AplicaATodos = reader.GetBoolean(6),
            Activo = reader.GetBoolean(7)
        };
    }
}
