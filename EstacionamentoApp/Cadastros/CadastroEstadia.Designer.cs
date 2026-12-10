using ReaLTaiizor.Controls;

namespace EstacionamentoApp.Cadastros
{
    partial class CadastroEstadia
    {
        private MaterialComboBox cboVeiculo = null!;
        private MaterialComboBox cboFuncionario = null!;
        private MaterialTextBoxEdit txtObservacao = null!;
        private MaterialTextBoxEdit txtEntrada = null!;
        private MaterialTextBoxEdit txtSaida = null!;
        private MaterialTextBoxEdit txtTipo = null!;
        private MaterialTextBoxEdit txtTarifa = null!;

        private void InitializeComponent()
        {
            cboVeiculo = new MaterialComboBox();
            cboFuncionario = new MaterialComboBox();
            txtObservacao = new MaterialTextBoxEdit();
            txtEntrada = new MaterialTextBoxEdit();
            txtSaida = new MaterialTextBoxEdit();
            txtTipo = new MaterialTextBoxEdit();
            txtTarifa = new MaterialTextBoxEdit();
            tabPageCadastro.SuspendLayout();
            SuspendLayout();

            cboVeiculo.AccessibleName = "Veículo";
            cboVeiculo.Hint = "Veículo (placa)";
            cboVeiculo.Location = new Point(112, 16);
            cboVeiculo.Name = "cboVeiculo";
            cboVeiculo.Size = new Size(400, 49);
            cboVeiculo.SelectedIndexChanged += cboVeiculo_SelectedIndexChanged;
            tabPageCadastro.Controls.Add(cboVeiculo);

            cboFuncionario.AccessibleName = "Funcionário";
            cboFuncionario.Hint = "Funcionário";
            cboFuncionario.Location = new Point(18, 80);
            cboFuncionario.Name = "cboFuncionario";
            cboFuncionario.Size = new Size(494, 49);
            tabPageCadastro.Controls.Add(cboFuncionario);

            txtObservacao.AccessibleName = "Observação";
            txtObservacao.Hint = "Observação";
            txtObservacao.Location = new Point(18, 264);
            txtObservacao.MaxLength = 200;
            txtObservacao.Name = "txtObservacao";
            txtObservacao.Size = new Size(494, 48);
            tabPageCadastro.Controls.Add(txtObservacao);

            txtEntrada.Hint = "Data e hora de entrada";
            txtEntrada.Location = new Point(18, 144);
            txtEntrada.Name = "txtEntrada";
            txtEntrada.ReadOnly = true;
            txtEntrada.Size = new Size(239, 48);
            tabPageCadastro.Controls.Add(txtEntrada);

            txtSaida.Hint = "Data e hora de saída";
            txtSaida.Location = new Point(273, 144);
            txtSaida.Name = "txtSaida";
            txtSaida.ReadOnly = true;
            txtSaida.Size = new Size(239, 48);
            tabPageCadastro.Controls.Add(txtSaida);

            txtTipo.Hint = "Tipo de veículo";
            txtTipo.Location = new Point(18, 208);
            txtTipo.Name = "txtTipo";
            txtTipo.ReadOnly = true;
            txtTipo.Size = new Size(239, 48);
            tabPageCadastro.Controls.Add(txtTipo);

            txtTarifa.Hint = "Tarifa por hora (R$)";
            txtTarifa.Location = new Point(273, 208);
            txtTarifa.Name = "txtTarifa";
            txtTarifa.ReadOnly = true;
            txtTarifa.Size = new Size(239, 48);
            tabPageCadastro.Controls.Add(txtTarifa);

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(576, 480);
            MinimumSize = new Size(576, 460);
            Name = "CadastroEstadia";
            Text = "Estadias";
            tabPageCadastro.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
