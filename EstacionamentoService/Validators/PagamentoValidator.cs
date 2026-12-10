using EstacionamentoDomain;
using FluentValidation;

namespace EstacionamentoService.Validators
{
    public class PagamentoValidator : AbstractValidator<Pagamento>
    {
        public PagamentoValidator()
        {
            RuleFor(pagamento => pagamento.Estadia)
                .NotNull().WithMessage("A estadia é obrigatória.");
            RuleFor(pagamento => pagamento.Valor)
                .GreaterThan(0).WithMessage("O pagamento deve ser maior que zero.")
                .PrecisionScale(10, 2, true).WithMessage("Informe um valor válido com até duas casas decimais.");
            RuleFor(pagamento => pagamento.DataPagamento)
                .NotEmpty().WithMessage("A data do pagamento é obrigatória.")
                .LessThanOrEqualTo(_ => DateTime.Now)
                .WithMessage("A data do pagamento não pode ser futura.");
            RuleFor(pagamento => pagamento.FormaPagamento)
                .Must(forma => forma is "Dinheiro" or "Pix" or "Débito" or "Crédito")
                .WithMessage("Escolha Dinheiro, Pix, Débito ou Crédito.");
        }
    }
}
