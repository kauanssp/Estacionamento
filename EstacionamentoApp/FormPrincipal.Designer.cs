namespace EstacionamentoApp
{
    partial class FormPrincipal
    {
        private MenuStrip menuStrip1 = null!;
        private ToolStripMenuItem cadastrosToolStripMenuItem = null!;
        private ToolStripMenuItem tipoVeiculoToolStripMenuItem = null!;
        private ToolStripMenuItem clienteToolStripMenuItem = null!;
        private ToolStripMenuItem funcionarioToolStripMenuItem = null!;
        private ToolStripMenuItem veiculoToolStripMenuItem = null!;
        private ToolStripMenuItem movimentacaoToolStripMenuItem = null!;
        private ToolStripMenuItem estadiaToolStripMenuItem = null!;
        private ToolStripMenuItem pagamentoToolStripMenuItem = null!;

        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            cadastrosToolStripMenuItem = new ToolStripMenuItem();
            tipoVeiculoToolStripMenuItem = new ToolStripMenuItem();
            clienteToolStripMenuItem = new ToolStripMenuItem();
            funcionarioToolStripMenuItem = new ToolStripMenuItem();
            veiculoToolStripMenuItem = new ToolStripMenuItem();
            movimentacaoToolStripMenuItem = new ToolStripMenuItem();
            estadiaToolStripMenuItem = new ToolStripMenuItem();
            pagamentoToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { cadastrosToolStripMenuItem, movimentacaoToolStripMenuItem });
            menuStrip1.Location = new Point(3, 64);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(534, 24);
            menuStrip1.TabIndex = 0;
            // 
            // cadastrosToolStripMenuItem
            // 
            cadastrosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { tipoVeiculoToolStripMenuItem, clienteToolStripMenuItem, funcionarioToolStripMenuItem, veiculoToolStripMenuItem });
            cadastrosToolStripMenuItem.Name = "cadastrosToolStripMenuItem";
            cadastrosToolStripMenuItem.Size = new Size(71, 20);
            cadastrosToolStripMenuItem.Text = "Cadastros";
            // 
            // tipoVeiculoToolStripMenuItem
            // 
            tipoVeiculoToolStripMenuItem.Name = "tipoVeiculoToolStripMenuItem";
            tipoVeiculoToolStripMenuItem.Size = new Size(180, 22);
            tipoVeiculoToolStripMenuItem.Text = "Tipo de veículo";
            tipoVeiculoToolStripMenuItem.Click += tipoVeiculoToolStripMenuItem_Click;
            // 
            // clienteToolStripMenuItem
            // 
            clienteToolStripMenuItem.Name = "clienteToolStripMenuItem";
            clienteToolStripMenuItem.Size = new Size(180, 22);
            clienteToolStripMenuItem.Text = "Cliente";
            clienteToolStripMenuItem.Click += clienteToolStripMenuItem_Click;
            // 
            // funcionarioToolStripMenuItem
            // 
            funcionarioToolStripMenuItem.Name = "funcionarioToolStripMenuItem";
            funcionarioToolStripMenuItem.Size = new Size(180, 22);
            funcionarioToolStripMenuItem.Text = "Funcionário";
            funcionarioToolStripMenuItem.Click += funcionarioToolStripMenuItem_Click;
            // 
            // veiculoToolStripMenuItem
            // 
            veiculoToolStripMenuItem.Name = "veiculoToolStripMenuItem";
            veiculoToolStripMenuItem.Size = new Size(180, 22);
            veiculoToolStripMenuItem.Text = "Veículo";
            veiculoToolStripMenuItem.Click += veiculoToolStripMenuItem_Click;
            movimentacaoToolStripMenuItem.Name = "movimentacaoToolStripMenuItem";
            movimentacaoToolStripMenuItem.Text = "Movimentação";
            movimentacaoToolStripMenuItem.DropDownItems.Add(estadiaToolStripMenuItem);
            movimentacaoToolStripMenuItem.DropDownItems.Add(pagamentoToolStripMenuItem);
            estadiaToolStripMenuItem.Name = "estadiaToolStripMenuItem";
            estadiaToolStripMenuItem.Text = "Estadia";
            estadiaToolStripMenuItem.Click += estadiaToolStripMenuItem_Click;
            pagamentoToolStripMenuItem.Name = "pagamentoToolStripMenuItem";
            pagamentoToolStripMenuItem.Text = "Pagamento";
            pagamentoToolStripMenuItem.Click += pagamentoToolStripMenuItem_Click;
            // 
            // FormPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(540, 356);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "FormPrincipal";
            Text = "Estacionamento";
            WindowState = FormWindowState.Maximized;
            FormClosing += FormPrincipal_FormClosing;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
