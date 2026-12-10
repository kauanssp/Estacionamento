using EstacionamentoDomain;
using FluentValidation;

namespace EstacionamentoService.Validators
{
    public class TipoVeiculoValidator : AbstractValidator<TipoVeiculo>
    {
        public TipoVeiculoValidator()
        {
            RuleFor(tipo => tipo.Descricao)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("A descrição é obrigatória.")
                .Length(3, 30).WithMessage("A descrição deve ter entre 3 e 30 caracteres.");

            RuleFor(tipo => tipo.ValorHora)
                .GreaterThan(0).WithMessage("O valor por hora deve ser maior que zero.")
                .PrecisionScale(10, 2, true).WithMessage("Informe um valor por hora com até duas casas decimais.");

        }
    }
}
