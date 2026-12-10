namespace EstacionamentoApp.Models;

public class FuncionarioViewModel
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Cpf { get; set; } = string.Empty;
    public string? Telefone { get; set; }
    public string Cargo { get; set; } = string.Empty;
    public decimal Salario { get; set; }
}
