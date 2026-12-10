using EstacionamentoDomain;
using FluentValidation;

namespace EstacionamentoService.Validators
{
    public class VeiculoValidator : AbstractValidator<Veiculo>
    {
        public VeiculoValidator()
        {
            RuleFor(veiculo => veiculo.Placa)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("A placa é obrigatória.")
                .Matches(@"\A[A-Z]{3}[0-9][A-Z0-9][0-9]{2}\z").WithMessage("Use uma placa como ABC1234 ou ABC1D23.");
            RuleFor(veiculo => veiculo.Modelo)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("O modelo é obrigatório.")
                .Length(2, 50).WithMessage("O modelo deve ter entre 2 e 50 caracteres.");
            RuleFor(veiculo => veiculo.Cor)
                .MaximumLength(30).WithMessage("A cor deve ter até 30 caracteres.");
            RuleFor(veiculo => veiculo.ClienteId)
                .GreaterThan(0).WithMessage("Selecione um cliente cadastrado.");
            RuleFor(veiculo => veiculo.TipoVeiculoId)
                .GreaterThan(0).WithMessage("Selecione um tipo de veículo cadastrado.");
        }
    }
}
