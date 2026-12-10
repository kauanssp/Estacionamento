namespace EstacionamentoApp.Models;

public class PagamentoViewModel
{
    public int Id { get; set; }
    public string Placa { get; set; } = string.Empty;
    public DateTime? Saida { get; set; }
    public decimal Total { get; set; }
    public string FormaPagamento { get; set; } = string.Empty;
}
