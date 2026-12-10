using EstacionamentoDomain.Base;

namespace EstacionamentoDomain
{
    public class Cliente : BaseEntity
    {
        public string Nome { get; set; } = string.Empty;

        public string Cpf { get; set; } = string.Empty;

        public string? Telefone { get; set; }

        public string? Email { get; set; }

        public List<Veiculo> Veiculos { get; set; } = new();
    }
}
