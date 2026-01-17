using AgendaAPI.Domain.Dtos;
using FluentValidation;

namespace AgendaAPI.Application.Validators
{
    public class UsuarioCreateDtoValidator : AbstractValidator<UsuarioCreateDto>
    {
        public UsuarioCreateDtoValidator()
        {
            RuleFor(x => x.Nombre).NotEmpty().MaximumLength(150);
            RuleFor(x => x.Telefono).NotEmpty().Matches(@"^[0-9+() \-]{7,20}$");
            RuleFor(x => x.Pais).NotEmpty();
            RuleFor(x => x.Departamento).NotEmpty();
            RuleFor(x => x.Municipio).NotEmpty();
            RuleFor(x => x.Direccion).NotEmpty();
        }

    }
}
