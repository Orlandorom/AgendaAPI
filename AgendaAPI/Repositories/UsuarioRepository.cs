using AgendaAPI.Infrastructure;
using Dapper;
using Npgsql;
using System.Data;

namespace AgendaAPI.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly string _connString;
        private NpgsqlConnection CreateConn() => new(_connString);

        public UsuarioRepository(IConfiguration cfg)
        {
            _connString = cfg.GetConnectionString("Postgres")!;
        }

        public async Task<(int? usuarioId, string mensaje)> InsertAsync(
            string nombre, string telefono, string pais, string departamento, string municipio, string direccion)
        {
            using var conn = CreateConn();

            var sql = "SELECT * FROM core.sp_usuario_insert(@p_nombre, @p_telefono, @p_pais, @p_departamento, @p_municipio, @p_direccion)";
            var result = await conn.QueryAsync<(int?, string)>(sql,
                new { p_nombre = nombre, p_telefono = telefono, p_pais = pais, p_departamento = departamento, p_municipio = municipio, p_direccion = direccion });

            return result.FirstOrDefault();
        }
        public async Task<object?> GetByIdAsync(int usuarioId)
        {
            using var conn = CreateConn();

            var sql = "SELECT * FROM core.sp_usuario_get_by_id(@p_usuario_id)";
            var result = await conn.QueryAsync(sql, new { p_usuario_id = usuarioId });

            return result.FirstOrDefault();
        }
        public async Task<IEnumerable<object>> ListAsync(string? municipio)
        {
            using var conn = CreateConn();

            var sql = "SELECT * FROM core.sp_usuario_list(@p_municipio)";
            var result = await conn.QueryAsync(sql, new { p_municipio = municipio });

            return result;
        }


    }
}
