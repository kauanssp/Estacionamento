using EstacionamentoDomain.Base;

namespace EstacionamentoDomain
{
    public class Estadia : BaseEntity
    {
        public Veiculo Veiculo { get; set; } = null!;

        public Funcionario Funcionario { get; set; } = null!;

        public DateTime DataHoraEntrada { get; set; }

        public DateTime? DataHoraSaida { get; set; }

        public decimal ValorTotal { get; set; }

        public string? Observacao { get; set; }

        public List<Pagamento> Pagamentos { get; set; } = new();

    }
}
