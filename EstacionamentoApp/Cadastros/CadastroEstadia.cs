using EstacionamentoApp.Models;
using EstacionamentoApp.Base;
using EstacionamentoDomain;
using EstacionamentoService.Base;
using EstacionamentoService.Servicos;
using System.Globalization;

namespace EstacionamentoApp.Cadastros
{
    public partial class CadastroEstadia : CadastroBase
    {
        private readonly IBaseService<Estadia> _estadiaService;
        private readonly EstadiaService _estadia;
        private readonly IBaseService<Funcionario> _funcionarioService;

        public CadastroEstadia(IBaseService<Estadia> estadiaService, EstadiaService estadia,
            IBaseService<Funcionario> funcionarioService)
        {
            _estadiaService = estadiaService;
            _estadia = estadia;
            _funcionarioService = funcionarioService;
            InitializeComponent();
            PreparaEntrada();
        }

        private void CarregaCombos(int? veiculoAtual = null)
        {
            cboVeiculo.DisplayMember = nameof(Veiculo.Placa);
            cboVeiculo.ValueMember = nameof(Veiculo.Id);
            cboVeiculo.DataSource = _estadia.Veiculos(veiculoAtual);
            cboVeiculo.SelectedIndex = -1;

            cboFuncionario.DisplayMember = nameof(FuncionarioViewModel.Nome);
            cboFuncionario.ValueMember = nameof(FuncionarioViewModel.Id);
            cboFuncionario.DataSource = _funcionarioService.ReadAll<FuncionarioViewModel>()
                .OrderBy(funcionario => funcionario.Nome).ToList();
            cboFuncionario.SelectedIndex = -1;
        }

        private void cboVeiculo_SelectedIndexChanged(object? sender, EventArgs e)
        {
            var tipo = (cboVeiculo.SelectedItem as Veiculo)?.TipoVeiculo;
            txtTipo.Text = tipo?.Descricao ?? string.Empty;
            txtTarifa.Text = tipo?.ValorHora.ToString("N2") ?? string.Empty;
        }

        protected override void Novo()
        {
            base.Novo();
            PreparaEntrada();
        }

        private void PreparaEntrada()
        {
            cboVeiculo.Enabled = true;
            cboFuncionario.Enabled = true;
            txtObservacao.ReadOnly = false;
            txtEntrada.ReadOnly = true;
            btnSalvar.Visible = true;
            CarregaCombos();
            txtEntrada.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            txtSaida.Text = "Em aberto";
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            if (row.Cells[nameof(Estadia.Id)].Value is not int id)
                return;

            PreencheTela(_estadia.Buscar(id));
        }

        private void PreencheTela(Estadia estadia)
        {
            txtId.Text = estadia.Id.ToString();
            bool aberta = estadia.DataHoraSaida is null;
            CarregaCombos(estadia.Veiculo.Id);
            cboVeiculo.SelectedValue = estadia.Veiculo.Id;
            cboFuncionario.SelectedValue = estadia.Funcionario.Id;
            cboVeiculo.Enabled = aberta;
            cboFuncionario.Enabled = true;
            txtObservacao.Text = estadia.Observacao;
            txtObservacao.ReadOnly = false;
            txtEntrada.ReadOnly = !aberta;
            txtEntrada.Text = estadia.DataHoraEntrada.ToString("dd/MM/yyyy HH:mm:ss");
            txtSaida.Text = estadia.DataHoraSaida?.ToString("dd/MM/yyyy HH:mm:ss") ?? "Em aberto";
            btnSalvar.Visible = true;
        }

        protected override void Salvar()
        {
            if (cboVeiculo.SelectedValue is not int veiculoId
                || cboFuncionario.SelectedValue is not int funcionarioId)
            {
                Avisar("Selecione o veículo e o funcionário.");
                return;
            }

            try
            {
                var entrada = DateTime.Now;
                var encerrada = IsEditMode && txtEntrada.ReadOnly;
                if (IsEditMode && !encerrada &&
                    !DateTime.TryParseExact(txtEntrada.Text, new[] { "dd/MM/yyyy HH:mm:ss", "dd/MM/yyyy HH:mm" },
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out entrada))
                    throw new FormatException("Informe a entrada no formato dd/MM/aaaa HH:mm.");

                var estadia = _estadia.Salvar(IsEditMode ? int.Parse(txtId.Text) : null,
                    veiculoId, funcionarioId, entrada, encerrada, txtObservacao.Text.Trim());

                txtEntrada.Text = estadia.DataHoraEntrada.ToString("dd/MM/yyyy HH:mm:ss");
                txtObservacao.Clear();
                IsEditMode = false;
                CarregaCombos();
                tabControlCadastro.SelectedIndex = 1;
            }
            catch (Exception ex)
            {
                Avisar(ex.Message);
                if (!IsEditMode)
                    CarregaCombos();
            }
        }

        protected override string MensagemExclusao =>
            "Deseja excluir a estadia? Se houver pagamentos vinculados, eles também serão excluídos.";

        protected override void Deletar(int id)
        {
            try
            {
                _estadiaService.Delete(id);
            }
            catch (Exception ex)
            {
                Avisar(ex.Message);
            }
        }

        protected override void CarregaGrid()
        {
            dataGridViewConsulta.DataSource = _estadiaService.ReadAll<EstadiaViewModel>(estadia => true)
                .OrderByDescending(estadia => estadia.Entrada).ToList();

            if (dataGridViewConsulta.Columns["Funcionario"] is DataGridViewColumn funcionario)
            {
                funcionario.HeaderText = "Funcionário";
                funcionario.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
            if (dataGridViewConsulta.Columns["Entrada"] is DataGridViewColumn entrada)
                entrada.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            if (dataGridViewConsulta.Columns["Saida"] is DataGridViewColumn saida)
            {
                saida.HeaderText = "Saída";
                saida.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }
            if (dataGridViewConsulta.Columns["Situacao"] is DataGridViewColumn situacao)
                situacao.HeaderText = "Situação";
        }

        private void Avisar(string mensagem)
        {
            MessageBox.Show(this, mensagem, "Estadia", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
