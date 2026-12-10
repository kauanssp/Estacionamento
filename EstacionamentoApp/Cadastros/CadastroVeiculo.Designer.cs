using ReaLTaiizor.Controls;

namespace EstacionamentoApp.Cadastros
{
    partial class CadastroVeiculo
    {
        private MaterialTextBoxEdit txtPlaca = null!;
        private MaterialTextBoxEdit txtModelo = null!;
        private MaterialTextBoxEdit txtCor = null!;
        private MaterialComboBox cboCliente = null!;
        private MaterialComboBox cboTipoVeiculo = null!;

        private void InitializeComponent()
        {
            txtPlaca = new MaterialTextBoxEdit();
            txtModelo = new MaterialTextBoxEdit();
            txtCor = new MaterialTextBoxEdit();
            cboCliente = new MaterialComboBox();
            cboTipoVeiculo = new MaterialComboBox();
            tabPageCadastro.SuspendLayout();
            SuspendLayout();

            txtPlaca.AccessibleName = "Placa";
            txtPlaca.Hint = "Placa";
            txtPlaca.Location = new Point(112, 16);
            txtPlaca.MaxLength = 7;
            txtPlaca.Name = "txtPlaca";
            txtPlaca.Size = new Size(160, 48);
            tabPageCadastro.Controls.Add(txtPlaca);

            txtModelo.AccessibleName = "Modelo";
            txtModelo.Hint = "Modelo";
            txtModelo.Location = new Point(18, 80);
            txtModelo.MaxLength = 50;
            txtModelo.Name = "txtModelo";
            txtModelo.Size = new Size(207, 48);
            tabPageCadastro.Controls.Add(txtModelo);

            txtCor.AccessibleName = "Cor";
            txtCor.Hint = "Cor";
            txtCor.Location = new Point(241, 80);
            txtCor.MaxLength = 30;
            txtCor.Name = "txtCor";
            txtCor.Size = new Size(216, 48);
            tabPageCadastro.Controls.Add(txtCor);

            cboCliente.AccessibleName = "Cliente";
            cboCliente.Hint = "Cliente";
            cboCliente.Location = new Point(18, 144);
            cboCliente.Name = "cboCliente";
            cboCliente.Size = new Size(207, 49);
            tabPageCadastro.Controls.Add(cboCliente);

            cboTipoVeiculo.AccessibleName = "Tipo de veículo";
            cboTipoVeiculo.Hint = "Tipo de veículo";
            cboTipoVeiculo.Location = new Point(241, 144);
            cboTipoVeiculo.Name = "cboTipoVeiculo";
            cboTipoVeiculo.Size = new Size(216, 49);
            tabPageCadastro.Controls.Add(cboTipoVeiculo);

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(500, 412);
            Name = "CadastroVeiculo";
            Text = "Veículos";
            tabPageCadastro.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
