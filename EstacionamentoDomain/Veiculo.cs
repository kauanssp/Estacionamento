using EstacionamentoDomain.Base;

namespace EstacionamentoDomain
{
    public class Veiculo : BaseEntity
    {
        public string Placa { get; set; } = string.Empty;

        public string Modelo { get; set; } = string.Empty;

        public string? Cor { get; set; }

        public int TipoVeiculoId { get; set; }

        public TipoVeiculo TipoVeiculo { get; set; } = null!;

        public int ClienteId { get; set; }

        public Cliente Cliente { get; set; } = null!;
    }
}
