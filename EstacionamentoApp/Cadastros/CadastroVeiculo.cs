using EstacionamentoApp.Base;
using EstacionamentoApp.Models;
using EstacionamentoDomain;
using EstacionamentoService.Base;
using EstacionamentoService.Validators;

namespace EstacionamentoApp.Cadastros
{
    public partial class CadastroVeiculo : CadastroBase
    {
        private readonly IBaseService<Veiculo> _veiculoService;
        private readonly IBaseService<Cliente> _clienteService;
        private readonly IBaseService<TipoVeiculo> _tipoVeiculoService;

        public CadastroVeiculo(IBaseService<Veiculo> veiculoService, IBaseService<Cliente> clienteService,
            IBaseService<TipoVeiculo> tipoVeiculoService)
        {
            _veiculoService = veiculoService;
            _clienteService = clienteService;
            _tipoVeiculoService = tipoVeiculoService;
            InitializeComponent();
            CarregaCombos();
        }

        private void CarregaCombos()
        {
            cboCliente.DisplayMember = nameof(ClienteViewModel.Nome);
            cboCliente.ValueMember = nameof(ClienteViewModel.Id);
            cboCliente.DataSource = _clienteService.ReadAll<ClienteViewModel>().OrderBy(x => x.Nome).ToList();
            cboCliente.SelectedIndex = -1;

            cboTipoVeiculo.DisplayMember = nameof(TipoVeiculoViewModel.Descricao);
            cboTipoVeiculo.ValueMember = nameof(TipoVeiculoViewModel.Id);
            cboTipoVeiculo.DataSource = _tipoVeiculoService.ReadAll<TipoVeiculoViewModel>().OrderBy(x => x.Descricao).ToList();
            cboTipoVeiculo.SelectedIndex = -1;
        }

        protected override void Novo()
        {
            base.Novo();
            CarregaCombos();
        }

        private void PreencheObjeto(Veiculo veiculo)
        {
            veiculo.Placa = txtPlaca.Text.Trim().ToUpperInvariant();
            veiculo.Modelo = txtModelo.Text.Trim();
            veiculo.Cor = txtCor.Text.Trim();
            veiculo.ClienteId = cboCliente.SelectedValue is int clienteId ? clienteId : 0;
            veiculo.TipoVeiculoId = cboTipoVeiculo.SelectedValue is int tipoId ? tipoId : 0;
        }

        protected override void Salvar()
        {
            Executar(() =>
            {
                var veiculo = new Veiculo { Id = IsEditMode ? int.Parse(txtId.Text) : 0 };
                PreencheObjeto(veiculo);

                if (IsEditMode)
                    _veiculoService.Update<Veiculo, Veiculo, VeiculoValidator>(veiculo);
                else
                    _veiculoService.Create<Veiculo, Veiculo, VeiculoValidator>(veiculo);

                IsEditMode = false;
                cboCliente.SelectedIndex = -1;
                cboTipoVeiculo.SelectedIndex = -1;
                tabControlCadastro.SelectedIndex = 1;
            });
        }

        protected override void CarregaGrid()
        {
            Executar(() =>
            {
                dataGridViewConsulta.DataSource = _veiculoService.ReadAll<VeiculoViewModel>()
                    .OrderBy(veiculo => veiculo.Placa).ToList();
                dataGridViewConsulta.Columns[nameof(Veiculo.Id)]!.DisplayIndex = 0;
                dataGridViewConsulta.Columns[nameof(Veiculo.Id)]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                dataGridViewConsulta.Columns[nameof(Veiculo.ClienteId)]!.Visible = false;
                dataGridViewConsulta.Columns[nameof(Veiculo.TipoVeiculoId)]!.Visible = false;
                dataGridViewConsulta.Columns[nameof(VeiculoViewModel.TipoVeiculo)]!.HeaderText = "Tipo de veículo";
                dataGridViewConsulta.Columns[nameof(VeiculoViewModel.Cliente)]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dataGridViewConsulta.ClearSelection();
            });
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            CarregaCombos();
            PreencheTela((VeiculoViewModel)row.DataBoundItem!);
        }

        private void PreencheTela(VeiculoViewModel veiculo)
        {
            txtId.Text = veiculo.Id.ToString();
            txtPlaca.Text = veiculo.Placa;
            txtModelo.Text = veiculo.Modelo;
            txtCor.Text = veiculo.Cor;
            cboCliente.SelectedValue = veiculo.ClienteId;
            cboTipoVeiculo.SelectedValue = veiculo.TipoVeiculoId;
        }

        protected override void Deletar(int id) => Executar(() => _veiculoService.Delete(id));

        private void Executar(Action operacao)
        {
            try
            {
                operacao();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Veículos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
