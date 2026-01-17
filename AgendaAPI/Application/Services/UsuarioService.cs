using AgendaAPI.Domain.Dtos;
using AgendaAPI.Infrastructure;
using FluentValidation;

namespace AgendaAPI.Application.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _repo;
        private readonly IValidator<UsuarioCreateDto> _validator;

        public UsuarioService(IUsuarioRepository repo, IValidator<UsuarioCreateDto> validator)
        {
            _repo = repo;
            _validator = validator;
        }

        public async Task<(int? usuarioId, string mensaje)> RegistrarAsync(UsuarioCreateDto dto)
        {
            var val = await _validator.ValidateAsync(dto);
            if (!val.IsValid)
            {
                var msg = string.Join("; ", val.Errors.Select(e => e.ErrorMessage));
                return (null, msg);
            }
            return await _repo.InsertAsync(dto.Nombre, dto.Telefono, dto.Pais, dto.Departamento, dto.Municipio, dto.Direccion);
        }

        public Task<object?> ObtenerAsync(int usuarioId) => _repo.GetByIdAsync(usuarioId);
        public Task<IEnumerable<object>> ListarAsync(string? municipio) => _repo.ListAsync(municipio);


    }
}
