using EstacionamentoApp.Models;
using EstacionamentoApp.Base;
using EstacionamentoDomain;
using EstacionamentoService.Base;
using EstacionamentoRepository.Context;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using EstacionamentoService.Validators;
using System.Globalization;

namespace EstacionamentoApp.Cadastros
{
    public partial class CadastroEstadia : CadastroBase
    {
        private readonly IBaseService<Estadia> _estadiaService;
        private readonly MyDBContext _contexto;
        private readonly IBaseService<Funcionario> _funcionarioService;

        public CadastroEstadia(IBaseService<Estadia> estadiaService, MyDBContext contexto,
            IBaseService<Funcionario> funcionarioService)
        {
            _estadiaService = estadiaService;
            _contexto = contexto;
            _funcionarioService = funcionarioService;
            InitializeComponent();
            PreparaEntrada();
        }

        private void CarregaCombos(int? veiculoAtual = null)
        {
            cboVeiculo.DisplayMember = nameof(Veiculo.Placa);
            cboVeiculo.ValueMember = nameof(Veiculo.Id);
            cboVeiculo.DataSource = Veiculos(veiculoAtual);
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

            PreencheTela(Buscar(id));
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

                var estadia = SalvarEstadia(IsEditMode ? int.Parse(txtId.Text) : null,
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

        private List<Veiculo> Veiculos(int? veiculoAtual)
        {
            return _contexto.Veiculo.AsNoTracking()
                .Include(veiculo => veiculo.TipoVeiculo)
                .Where(veiculo => veiculo.Id == veiculoAtual || !_contexto.Estadia.Any(estadia =>
                    estadia.Veiculo.Id == veiculo.Id && estadia.DataHoraSaida == null))
                .OrderBy(veiculo => veiculo.Placa).ToList();
        }

        private Estadia Buscar(int id)
        {
            return _contexto.Estadia.AsNoTracking().Include(x => x.Veiculo).ThenInclude(x => x.TipoVeiculo)
                .Include(x => x.Funcionario).Single(x => x.Id == id);
        }

        private Estadia SalvarEstadia(int? id, int veiculoId, int funcionarioId, DateTime entrada, bool encerrada, string observacao)
        {
            try
            {
                var veiculo = _contexto.Veiculo.Find(veiculoId);
                var funcionario = _contexto.Funcionario.Find(funcionarioId);
                if (veiculo is null || funcionario is null)
                    throw new InvalidOperationException("O veículo ou funcionário não está mais cadastrado.");

                var estadia = id.HasValue
                    ? _contexto.Estadia.Find(id.Value) ?? throw new InvalidOperationException("Estadia não encontrada.")
                    : new Estadia();

                if (estadia.DataHoraSaida.HasValue != encerrada)
                    throw new InvalidOperationException("A situação da estadia mudou. Abra o registro novamente.");

                estadia.Funcionario = funcionario;
                estadia.Observacao = observacao;
                if (encerrada)
                    return _estadiaService.Update<Estadia, Estadia, EstadiaEdicaoValidator>(estadia);

                if (id.HasValue && _contexto.Estadia.Any(x => x.Id != estadia.Id
                    && x.Veiculo.Id == veiculoId && x.DataHoraSaida > entrada))
                    throw new InvalidOperationException("A entrada não pode ficar antes da saída de outra estadia do veículo.");

                estadia.Veiculo = veiculo;
                estadia.DataHoraEntrada = entrada;
                if (id.HasValue)
                    return _estadiaService.Update<Estadia, Estadia, EstadiaValidator>(estadia);

                return _estadiaService.Create<Estadia, Estadia, EstadiaValidator>(estadia);
            }
            catch (DbUpdateException ex) when (ex.InnerException is PostgresException
                { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: "IX_Estadia_VeiculoId" })
            {
                throw new InvalidOperationException("Este veículo já tem uma estadia em aberto.", ex);
            }
            finally
            {
                _contexto.ChangeTracker.Clear();
            }
        }
    }
}
