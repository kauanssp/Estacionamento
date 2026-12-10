using EstacionamentoApp.Models;
using EstacionamentoApp.Base;
using EstacionamentoDomain;
using EstacionamentoService.Base;
using EstacionamentoService.Validators;

namespace EstacionamentoApp.Cadastros
{
    public partial class CadastroTipoVeiculo : CadastroBase
    {
        private readonly IBaseService<TipoVeiculo> _tipoVeiculoService;

        public CadastroTipoVeiculo(IBaseService<TipoVeiculo> tipoVeiculoService)
        {
            _tipoVeiculoService = tipoVeiculoService;
            InitializeComponent();
        }

        protected override void Salvar()
        {
            Executar(() =>
            {
                if (!decimal.TryParse(txtValorHora.Text, out var valorHora))
                    throw new FormatException("Informe um valor por hora válido.");

                var tipo = new TipoVeiculo
                {
                    Id = IsEditMode ? int.Parse(txtId.Text) : 0,
                    Descricao = txtDescricao.Text.Trim(),
                    ValorHora = valorHora
                };

                if (IsEditMode)
                    _tipoVeiculoService.Update<TipoVeiculo, TipoVeiculo, TipoVeiculoValidator>(tipo);
                else
                    _tipoVeiculoService.Create<TipoVeiculo, TipoVeiculo, TipoVeiculoValidator>(tipo);

                IsEditMode = false;
                txtId.Clear();
                txtDescricao.Clear();
                txtValorHora.Clear();
                tabControlCadastro.SelectedIndex = 1;
            });
        }

        protected override void CarregaGrid()
        {
            Executar(() =>
            {
                dataGridViewConsulta.DataSource = _tipoVeiculoService.ReadAll<TipoVeiculoViewModel>()
                    .OrderBy(tipo => tipo.Descricao).ToList();

                if (dataGridViewConsulta.Columns[nameof(TipoVeiculoViewModel.Id)] is DataGridViewColumn id)
                {
                    id.HeaderText = "ID";
                    id.DisplayIndex = 0;
                    id.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                }
                if (dataGridViewConsulta.Columns[nameof(TipoVeiculoViewModel.Descricao)] is DataGridViewColumn descricao)
                {
                    descricao.HeaderText = "Descrição";
                    descricao.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }
                if (dataGridViewConsulta.Columns[nameof(TipoVeiculoViewModel.ValorHora)] is DataGridViewColumn valorHora)
                {
                    valorHora.HeaderText = "Valor por hora";
                    valorHora.DefaultCellStyle.Format = "N2";
                }
                dataGridViewConsulta.ClearSelection();
            });
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var tipo = (TipoVeiculoViewModel)row.DataBoundItem!;
            txtId.Text = tipo.Id.ToString();
            txtDescricao.Text = tipo.Descricao;
            txtValorHora.Text = tipo.ValorHora.ToString("0.00");
        }

        protected override void Deletar(int id) => Executar(() => _tipoVeiculoService.Delete(id));

        private void Executar(Action operacao)
        {
            try
            {
                operacao();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Tipos de veículo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
