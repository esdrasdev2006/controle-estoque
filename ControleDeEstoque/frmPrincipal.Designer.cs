namespace ControleDeEstoque
{
    partial class frmPrincipal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPrincipal));
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            statusStrip1 = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();
            lblResumo = new ToolStripStatusLabel();
            lblDeposito = new ToolStripStatusLabel();
            lblUsuario = new ToolStripStatusLabel();
            lblData = new ToolStripStatusLabel();
            menuStrip1 = new MenuStrip();
            mnuArquivo = new ToolStripMenuItem();
            mnuCadastro = new ToolStripMenuItem();
            mnuMovimentacoes = new ToolStripMenuItem();
            mnuRelatórios = new ToolStripMenuItem();
            mnuFerramentas = new ToolStripMenuItem();
            mnuAjuda = new ToolStripMenuItem();
            toolStrip1 = new ToolStrip();
            btnNovo = new ToolStripButton();
            btnEditar = new ToolStripButton();
            btnExcluir = new ToolStripButton();
            toolStripSeparator1 = new ToolStripSeparator();
            btnEntrada = new ToolStripButton();
            btnSaida = new ToolStripButton();
            toolStripSeparator2 = new ToolStripSeparator();
            btnRelatorio = new ToolStripButton();
            gprPesquisa = new GroupBox();
            btnLimpar = new Button();
            btnPesquisar = new Button();
            cboSituacao = new ComboBox();
            lblSituacao = new Label();
            cboCategoria = new ComboBox();
            lblCategoria = new Label();
            txtBusca = new TextBox();
            lblBusca = new Label();
            dgvProdutos = new DataGridView();
            colCodigo = new DataGridViewTextBoxColumn();
            colProduto = new DataGridViewTextBoxColumn();
            colCategoria = new DataGridViewTextBoxColumn();
            colUnidade = new DataGridViewTextBoxColumn();
            colSaldo = new DataGridViewTextBoxColumn();
            colMinimo = new DataGridViewTextBoxColumn();
            colPreco = new DataGridViewTextBoxColumn();
            colSituacao = new DataGridViewTextBoxColumn();
            btnNovoproduto = new Button();
            btnEditarproduto = new Button();
            btnExcluirproduto = new Button();
            btnRegistrarSaida = new Button();
            btnRegistrarEntrada = new Button();
            mnuFornecedores = new ToolStripMenuItem();
            mnuClientes = new ToolStripMenuItem();
            statusStrip1.SuspendLayout();
            menuStrip1.SuspendLayout();
            toolStrip1.SuspendLayout();
            gprPesquisa.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProdutos).BeginInit();
            SuspendLayout();
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblStatus, lblResumo, lblDeposito, lblUsuario, lblData });
            statusStrip1.Location = new Point(0, 548);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1084, 22);
            statusStrip1.TabIndex = 0;
            statusStrip1.Text = "statusStrip1";
            // 
            // lblStatus
            // 
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(43, 17);
            lblStatus.Text = "Pronto";
            // 
            // lblResumo
            // 
            lblResumo.Name = "lblResumo";
            lblResumo.Size = new Size(796, 17);
            lblResumo.Spring = true;
            lblResumo.Text = "148 produtos cadastrados  |  12 abaixo do mínimo  |  4 sem estoque";
            // 
            // lblDeposito
            // 
            lblDeposito.Name = "lblDeposito";
            lblDeposito.Size = new Size(103, 17);
            lblDeposito.Text = "Depósito Principal";
            // 
            // lblUsuario
            // 
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(127, 17);
            lblUsuario.Text = "Usuário: administrador";
            // 
            // lblData
            // 
            lblData.Name = "lblData";
            lblData.Size = new Size(0, 17);
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuArquivo, mnuCadastro, mnuMovimentacoes, mnuRelatórios, mnuFerramentas, mnuAjuda });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1084, 24);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // mnuArquivo
            // 
            mnuArquivo.Name = "mnuArquivo";
            mnuArquivo.Size = new Size(61, 20);
            mnuArquivo.Text = "Arquivo";
            // 
            // mnuCadastro
            // 
            mnuCadastro.DropDownItems.AddRange(new ToolStripItem[] { mnuFornecedores, mnuClientes });
            mnuCadastro.Name = "mnuCadastro";
            mnuCadastro.Size = new Size(71, 20);
            mnuCadastro.Text = "Cadastros";
            // 
            // mnuMovimentacoes
            // 
            mnuMovimentacoes.Name = "mnuMovimentacoes";
            mnuMovimentacoes.Size = new Size(104, 20);
            mnuMovimentacoes.Text = "Movimentações";
            // 
            // mnuRelatórios
            // 
            mnuRelatórios.Name = "mnuRelatórios";
            mnuRelatórios.Size = new Size(71, 20);
            mnuRelatórios.Text = "Relatórios";
            // 
            // mnuFerramentas
            // 
            mnuFerramentas.Name = "mnuFerramentas";
            mnuFerramentas.Size = new Size(84, 20);
            mnuFerramentas.Text = "Ferramentas";
            // 
            // mnuAjuda
            // 
            mnuAjuda.Name = "mnuAjuda";
            mnuAjuda.Size = new Size(50, 20);
            mnuAjuda.Text = "Ajuda";
            // 
            // toolStrip1
            // 
            toolStrip1.Items.AddRange(new ToolStripItem[] { btnNovo, btnEditar, btnExcluir, toolStripSeparator1, btnEntrada, btnSaida, toolStripSeparator2, btnRelatorio });
            toolStrip1.Location = new Point(0, 24);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(1084, 25);
            toolStrip1.TabIndex = 2;
            toolStrip1.Text = "toolStrip1";
            // 
            // btnNovo
            // 
            btnNovo.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnNovo.Image = (Image)resources.GetObject("btnNovo.Image");
            btnNovo.ImageTransparentColor = Color.Magenta;
            btnNovo.Name = "btnNovo";
            btnNovo.Size = new Size(40, 22);
            btnNovo.Text = "Novo";
            // 
            // btnEditar
            // 
            btnEditar.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnEditar.Image = (Image)resources.GetObject("btnEditar.Image");
            btnEditar.ImageTransparentColor = Color.Magenta;
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(41, 22);
            btnEditar.Text = "Editar";
            // 
            // btnExcluir
            // 
            btnExcluir.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnExcluir.Image = (Image)resources.GetObject("btnExcluir.Image");
            btnExcluir.ImageTransparentColor = Color.Magenta;
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(46, 22);
            btnExcluir.Text = "Excluir";
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(6, 25);
            // 
            // btnEntrada
            // 
            btnEntrada.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnEntrada.Image = (Image)resources.GetObject("btnEntrada.Image");
            btnEntrada.ImageTransparentColor = Color.Magenta;
            btnEntrada.Name = "btnEntrada";
            btnEntrada.Size = new Size(51, 22);
            btnEntrada.Text = "Entrada";
            // 
            // btnSaida
            // 
            btnSaida.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnSaida.Image = (Image)resources.GetObject("btnSaida.Image");
            btnSaida.ImageTransparentColor = Color.Magenta;
            btnSaida.Name = "btnSaida";
            btnSaida.Size = new Size(39, 22);
            btnSaida.Text = "Saída";
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(6, 25);
            // 
            // btnRelatorio
            // 
            btnRelatorio.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnRelatorio.Image = (Image)resources.GetObject("btnRelatorio.Image");
            btnRelatorio.ImageTransparentColor = Color.Magenta;
            btnRelatorio.Name = "btnRelatorio";
            btnRelatorio.Size = new Size(58, 22);
            btnRelatorio.Text = "Relatório";
            // 
            // gprPesquisa
            // 
            gprPesquisa.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            gprPesquisa.Controls.Add(btnLimpar);
            gprPesquisa.Controls.Add(btnPesquisar);
            gprPesquisa.Controls.Add(cboSituacao);
            gprPesquisa.Controls.Add(lblSituacao);
            gprPesquisa.Controls.Add(cboCategoria);
            gprPesquisa.Controls.Add(lblCategoria);
            gprPesquisa.Controls.Add(txtBusca);
            gprPesquisa.Controls.Add(lblBusca);
            gprPesquisa.Location = new Point(12, 52);
            gprPesquisa.Name = "gprPesquisa";
            gprPesquisa.Size = new Size(1060, 60);
            gprPesquisa.TabIndex = 3;
            gprPesquisa.TabStop = false;
            gprPesquisa.Tag = "";
            gprPesquisa.Text = "Pesquisa";
            // 
            // btnLimpar
            // 
            btnLimpar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLimpar.Location = new Point(968, 24);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(80, 26);
            btnLimpar.TabIndex = 7;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = true;
            // 
            // btnPesquisar
            // 
            btnPesquisar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnPesquisar.Location = new Point(861, 24);
            btnPesquisar.Name = "btnPesquisar";
            btnPesquisar.Size = new Size(92, 26);
            btnPesquisar.TabIndex = 6;
            btnPesquisar.Text = "Pesquisar";
            btnPesquisar.UseVisualStyleBackColor = true;
            // 
            // cboSituacao
            // 
            cboSituacao.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSituacao.FormattingEnabled = true;
            cboSituacao.Location = new Point(697, 26);
            cboSituacao.Name = "cboSituacao";
            cboSituacao.Size = new Size(160, 23);
            cboSituacao.TabIndex = 5;
            // 
            // lblSituacao
            // 
            lblSituacao.AutoSize = true;
            lblSituacao.Location = new Point(633, 30);
            lblSituacao.Name = "lblSituacao";
            lblSituacao.Size = new Size(58, 15);
            lblSituacao.TabIndex = 4;
            lblSituacao.Text = "Situação: ";
            // 
            // cboCategoria
            // 
            cboCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategoria.FormattingEnabled = true;
            cboCategoria.Location = new Point(445, 26);
            cboCategoria.Name = "cboCategoria";
            cboCategoria.Size = new Size(170, 23);
            cboCategoria.TabIndex = 3;
            // 
            // lblCategoria
            // 
            lblCategoria.AutoSize = true;
            lblCategoria.Location = new Point(375, 30);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(64, 15);
            lblCategoria.TabIndex = 2;
            lblCategoria.Text = "Categoria: ";
            // 
            // txtBusca
            // 
            txtBusca.Location = new Point(112, 26);
            txtBusca.Name = "txtBusca";
            txtBusca.PlaceholderText = "Ex.: cimento CP II ou CIM-001";
            txtBusca.Size = new Size(250, 23);
            txtBusca.TabIndex = 1;
            // 
            // lblBusca
            // 
            lblBusca.AutoSize = true;
            lblBusca.Location = new Point(6, 30);
            lblBusca.Name = "lblBusca";
            lblBusca.Size = new Size(100, 15);
            lblBusca.TabIndex = 0;
            lblBusca.Text = "Produto/Código: ";
            // 
            // dgvProdutos
            // 
            dgvProdutos.AllowUserToAddRows = false;
            dgvProdutos.AllowUserToDeleteRows = false;
            dataGridViewCellStyle5.BackColor = Color.WhiteSmoke;
            dgvProdutos.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
            dgvProdutos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvProdutos.BackgroundColor = Color.White;
            dgvProdutos.BorderStyle = BorderStyle.Fixed3D;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = SystemColors.ButtonFace;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.True;
            dgvProdutos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
            dgvProdutos.ColumnHeadersHeight = 30;
            dgvProdutos.Columns.AddRange(new DataGridViewColumn[] { colCodigo, colProduto, colCategoria, colUnidade, colSaldo, colMinimo, colPreco, colSituacao });
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle8.BackColor = SystemColors.Window;
            dataGridViewCellStyle8.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle8.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle8.NullValue = null;
            dataGridViewCellStyle8.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.False;
            dgvProdutos.DefaultCellStyle = dataGridViewCellStyle8;
            dgvProdutos.EnableHeadersVisualStyles = false;
            dgvProdutos.Location = new Point(8, 119);
            dgvProdutos.MultiSelect = false;
            dgvProdutos.Name = "dgvProdutos";
            dgvProdutos.RowTemplate.Height = 28;
            dgvProdutos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProdutos.Size = new Size(1064, 368);
            dgvProdutos.TabIndex = 4;
            dgvProdutos.CellFormatting += dgvProdutos_CellFormatting;
            // 
            // colCodigo
            // 
            colCodigo.DataPropertyName = "Codigo";
            colCodigo.HeaderText = "Código";
            colCodigo.Name = "colCodigo";
            colCodigo.Width = 90;
            // 
            // colProduto
            // 
            colProduto.DataPropertyName = "Produto";
            colProduto.HeaderText = "Produto";
            colProduto.Name = "colProduto";
            colProduto.Width = 300;
            // 
            // colCategoria
            // 
            colCategoria.DataPropertyName = "Categoria";
            colCategoria.HeaderText = "Categoria";
            colCategoria.Name = "colCategoria";
            colCategoria.Width = 130;
            // 
            // colUnidade
            // 
            colUnidade.DataPropertyName = "Unidade";
            colUnidade.HeaderText = "Un.";
            colUnidade.Name = "colUnidade";
            colUnidade.Width = 60;
            // 
            // colSaldo
            // 
            colSaldo.DataPropertyName = "Saldo";
            colSaldo.HeaderText = "Saldo";
            colSaldo.Name = "colSaldo";
            colSaldo.Width = 90;
            // 
            // colMinimo
            // 
            colMinimo.DataPropertyName = "EstoqueMin";
            colMinimo.HeaderText = "Estoque Mín.";
            colMinimo.Name = "colMinimo";
            // 
            // colPreco
            // 
            colPreco.DataPropertyName = "Preco";
            dataGridViewCellStyle7.Format = "N2";
            colPreco.DefaultCellStyle = dataGridViewCellStyle7;
            colPreco.HeaderText = "Preço Unid. (R$)";
            colPreco.Name = "colPreco";
            colPreco.Width = 110;
            // 
            // colSituacao
            // 
            colSituacao.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colSituacao.DataPropertyName = "Situacao";
            colSituacao.HeaderText = "Situação";
            colSituacao.Name = "colSituacao";
            // 
            // btnNovoproduto
            // 
            btnNovoproduto.Location = new Point(12, 505);
            btnNovoproduto.Name = "btnNovoproduto";
            btnNovoproduto.Size = new Size(120, 32);
            btnNovoproduto.TabIndex = 5;
            btnNovoproduto.Text = "Novo Produto";
            btnNovoproduto.UseVisualStyleBackColor = true;
            btnNovoproduto.Click += btnNovoproduto_Click;
            // 
            // btnEditarproduto
            // 
            btnEditarproduto.Location = new Point(140, 505);
            btnEditarproduto.Name = "btnEditarproduto";
            btnEditarproduto.Size = new Size(90, 32);
            btnEditarproduto.TabIndex = 6;
            btnEditarproduto.Text = "Editar";
            btnEditarproduto.UseVisualStyleBackColor = true;
            // 
            // btnExcluirproduto
            // 
            btnExcluirproduto.Location = new Point(238, 505);
            btnExcluirproduto.Name = "btnExcluirproduto";
            btnExcluirproduto.Size = new Size(90, 32);
            btnExcluirproduto.TabIndex = 7;
            btnExcluirproduto.Text = "Excluir";
            btnExcluirproduto.UseVisualStyleBackColor = true;
            // 
            // btnRegistrarSaida
            // 
            btnRegistrarSaida.Location = new Point(948, 505);
            btnRegistrarSaida.Name = "btnRegistrarSaida";
            btnRegistrarSaida.Size = new Size(130, 32);
            btnRegistrarSaida.TabIndex = 8;
            btnRegistrarSaida.Text = "Saida";
            btnRegistrarSaida.UseVisualStyleBackColor = true;
            // 
            // btnRegistrarEntrada
            // 
            btnRegistrarEntrada.Location = new Point(800, 505);
            btnRegistrarEntrada.Name = "btnRegistrarEntrada";
            btnRegistrarEntrada.Size = new Size(140, 32);
            btnRegistrarEntrada.TabIndex = 9;
            btnRegistrarEntrada.Text = "Entrada";
            btnRegistrarEntrada.UseVisualStyleBackColor = true;
            btnRegistrarEntrada.Click += btnRegistrarEntrada_Click;
            // 
            // mnuFornecedores
            // 
            mnuFornecedores.Name = "mnuFornecedores";
            mnuFornecedores.Size = new Size(180, 22);
            mnuFornecedores.Text = "Fornecedores";
            // 
            // mnuClientes
            // 
            mnuClientes.Name = "mnuClientes";
            mnuClientes.Size = new Size(180, 22);
            mnuClientes.Text = "Clientes";
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Window;
            ClientSize = new Size(1084, 570);
            Controls.Add(btnRegistrarEntrada);
            Controls.Add(btnRegistrarSaida);
            Controls.Add(btnExcluirproduto);
            Controls.Add(btnEditarproduto);
            Controls.Add(btnNovoproduto);
            Controls.Add(dgvProdutos);
            Controls.Add(gprPesquisa);
            Controls.Add(toolStrip1);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "frmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Controle Estoque - Distribuidora de Cimentos";
            Load += frmPrincipal_Load;
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            gprPesquisa.ResumeLayout(false);
            gprPesquisa.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProdutos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private StatusStrip statusStrip1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuArquivo;
        private ToolStripMenuItem mnuCadastro;
        private ToolStripMenuItem mnuMovimentacoes;
        private ToolStripMenuItem mnuRelatórios;
        private ToolStripMenuItem mnuFerramentas;
        private ToolStripMenuItem mnuAjuda;
        private ToolStrip toolStrip1;
        private ToolStripButton btnNovo;
        private ToolStripButton btnEditar;
        private ToolStripButton btnExcluir;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripButton btnEntrada;
        private ToolStripButton btnSaida;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripButton btnRelatorio;
        private ToolStripStatusLabel lblStatus;
        private ToolStripStatusLabel lblResumo;
        private ToolStripStatusLabel lblDeposito;
        private ToolStripStatusLabel lblUsuario;
        private ToolStripStatusLabel lblData;
        private GroupBox gprPesquisa;
        private Label lblBusca;
        private TextBox txtBusca;
        private Label lblCategoria;
        private ComboBox cboCategoria;
        private ComboBox cboSituacao;
        private Label lblSituacao;
        private Button btnPesquisar;
        private Button btnLimpar;
        private DataGridView dgvProdutos;
        private Button btnNovoproduto;
        private Button btnEditarproduto;
        private Button btnExcluirproduto;
        private Button btnRegistrarSaida;
        private Button btnRegistrarEntrada;
        private DataGridViewTextBoxColumn colCodigo;
        private DataGridViewTextBoxColumn colProduto;
        private DataGridViewTextBoxColumn colCategoria;
        private DataGridViewTextBoxColumn colUnidade;
        private DataGridViewTextBoxColumn colSaldo;
        private DataGridViewTextBoxColumn colMinimo;
        private DataGridViewTextBoxColumn colPreco;
        private DataGridViewTextBoxColumn colSituacao;
        private ToolStripMenuItem mnuFornecedores;
        private ToolStripMenuItem mnuClientes;
    }
}
