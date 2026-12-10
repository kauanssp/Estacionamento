using EstacionamentoDomain.Base;

namespace EstacionamentoDomain
{
    public class Funcionario : BaseEntity
    {
        public string Nome { get; set; } = string.Empty;

        public string Cpf { get; set; } = string.Empty;

        public string? Telefone { get; set; }

        public string Cargo { get; set; } = string.Empty;

        public decimal Salario { get; set; }
    }
}
