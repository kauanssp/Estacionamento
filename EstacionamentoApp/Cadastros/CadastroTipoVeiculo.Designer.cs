namespace EstacionamentoApp.Cadastros
{
    partial class CadastroTipoVeiculo
    {
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtDescricao = null!;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtValorHora = null!;

        private void InitializeComponent()
        {
            txtDescricao = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtValorHora = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            tabPageCadastro.SuspendLayout();
            tabControlCadastro.SuspendLayout();
            SuspendLayout();

            tabPageCadastro.Controls.Add(txtDescricao);
            tabPageCadastro.Controls.Add(txtValorHora);
            txtDescricao.AccessibleName = "Descrição";
            txtDescricao.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtDescricao.Hint = "Descrição";
            txtDescricao.Location = new Point(112, 16);
            txtDescricao.MaxLength = 30;
            txtDescricao.Name = "txtDescricao";
            txtDescricao.Size = new Size(345, 48);
            txtDescricao.TabIndex = 1;
            txtValorHora.AccessibleName = "Valor por hora";
            txtValorHora.Hint = "Valor por hora (R$)";
            txtValorHora.Location = new Point(18, 80);
            txtValorHora.Name = "txtValorHora";
            txtValorHora.Size = new Size(207, 48);
            txtValorHora.TabIndex = 2;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(500, 412);
            Location = new Point(0, 0);
            Name = "CadastroTipoVeiculo";
            Text = "Tipos de veículo";
            tabPageCadastro.ResumeLayout(false);
            tabControlCadastro.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
