using EstacionamentoApp.Models;
using EstacionamentoApp.Base;
using EstacionamentoDomain;
using EstacionamentoService.Base;
using EstacionamentoService.Validators;

namespace EstacionamentoApp.Cadastros
{
    public partial class CadastroCliente : CadastroBase
    {
        private readonly IBaseService<Cliente> _servico;

        public CadastroCliente(IBaseService<Cliente> servico)
        {
            _servico = servico;
            InitializeComponent();
        }

        protected override void Salvar()
        {
            Executar(() =>
            {
                var registro = new Cliente
                {
                    Id = IsEditMode ? int.Parse(txtId.Text) : 0,
                    Nome = txtNome.Text.Trim(),
                    Cpf = txtCpf.Text.Trim(),
                    Telefone = txtTelefone.Text.Trim(),
                    Email = txtEmail.Text.Trim()
                };

                if (IsEditMode)
                    _servico.Update<Cliente, Cliente, ClienteValidator>(registro);
                else
                    _servico.Create<Cliente, Cliente, ClienteValidator>(registro);

                IsEditMode = false;
                txtId.Clear();
                txtNome.Clear();
                txtCpf.Clear();
                txtTelefone.Clear();
                txtEmail.Clear();
                tabControlCadastro.SelectedIndex = 1;
            });
        }

        protected override void CarregaGrid()
        {
            Executar(() =>
            {
                dataGridViewConsulta.DataSource = _servico.ReadAll<ClienteViewModel>()
                    .OrderBy(registro => registro.Nome).ToList();
                dataGridViewConsulta.Columns[nameof(ClienteViewModel.Id)]!.DisplayIndex = 0;
                dataGridViewConsulta.Columns[nameof(ClienteViewModel.Id)]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                dataGridViewConsulta.Columns[nameof(ClienteViewModel.Nome)]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dataGridViewConsulta.ClearSelection();
            });
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var registro = (ClienteViewModel)row.DataBoundItem!;
            txtId.Text = registro.Id.ToString();
            txtNome.Text = registro.Nome;
            txtCpf.Text = registro.Cpf;
            txtTelefone.Text = registro.Telefone;
            txtEmail.Text = registro.Email;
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
                MessageBox.Show(this, ex.Message, "Clientes", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
