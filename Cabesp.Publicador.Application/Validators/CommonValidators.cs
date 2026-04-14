using FluentValidation;
using Cabesp.Publicador.Application.DTOs;

namespace Cabesp.Publicador.Application.Validators
{
    public class CreateUsuarioDtoValidator : AbstractValidator<CreateUsuarioDto>
    {
        public CreateUsuarioDtoValidator()
        {
            RuleFor(x => x.Nome)
                .NotEmpty().WithMessage("Nome é obrigatório")
                .MaximumLength(255).WithMessage("Nome deve ter no máximo 255 caracteres");
        }
    }

    public class UpdateUsuarioDtoValidator : AbstractValidator<UpdateUsuarioDto>
    {
        public UpdateUsuarioDtoValidator()
        {
            RuleFor(x => x.UsuarioId)
                .GreaterThan(0).WithMessage("UsuarioId deve ser maior que zero");

            RuleFor(x => x.Nome)
                .NotEmpty().WithMessage("Nome é obrigatório")
                .MaximumLength(255).WithMessage("Nome deve ter no máximo 255 caracteres");
        }
    }

    public class LoginDtoValidator : AbstractValidator<LoginDto>
    {
        public LoginDtoValidator()
        {
            RuleFor(x => x.Username)
                .NotEmpty().WithMessage("Username é obrigatório")
                .MaximumLength(100).WithMessage("Username deve ter no máximo 100 caracteres");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password é obrigatório")
                .MinimumLength(6).WithMessage("Password deve ter no mínimo 6 caracteres");
        }
    }
}

