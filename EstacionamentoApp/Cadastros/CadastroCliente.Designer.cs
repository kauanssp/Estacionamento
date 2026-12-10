using ReaLTaiizor.Controls;

namespace EstacionamentoApp.Cadastros
{
    partial class CadastroCliente
    {
        private MaterialTextBoxEdit txtNome = null!;
        private MaterialTextBoxEdit txtCpf = null!;
        private MaterialTextBoxEdit txtTelefone = null!;
        private MaterialTextBoxEdit txtEmail = null!;

        private void InitializeComponent()
        {
            txtNome = new MaterialTextBoxEdit();
            txtCpf = new MaterialTextBoxEdit();
            txtTelefone = new MaterialTextBoxEdit();
            txtEmail = new MaterialTextBoxEdit();
            tabPageCadastro.SuspendLayout();
            SuspendLayout();

            txtNome.AccessibleName = "Nome";
            txtNome.Hint = "Nome";
            txtNome.Location = new Point(112, 16);
            txtNome.MaxLength = 100;
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(345, 48);
            tabPageCadastro.Controls.Add(txtNome);

            txtCpf.AccessibleName = "CPF (só números)";
            txtCpf.Hint = "CPF (só números)";
            txtCpf.Location = new Point(18, 80);
            txtCpf.MaxLength = 11;
            txtCpf.Name = "txtCpf";
            txtCpf.Size = new Size(207, 48);
            tabPageCadastro.Controls.Add(txtCpf);

            txtTelefone.AccessibleName = "Telefone";
            txtTelefone.Hint = "Telefone";
            txtTelefone.Location = new Point(241, 80);
            txtTelefone.MaxLength = 15;
            txtTelefone.Name = "txtTelefone";
            txtTelefone.Size = new Size(216, 48);
            tabPageCadastro.Controls.Add(txtTelefone);

            txtEmail.AccessibleName = "E-mail";
            txtEmail.Hint = "E-mail";
            txtEmail.Location = new Point(18, 144);
            txtEmail.MaxLength = 100;
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(439, 48);
            tabPageCadastro.Controls.Add(txtEmail);

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(500, 412);
            Name = "CadastroCliente";
            Text = "Clientes";
            tabPageCadastro.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
