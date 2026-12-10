using EstacionamentoApp.Cadastros;
using EstacionamentoApp.Infra;
using Microsoft.Extensions.DependencyInjection;
using ReaLTaiizor.Forms;

namespace EstacionamentoApp
{
    public partial class FormPrincipal : MaterialForm
    {
        public FormPrincipal()
        {
            InitializeComponent();
        }

        private void FormPrincipal_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.ApplicationExitCall)
                e.Cancel = true;
        }

        private void ExibeFormulario<TFormulario>() where TFormulario : Form
        {
            var escopo = ConfigureDI.ServiceProvider.CreateScope();
            try
            {
                var formulario = escopo.ServiceProvider.GetService<TFormulario>();
                if (formulario is null || formulario.IsDisposed)
                {
                    escopo.Dispose();
                    MessageBox.Show($"Não foi possível abrir o formulário {typeof(TFormulario).Name}.",
                        "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                formulario.MdiParent = this;
                formulario.FormClosed += (_, _) => escopo.Dispose();
                formulario.Show();
            }
            catch (Exception)
            {
                escopo.Dispose();
                MessageBox.Show(this, "Confira a conexão com o PostgreSQL em Config/ConfigDB.txt.",
                    "Não foi possível abrir o cadastro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tipoVeiculoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroTipoVeiculo>();
        }

        private void clienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroCliente>();
        }

        private void funcionarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroFuncionario>();
        }

        private void veiculoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroVeiculo>();
        }

        private void estadiaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroEstadia>();
        }

        private void pagamentoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroPagamento>();
        }
    }
}
