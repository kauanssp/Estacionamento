using EstacionamentoApp.Models;
using EstacionamentoApp.Base;
using EstacionamentoDomain;
using EstacionamentoService.Base;
using EstacionamentoRepository.Context;
using Microsoft.EntityFrameworkCore;
using EstacionamentoService.Validators;

namespace EstacionamentoApp.Cadastros
{
    public partial class CadastroPagamento : CadastroBase
    {
        private readonly IBaseService<Estadia> _estadiaService;
        private readonly MyDBContext _contexto;

        public CadastroPagamento(IBaseService<Estadia> estadiaService, MyDBContext contexto)
        {
            _estadiaService = estadiaService;
            _contexto = contexto;
            InitializeComponent();
            CarregaEstadias();
        }

        private void CarregaEstadias()
        {
            cboEstadia.DisplayMember = nameof(Estadia.Id);
            cboEstadia.ValueMember = nameof(Estadia.Id);
            cboEstadia.DataSource = EmAberto();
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
                ExcluirPagamento(id);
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
                var estadia = Pagar(selecionada.Id, saida, cboFormaPagamento.SelectedItem as string);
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

        private List<Estadia> EmAberto()
        {
            return _contexto.Estadia.AsNoTracking()
                .Where(estadia => estadia.DataHoraSaida == null && !estadia.Pagamentos.Any())
                .Include(estadia => estadia.Veiculo).ThenInclude(veiculo => veiculo.TipoVeiculo)
                .OrderBy(estadia => estadia.DataHoraEntrada).ToList();
        }

        private Estadia Pagar(int id, DateTime saida, string? forma)
        {
            try
            {
                var estadia = _contexto.Estadia
                    .Include(x => x.Veiculo).ThenInclude(x => x.TipoVeiculo)
                    .Include(x => x.Funcionario).Include(x => x.Pagamentos)
                    .SingleOrDefault(x => x.Id == id);

                if (estadia is null || estadia.DataHoraSaida.HasValue || estadia.Pagamentos.Count > 0)
                    throw new InvalidOperationException("Essa estadia não está disponível para pagamento.");

                var total = EstadiaValidator.CalcularTotal(saida - estadia.DataHoraEntrada, estadia.Veiculo.TipoVeiculo);
                if (total > 0 && forma is null)
                    throw new InvalidOperationException("Selecione a forma de pagamento.");

                estadia.DataHoraSaida = saida;
                estadia.ValorTotal = total;
                if (total > 0)
                {
                    estadia.Pagamentos.Add(new Pagamento
                    {
                        Estadia = estadia,
                        FormaPagamento = forma!,
                        Valor = total,
                        DataPagamento = saida
                    });
                }

                return _estadiaService.Update<Estadia, Estadia, EstadiaValidator>(estadia);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                throw new InvalidOperationException("A estadia já foi alterada. Clique em Novo para atualizar a lista.", ex);
            }
            finally
            {
                _contexto.ChangeTracker.Clear();
            }
        }

        private void ExcluirPagamento(int id)
        {
            try
            {
                var estadia = _contexto.Estadia.Include(x => x.Veiculo).Include(x => x.Funcionario)
                    .Include(x => x.Pagamentos).SingleOrDefault(x => x.Id == id);
                if (estadia is null || estadia.DataHoraSaida is null || estadia.Pagamentos.Count == 0)
                    throw new InvalidOperationException("Pagamento não encontrado.");
                if (_contexto.Estadia.Any(x => x.Veiculo.Id == estadia.Veiculo.Id && x.Id > estadia.Id))
                    throw new InvalidOperationException("Este veículo já tem uma estadia posterior.");

                _contexto.Pagamento.RemoveRange(estadia.Pagamentos);
                estadia.Pagamentos.Clear();
                estadia.DataHoraSaida = null;
                estadia.ValorTotal = 0;
                _estadiaService.Update<Estadia, Estadia, EstadiaValidator>(estadia);
            }
            finally
            {
                _contexto.ChangeTracker.Clear();
            }
        }
    }
}
