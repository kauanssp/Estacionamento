using EstacionamentoApp.Models;
using EstacionamentoApp.Base;
using EstacionamentoDomain;
using EstacionamentoService.Base;
using EstacionamentoService.Validators;

namespace EstacionamentoApp.Cadastros
{
    public partial class CadastroFuncionario : CadastroBase
    {
        private readonly IBaseService<Funcionario> _servico;

        public CadastroFuncionario(IBaseService<Funcionario> servico)
        {
            _servico = servico;
            InitializeComponent();
        }

        protected override void Salvar()
        {
            Executar(() =>
            {
                if (!decimal.TryParse(txtSalario.Text, out var salario))
                    throw new FormatException("Informe um salário válido.");

                var registro = new Funcionario
                {
                    Id = IsEditMode ? int.Parse(txtId.Text) : 0,
                    Nome = txtNome.Text.Trim(),
                    Cpf = txtCpf.Text.Trim(),
                    Telefone = txtTelefone.Text.Trim(),
                    Cargo = txtCargo.Text.Trim(),
                    Salario = salario
                };

                if (IsEditMode)
                    _servico.Update<Funcionario, Funcionario, FuncionarioValidator>(registro);
                else
                    _servico.Create<Funcionario, Funcionario, FuncionarioValidator>(registro);

                IsEditMode = false;
                txtId.Clear();
                txtNome.Clear();
                txtCpf.Clear();
                txtTelefone.Clear();
                txtCargo.Clear();
                txtSalario.Clear();
                tabControlCadastro.SelectedIndex = 1;
            });
        }

        protected override void CarregaGrid()
        {
            Executar(() =>
            {
                dataGridViewConsulta.DataSource = _servico.ReadAll<FuncionarioViewModel>()
                    .OrderBy(registro => registro.Nome).ToList();
                dataGridViewConsulta.Columns[nameof(FuncionarioViewModel.Id)]!.DisplayIndex = 0;
                dataGridViewConsulta.Columns[nameof(FuncionarioViewModel.Id)]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                dataGridViewConsulta.Columns[nameof(FuncionarioViewModel.Nome)]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dataGridViewConsulta.ClearSelection();
            });
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var registro = (FuncionarioViewModel)row.DataBoundItem!;
            txtId.Text = registro.Id.ToString();
            txtNome.Text = registro.Nome;
            txtCpf.Text = registro.Cpf;
            txtTelefone.Text = registro.Telefone;
            txtCargo.Text = registro.Cargo;
            txtSalario.Text = registro.Salario.ToString("0.00");
        }

        protected override void Deletar(int id) => Executar(() => _servico.Delete(id));

        private void Executar(Action operacao)
        {
            try
            {
                operacao();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Funcionários", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
