using EstacionamentoDomain;
using FluentValidation;

namespace EstacionamentoService.Validators
{
    public class EstadiaValidator : AbstractValidator<Estadia>
    {
        public EstadiaValidator()
        {
            Include(new EstadiaEdicaoValidator());
            RuleFor(estadia => estadia.Veiculo)
                .NotNull().WithMessage("O veículo é obrigatório.");
            RuleFor(estadia => estadia.DataHoraEntrada)
                .NotEmpty().WithMessage("O horário de entrada é obrigatório.")
                .LessThanOrEqualTo(_ => DateTime.Now)
                .WithMessage("O horário de entrada não pode ser futuro.");
            RuleFor(estadia => estadia.DataHoraSaida)
                .GreaterThanOrEqualTo(estadia => (DateTime?)estadia.DataHoraEntrada)
                .WithMessage("A saída não pode ser anterior à entrada.")
                .When(estadia => estadia.DataHoraSaida.HasValue);
            RuleFor(estadia => estadia.ValorTotal)
                .GreaterThanOrEqualTo(0).WithMessage("O valor total não pode ser negativo.")
                .PrecisionScale(10, 2, true).WithMessage("Informe um total válido com até duas casas decimais.");
            RuleFor(estadia => estadia.ValorTotal)
                .Equal(0).WithMessage("A estadia em aberto ainda não tem um valor final.")
                .When(estadia => estadia.DataHoraSaida is null);
            RuleFor(estadia => estadia.Pagamentos)
                .NotNull().WithMessage("Informe a lista de pagamentos.")
                .Empty().When(estadia => estadia.DataHoraSaida is null, ApplyConditionTo.CurrentValidator)
                .WithMessage("A estadia deve ser encerrada para receber pagamentos.");
            RuleForEach(estadia => estadia.Pagamentos)
                .NotNull().WithMessage("Informe um pagamento válido.")
                .SetValidator(new PagamentoValidator());

            When(estadia => estadia.DataHoraSaida.HasValue, () =>
            {
                RuleFor(estadia => estadia.Veiculo.TipoVeiculo)
                    .NotNull().WithMessage("O tipo de veículo é obrigatório para calcular a cobrança.")
                    .When(estadia => estadia.Veiculo is not null);
                RuleFor(estadia => estadia.ValorTotal)
                    .Must((estadia, total) => total == CalcularTotal(
                        estadia.DataHoraSaida!.Value - estadia.DataHoraEntrada, estadia.Veiculo.TipoVeiculo))
                    .WithMessage("O valor total deve corresponder à tarifa e ao tempo de permanência.")
                    .When(estadia => estadia.Veiculo?.TipoVeiculo is not null
                        && estadia.DataHoraSaida >= estadia.DataHoraEntrada);
                RuleFor(estadia => estadia.Pagamentos)
                    .Must((estadia, pagamentos) => pagamentos
                        .Where(pagamento => pagamento?.Valor is > 0m and <= 99_999_999.99m)
                        .Sum(pagamento => pagamento.Valor) == estadia.ValorTotal)
                    .WithMessage("A soma dos pagamentos deve ser igual ao valor total.")
                    .When(estadia => estadia.Pagamentos is not null);
            });
        }

        public static decimal CalcularTotal(TimeSpan duracao, TipoVeiculo tipo)
        {
            return duracao <= TimeSpan.Zero
                ? 0m
                : decimal.Ceiling((decimal)duracao.Ticks / TimeSpan.TicksPerHour) * tipo.ValorHora;
        }
    }

    public class EstadiaEdicaoValidator : AbstractValidator<Estadia>
    {
        public EstadiaEdicaoValidator()
        {
            RuleFor(estadia => estadia.Funcionario)
                .NotNull().WithMessage("O funcionário é obrigatório.");
            RuleFor(estadia => estadia.Observacao)
                .MaximumLength(200).WithMessage("A observação deve ter até 200 caracteres.");
        }
    }
}
