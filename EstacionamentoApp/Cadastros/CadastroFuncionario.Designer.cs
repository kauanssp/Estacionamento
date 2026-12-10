using ReaLTaiizor.Controls;

namespace EstacionamentoApp.Cadastros
{
    partial class CadastroFuncionario
    {
        private MaterialTextBoxEdit txtNome = null!;
        private MaterialTextBoxEdit txtCpf = null!;
        private MaterialTextBoxEdit txtTelefone = null!;
        private MaterialTextBoxEdit txtCargo = null!;
        private MaterialTextBoxEdit txtSalario = null!;

        private void InitializeComponent()
        {
            txtNome = new MaterialTextBoxEdit();
            txtCpf = new MaterialTextBoxEdit();
            txtTelefone = new MaterialTextBoxEdit();
            txtCargo = new MaterialTextBoxEdit();
            txtSalario = new MaterialTextBoxEdit();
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

            txtCargo.AccessibleName = "Cargo";
            txtCargo.Hint = "Cargo";
            txtCargo.Location = new Point(18, 144);
            txtCargo.MaxLength = 50;
            txtCargo.Name = "txtCargo";
            txtCargo.Size = new Size(207, 48);
            tabPageCadastro.Controls.Add(txtCargo);

            txtSalario.AccessibleName = "Salário (R$)";
            txtSalario.Hint = "Salário (R$)";
            txtSalario.Location = new Point(241, 144);
            txtSalario.MaxLength = 12;
            txtSalario.Name = "txtSalario";
            txtSalario.Size = new Size(216, 48);
            tabPageCadastro.Controls.Add(txtSalario);

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(500, 412);
            Name = "CadastroFuncionario";
            Text = "Funcionários";
            tabPageCadastro.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
