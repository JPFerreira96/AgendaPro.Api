using Agenda.Api.DTOs;
using FluentValidation;

namespace Agenda.Api.Validators
{
    public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
    {
        public RegisterRequestValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Nome obrigatório");
            RuleFor(x => x.Email).NotEmpty().EmailAddress().WithMessage("E-mail inválido");
            RuleFor(x => x.Password).NotEmpty().MinimumLength(6).WithMessage("Senha com mínimo 6 caracteres");
        }
    }
}
