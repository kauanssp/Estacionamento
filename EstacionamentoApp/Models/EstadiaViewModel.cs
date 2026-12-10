namespace EstacionamentoApp.Models;

public class EstadiaViewModel
{
    public int Id { get; set; }
    public string Placa { get; set; } = string.Empty;
    public string Funcionario { get; set; } = string.Empty;
    public DateTime Entrada { get; set; }
    public DateTime? Saida { get; set; }
    public string Situacao { get; set; } = string.Empty;
}
