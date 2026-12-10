using ReaLTaiizor.Controls;

namespace EstacionamentoApp.Cadastros
{
    partial class CadastroPagamento
    {
        private MaterialComboBox cboEstadia = null!;
        private MaterialComboBox cboFormaPagamento = null!;
        private MaterialTextBoxEdit txtEntrada = null!;
        private MaterialTextBoxEdit txtSaida = null!;
        private MaterialTextBoxEdit txtTotal = null!;
        private MaterialTextBoxEdit txtTipo = null!;
        private MaterialTextBoxEdit txtTarifa = null!;
        private System.Windows.Forms.GroupBox dadosEstadia = null!;

        private void InitializeComponent()
        {
            cboEstadia = new MaterialComboBox();
            cboFormaPagamento = new MaterialComboBox();
            txtEntrada = new MaterialTextBoxEdit();
            txtSaida = new MaterialTextBoxEdit();
            txtTotal = new MaterialTextBoxEdit();
            txtTipo = new MaterialTextBoxEdit();
            txtTarifa = new MaterialTextBoxEdit();
            dadosEstadia = new System.Windows.Forms.GroupBox();
            tabPageCadastro.SuspendLayout();
            tabControlCadastro.SuspendLayout();
            dadosEstadia.SuspendLayout();
            SuspendLayout();
            //
            // tabPageCadastro
            //
            tabPageCadastro.Controls.Add(cboFormaPagamento);
            tabPageCadastro.Controls.Add(dadosEstadia);
            tabPageCadastro.Size = new Size(562, 339);
            tabPageCadastro.Controls.SetChildIndex(dadosEstadia, 0);
            tabPageCadastro.Controls.SetChildIndex(cboFormaPagamento, 0);
            tabPageCadastro.Controls.SetChildIndex(txtId, 0);
            //
            // tabControlCadastro
            //
            tabControlCadastro.Size = new Size(570, 367);
            //
            // btnExcluir
            //
            //
            // btnEditar
            //
            btnEditar.Visible = false;
            //
            // btnNovo
            //
            //
            // btnSalvar
            //
            //
            // txtId
            //
            txtId.Location = new Point(18, 12);
            //
            // cboEstadia
            //
            cboEstadia.AutoResize = false;
            cboEstadia.BackColor = Color.FromArgb(255, 255, 255);
            cboEstadia.Depth = 0;
            cboEstadia.DrawMode = DrawMode.OwnerDrawVariable;
            cboEstadia.DropDownHeight = 174;
            cboEstadia.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEstadia.DropDownWidth = 121;
            cboEstadia.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboEstadia.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboEstadia.FormattingEnabled = true;
            cboEstadia.Hint = "Estadia em aberto";
            cboEstadia.IntegralHeight = false;
            cboEstadia.ItemHeight = 43;
            cboEstadia.Location = new Point(10, 22);
            cboEstadia.MaxDropDownItems = 4;
            cboEstadia.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboEstadia.Name = "cboEstadia";
            cboEstadia.Size = new Size(494, 49);
            cboEstadia.StartIndex = 0;
            cboEstadia.TabIndex = 0;
            cboEstadia.SelectedIndexChanged += cboEstadia_SelectedIndexChanged;
            cboEstadia.Format += cboEstadia_Format;
            //
            // cboFormaPagamento
            //
            cboFormaPagamento.AutoResize = false;
            cboFormaPagamento.BackColor = Color.FromArgb(255, 255, 255);
            cboFormaPagamento.Depth = 0;
            cboFormaPagamento.DrawMode = DrawMode.OwnerDrawVariable;
            cboFormaPagamento.DropDownHeight = 174;
            cboFormaPagamento.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFormaPagamento.DropDownWidth = 121;
            cboFormaPagamento.Enabled = false;
            cboFormaPagamento.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboFormaPagamento.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboFormaPagamento.Hint = "Forma de pagamento";
            cboFormaPagamento.IntegralHeight = false;
            cboFormaPagamento.ItemHeight = 43;
            cboFormaPagamento.Items.AddRange(new object[] { "Dinheiro", "Pix", "Débito", "Crédito" });
            cboFormaPagamento.Location = new Point(106, 12);
            cboFormaPagamento.MaxDropDownItems = 4;
            cboFormaPagamento.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboFormaPagamento.Name = "cboFormaPagamento";
            cboFormaPagamento.Size = new Size(426, 49);
            cboFormaPagamento.StartIndex = 0;
            cboFormaPagamento.TabIndex = 3;
            //
            // txtEntrada
            //
            txtEntrada.AnimateReadOnly = false;
            txtEntrada.AutoCompleteMode = AutoCompleteMode.None;
            txtEntrada.AutoCompleteSource = AutoCompleteSource.None;
            txtEntrada.BackgroundImageLayout = ImageLayout.None;
            txtEntrada.CharacterCasing = CharacterCasing.Normal;
            txtEntrada.Depth = 0;
            txtEntrada.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtEntrada.HideSelection = true;
            txtEntrada.Hint = "Data e hora de entrada";
            txtEntrada.LeadingIcon = null;
            txtEntrada.Location = new Point(10, 74);
            txtEntrada.MaxLength = 32767;
            txtEntrada.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtEntrada.Name = "txtEntrada";
            txtEntrada.PasswordChar = '\0';
            txtEntrada.PrefixSuffixText = null;
            txtEntrada.ReadOnly = true;
            txtEntrada.RightToLeft = RightToLeft.No;
            txtEntrada.SelectedText = "";
            txtEntrada.SelectionLength = 0;
            txtEntrada.SelectionStart = 0;
            txtEntrada.ShortcutsEnabled = true;
            txtEntrada.Size = new Size(240, 48);
            txtEntrada.TabIndex = 1;
            txtEntrada.TabStop = false;
            txtEntrada.TextAlign = HorizontalAlignment.Left;
            txtEntrada.TrailingIcon = null;
            txtEntrada.UseSystemPasswordChar = false;
            //
            // txtSaida
            //
            txtSaida.AnimateReadOnly = false;
            txtSaida.AutoCompleteMode = AutoCompleteMode.None;
            txtSaida.AutoCompleteSource = AutoCompleteSource.None;
            txtSaida.BackgroundImageLayout = ImageLayout.None;
            txtSaida.CharacterCasing = CharacterCasing.Normal;
            txtSaida.Depth = 0;
            txtSaida.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtSaida.HideSelection = true;
            txtSaida.Hint = "Data e hora de saída";
            txtSaida.LeadingIcon = null;
            txtSaida.Location = new Point(264, 74);
            txtSaida.MaxLength = 32767;
            txtSaida.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtSaida.Name = "txtSaida";
            txtSaida.PasswordChar = '\0';
            txtSaida.PrefixSuffixText = null;
            txtSaida.ReadOnly = true;
            txtSaida.RightToLeft = RightToLeft.No;
            txtSaida.SelectedText = "";
            txtSaida.SelectionLength = 0;
            txtSaida.SelectionStart = 0;
            txtSaida.ShortcutsEnabled = true;
            txtSaida.Size = new Size(240, 48);
            txtSaida.TabIndex = 2;
            txtSaida.TabStop = false;
            txtSaida.TextAlign = HorizontalAlignment.Left;
            txtSaida.TrailingIcon = null;
            txtSaida.UseSystemPasswordChar = false;
            //
            // txtTotal
            //
            txtTotal.AnimateReadOnly = false;
            txtTotal.AutoCompleteMode = AutoCompleteMode.None;
            txtTotal.AutoCompleteSource = AutoCompleteSource.None;
            txtTotal.BackgroundImageLayout = ImageLayout.None;
            txtTotal.CharacterCasing = CharacterCasing.Normal;
            txtTotal.Depth = 0;
            txtTotal.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtTotal.HideSelection = true;
            txtTotal.Hint = "Total (R$)";
            txtTotal.LeadingIcon = null;
            txtTotal.Location = new Point(335, 130);
            txtTotal.MaxLength = 32767;
            txtTotal.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtTotal.Name = "txtTotal";
            txtTotal.PasswordChar = '\0';
            txtTotal.PrefixSuffixText = null;
            txtTotal.ReadOnly = true;
            txtTotal.RightToLeft = RightToLeft.No;
            txtTotal.SelectedText = "";
            txtTotal.SelectionLength = 0;
            txtTotal.SelectionStart = 0;
            txtTotal.ShortcutsEnabled = true;
            txtTotal.Size = new Size(169, 48);
            txtTotal.TabIndex = 3;
            txtTotal.TabStop = false;
            txtTotal.TextAlign = HorizontalAlignment.Left;
            txtTotal.TrailingIcon = null;
            txtTotal.UseSystemPasswordChar = false;
            //
            // txtTipo
            //
            txtTipo.AnimateReadOnly = false;
            txtTipo.AutoCompleteMode = AutoCompleteMode.None;
            txtTipo.AutoCompleteSource = AutoCompleteSource.None;
            txtTipo.BackgroundImageLayout = ImageLayout.None;
            txtTipo.CharacterCasing = CharacterCasing.Normal;
            txtTipo.Depth = 0;
            txtTipo.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtTipo.HideSelection = true;
            txtTipo.Hint = "Tipo de veículo";
            txtTipo.LeadingIcon = null;
            txtTipo.Location = new Point(10, 130);
            txtTipo.MaxLength = 32767;
            txtTipo.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtTipo.Name = "txtTipo";
            txtTipo.PasswordChar = '\0';
            txtTipo.PrefixSuffixText = null;
            txtTipo.ReadOnly = true;
            txtTipo.RightToLeft = RightToLeft.No;
            txtTipo.SelectedText = "";
            txtTipo.SelectionLength = 0;
            txtTipo.SelectionStart = 0;
            txtTipo.ShortcutsEnabled = true;
            txtTipo.Size = new Size(160, 48);
            txtTipo.TabIndex = 4;
            txtTipo.TabStop = false;
            txtTipo.TextAlign = HorizontalAlignment.Left;
            txtTipo.TrailingIcon = null;
            txtTipo.UseSystemPasswordChar = false;
            //
            // txtTarifa
            //
            txtTarifa.AnimateReadOnly = false;
            txtTarifa.AutoCompleteMode = AutoCompleteMode.None;
            txtTarifa.AutoCompleteSource = AutoCompleteSource.None;
            txtTarifa.BackgroundImageLayout = ImageLayout.None;
            txtTarifa.CharacterCasing = CharacterCasing.Normal;
            txtTarifa.Depth = 0;
            txtTarifa.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtTarifa.HideSelection = true;
            txtTarifa.Hint = "Tarifa por hora (R$)";
            txtTarifa.LeadingIcon = null;
            txtTarifa.Location = new Point(179, 130);
            txtTarifa.MaxLength = 32767;
            txtTarifa.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtTarifa.Name = "txtTarifa";
            txtTarifa.PasswordChar = '\0';
            txtTarifa.PrefixSuffixText = null;
            txtTarifa.ReadOnly = true;
            txtTarifa.RightToLeft = RightToLeft.No;
            txtTarifa.SelectedText = "";
            txtTarifa.SelectionLength = 0;
            txtTarifa.SelectionStart = 0;
            txtTarifa.ShortcutsEnabled = true;
            txtTarifa.Size = new Size(147, 48);
            txtTarifa.TabIndex = 5;
            txtTarifa.TabStop = false;
            txtTarifa.TextAlign = HorizontalAlignment.Left;
            txtTarifa.TrailingIcon = null;
            txtTarifa.UseSystemPasswordChar = false;
            //
            // dadosEstadia
            //
            dadosEstadia.Controls.Add(cboEstadia);
            dadosEstadia.Controls.Add(txtEntrada);
            dadosEstadia.Controls.Add(txtSaida);
            dadosEstadia.Controls.Add(txtTotal);
            dadosEstadia.Controls.Add(txtTipo);
            dadosEstadia.Controls.Add(txtTarifa);
            dadosEstadia.Location = new Point(18, 69);
            dadosEstadia.Name = "dadosEstadia";
            dadosEstadia.Size = new Size(514, 192);
            dadosEstadia.TabIndex = 4;
            dadosEstadia.TabStop = false;
            dadosEstadia.Text = "Dados da estadia";
            //
            // CadastroPagamento
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(576, 434);
            Location = new Point(0, 0);
            MinimumSize = new Size(576, 420);
            Name = "CadastroPagamento";
            Text = "Pagamento";
            tabPageCadastro.ResumeLayout(false);
            tabControlCadastro.ResumeLayout(false);
            dadosEstadia.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
