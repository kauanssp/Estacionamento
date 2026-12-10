using EstacionamentoDomain;
using FluentValidation;

namespace EstacionamentoService.Validators
{
    public class FuncionarioValidator : AbstractValidator<Funcionario>
    {
        public FuncionarioValidator()
        {
            RuleFor(funcionario => funcionario.Nome)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("O nome é obrigatório.")
                .Length(3, 100).WithMessage("O nome deve ter entre 3 e 100 caracteres.");
            RuleFor(funcionario => funcionario.Cpf)
                .MaximumLength(11).WithMessage("O CPF aceita até 11 números.")
                .Must(cpf => cpf == null || cpf.All(char.IsAsciiDigit))
                .WithMessage("O CPF deve conter apenas números.");
            RuleFor(funcionario => funcionario.Telefone)
                .MaximumLength(15).WithMessage("O telefone deve ter até 15 caracteres.");
            RuleFor(funcionario => funcionario.Cargo)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("O cargo é obrigatório.")
                .Length(3, 50).WithMessage("O cargo deve ter entre 3 e 50 caracteres.");
            RuleFor(funcionario => funcionario.Salario)
                .GreaterThan(0).WithMessage("O salário deve ser maior que zero.")
                .PrecisionScale(10, 2, true).WithMessage("Informe um salário válido com até duas casas decimais.");
        }
    }
}
