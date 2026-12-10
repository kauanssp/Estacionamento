using EstacionamentoDomain.Base;

namespace EstacionamentoDomain
{
    public class Pagamento : BaseEntity
    {
        public Estadia Estadia { get; set; } = null!;

        public decimal Valor { get; set; }

        public DateTime DataPagamento { get; set; }

        public string FormaPagamento { get; set; } = string.Empty;
    }
}
