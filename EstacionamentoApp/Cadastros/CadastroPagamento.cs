using EstacionamentoApp.Models;
using EstacionamentoApp.Base;
using EstacionamentoDomain;
using EstacionamentoService.Base;
using EstacionamentoService.Servicos;
using EstacionamentoService.Validators;

namespace EstacionamentoApp.Cadastros
{
    public partial class CadastroPagamento : CadastroBase
    {
        private readonly IBaseService<Estadia> _estadiaService;
        private readonly EstadiaService _estadia;

        public CadastroPagamento(IBaseService<Estadia> estadiaService, EstadiaService estadia)
        {
            _estadiaService = estadiaService;
            _estadia = estadia;
            InitializeComponent();
            CarregaEstadias();
        }

        private void CarregaEstadias()
        {
            cboEstadia.DisplayMember = nameof(Estadia.Id);
            cboEstadia.ValueMember = nameof(Estadia.Id);
            cboEstadia.DataSource = _estadia.EmAberto();
            cboEstadia.SelectedIndex = -1;
        }

        private void cboEstadia_Format(object? sender, ListControlConvertEventArgs e)
        {
            if (e.ListItem is Estadia estadia)
                e.Value = $"{estadia.Veiculo.Placa} - {estadia.Veiculo.TipoVeiculo.Descricao}";
        }

        private void cboEstadia_SelectedIndexChanged(object? sender, EventArgs e)
        {
            cboFormaPagamento.SelectedIndex = -1;
            if (cboEstadia.SelectedItem is Estadia estadia)
            {
                txtId.Text = estadia.Id.ToString();
                MostraCobranca(estadia, DateTime.Now);
            }
            else
            {
                txtId.Clear();
                txtEntrada.Clear();
                txtSaida.Clear();
                txtTotal.Clear();
                txtTipo.Clear();
                txtTarifa.Clear();
                cboFormaPagamento.Enabled = false;
            }
        }

        private void MostraCobranca(Estadia estadia, DateTime saida)
        {
            var tipo = estadia.Veiculo.TipoVeiculo;
            var total = EstadiaValidator.CalcularTotal(saida - estadia.DataHoraEntrada, tipo);
            txtTipo.Text = tipo.Descricao;
            txtTarifa.Text = tipo.ValorHora.ToString("N2");
            txtEntrada.Text = estadia.DataHoraEntrada.ToString("dd/MM/yyyy HH:mm:ss");
            txtSaida.Text = saida.ToString("dd/MM/yyyy HH:mm:ss");
            txtTotal.Text = total.ToString("N2");
            cboFormaPagamento.Enabled = total > 0;
        }

        protected override void Novo()
        {
            base.Novo();
            cboFormaPagamento.SelectedIndex = -1;
            CarregaEstadias();
        }

        protected override void Editar() { }

        protected override string MensagemExclusao =>
            "Excluir os pagamentos desta estadia e reabrir a entrada?";

        protected override void Deletar(int id)
        {
            try
            {
                _estadia.ExcluirPagamento(id);
                CarregaEstadias();
            }
            catch (Exception ex)
            {
                Avisar(ex.Message);
            }
        }

        protected override void Salvar()
        {
            if (cboEstadia.SelectedItem is not Estadia selecionada)
            {
                Avisar("Selecione uma estadia em aberto.");
                return;
            }

            try
            {
                var saida = DateTime.Now;
                var estadia = _estadia.Pagar(selecionada.Id, saida, cboFormaPagamento.SelectedItem as string);
                MostraCobranca(estadia, saida);
                CarregaEstadias();
                tabControlCadastro.SelectedIndex = 1;
            }
            catch (Exception ex)
            {
                Avisar(ex.Message);
            }
        }

        protected override void CarregaGrid()
        {
            dataGridViewConsulta.DataSource = _estadiaService.ReadAll<PagamentoViewModel>(
                    estadia => estadia.DataHoraSaida.HasValue && estadia.Pagamentos.Any())
                .OrderByDescending(pagamento => pagamento.Saida).ToList();
            if (dataGridViewConsulta.Columns["Total"] is DataGridViewColumn total)
                total.DefaultCellStyle.Format = "N2";
            if (dataGridViewConsulta.Columns[nameof(PagamentoViewModel.FormaPagamento)] is DataGridViewColumn forma)
            {
                forma.HeaderText = "Forma de pagamento";
                forma.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            }
        }

        private void Avisar(string mensagem)
        {
            MessageBox.Show(this, mensagem, "Pagamento", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
