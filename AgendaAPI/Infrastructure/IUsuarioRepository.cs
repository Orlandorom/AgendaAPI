namespace AgendaAPI.Infrastructure
{
    public interface IUsuarioRepository
    {
        Task<(int? usuarioId, string mensaje)> InsertAsync(string nombre, string telefono, string pais, string departamento, string municipio, string direccion);
        Task<object?> GetByIdAsync(int usuarioId);
        Task<IEnumerable<object>> ListAsync(string? municipio);

    }
}
