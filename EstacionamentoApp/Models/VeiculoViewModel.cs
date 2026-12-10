namespace EstacionamentoApp.Models
{
    public class VeiculoViewModel
    {
        public int Id { get; set; }
        public string Placa { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public string? Cor { get; set; }
        public string Cliente { get; set; } = string.Empty;
        public string TipoVeiculo { get; set; } = string.Empty;
        public int ClienteId { get; set; }
        public int TipoVeiculoId { get; set; }
    }
}
