using EstacionamentoDomain;
using FluentValidation;

namespace EstacionamentoService.Validators
{
    public class ClienteValidator : AbstractValidator<Cliente>
    {
        public ClienteValidator()
        {
            RuleFor(cliente => cliente.Nome)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("O nome é obrigatório.")
                .Length(3, 100).WithMessage("O nome deve ter entre 3 e 100 caracteres.");
            RuleFor(cliente => cliente.Cpf)
                .MaximumLength(11).WithMessage("O CPF aceita até 11 números.")
                .Must(cpf => cpf == null || cpf.All(char.IsAsciiDigit))
                .WithMessage("O CPF deve conter apenas números.");
            RuleFor(cliente => cliente.Telefone)
                .MaximumLength(15).WithMessage("O telefone deve ter até 15 caracteres.");
            RuleFor(cliente => cliente.Email)
                .Cascade(CascadeMode.Stop)
                .MaximumLength(100).WithMessage("O e-mail deve ter até 100 caracteres.")
                .EmailAddress().WithMessage("Informe um e-mail válido.")
                .When(cliente => !string.IsNullOrEmpty(cliente.Email));
        }

    }
}
