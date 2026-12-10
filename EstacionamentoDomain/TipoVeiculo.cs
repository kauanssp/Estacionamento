using EstacionamentoDomain.Base;

namespace EstacionamentoDomain
{
    public class TipoVeiculo : BaseEntity
    {
        public string Descricao { get; set; } = string.Empty;

        public decimal ValorHora { get; set; }

    }
}
