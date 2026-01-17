using AgendaAPI.Domain.Dtos;

namespace AgendaAPI.Infrastructure
{
    public interface IUsuarioService
    {
        Task<(int? usuarioId, string mensaje)> RegistrarAsync(UsuarioCreateDto dto);
        Task<object?> ObtenerAsync(int usuarioId);
        Task<IEnumerable<object>> ListarAsync(string? municipio);

    }
}
