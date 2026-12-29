namespace ControleDeEstoque
{
    partial class frmProduto
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblCodigo = new Label();
            txtCodigo = new TextBox();
            lblCategoria = new Label();
            lblUnidade = new Label();
            cboCategoria = new ComboBox();
            cboUnidade = new ComboBox();
            lblDescricao = new Label();
            txtDescricao = new TextBox();
            lblFornecedor = new Label();
            cboFornecedor = new ComboBox();
            lblPreco = new Label();
            txtPreco = new TextBox();
            label1 = new Label();
            label2 = new Label();
            numEstoqueMinimo = new NumericUpDown();
            numEstoqueInicial = new NumericUpDown();
            label3 = new Label();
            txtObservacoes = new TextBox();
            btnSalvar = new Button();
            btnCancelar = new Button();
            ((System.ComponentModel.ISupportInitialize)numEstoqueMinimo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numEstoqueInicial).BeginInit();
            SuspendLayout();
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Location = new Point(33, 35);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(52, 15);
            lblCodigo.TabIndex = 0;
            lblCodigo.Text = "Código: ";
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(33, 53);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(165, 23);
            txtCodigo.TabIndex = 1;
            // 
            // lblCategoria
            // 
            lblCategoria.AutoSize = true;
            lblCategoria.Location = new Point(224, 35);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(61, 15);
            lblCategoria.TabIndex = 2;
            lblCategoria.Text = "Categoria:";
            // 
            // lblUnidade
            // 
            lblUnidade.AutoSize = true;
            lblUnidade.Location = new Point(414, 35);
            lblUnidade.Name = "lblUnidade";
            lblUnidade.Size = new Size(57, 15);
            lblUnidade.TabIndex = 4;
            lblUnidade.Text = "Unidade: ";
            // 
            // cboCategoria
            // 
            cboCategoria.FormattingEnabled = true;
            cboCategoria.Location = new Point(224, 53);
            cboCategoria.Name = "cboCategoria";
            cboCategoria.Size = new Size(165, 23);
            cboCategoria.TabIndex = 5;
            // 
            // cboUnidade
            // 
            cboUnidade.FormattingEnabled = true;
            cboUnidade.Location = new Point(414, 53);
            cboUnidade.Name = "cboUnidade";
            cboUnidade.Size = new Size(143, 23);
            cboUnidade.TabIndex = 6;
            // 
            // lblDescricao
            // 
            lblDescricao.AutoSize = true;
            lblDescricao.Location = new Point(33, 91);
            lblDescricao.Name = "lblDescricao";
            lblDescricao.Size = new Size(127, 15);
            lblDescricao.TabIndex = 7;
            lblDescricao.Text = "Descrição do Produto: ";
            // 
            // txtDescricao
            // 
            txtDescricao.Location = new Point(33, 109);
            txtDescricao.Multiline = true;
            txtDescricao.Name = "txtDescricao";
            txtDescricao.Size = new Size(524, 23);
            txtDescricao.TabIndex = 8;
            // 
            // lblFornecedor
            // 
            lblFornecedor.AutoSize = true;
            lblFornecedor.Location = new Point(33, 161);
            lblFornecedor.Name = "lblFornecedor";
            lblFornecedor.Size = new Size(70, 15);
            lblFornecedor.TabIndex = 9;
            lblFornecedor.Text = "Fornecedor:";
            // 
            // cboFornecedor
            // 
            cboFornecedor.FormattingEnabled = true;
            cboFornecedor.Location = new Point(33, 179);
            cboFornecedor.Name = "cboFornecedor";
            cboFornecedor.Size = new Size(287, 23);
            cboFornecedor.TabIndex = 10;
            // 
            // lblPreco
            // 
            lblPreco.AutoSize = true;
            lblPreco.Location = new Point(347, 161);
            lblPreco.Name = "lblPreco";
            lblPreco.Size = new Size(112, 15);
            lblPreco.TabIndex = 11;
            lblPreco.Text = "Preço Unitário (R$) :";
            // 
            // txtPreco
            // 
            txtPreco.Location = new Point(347, 179);
            txtPreco.Multiline = true;
            txtPreco.Name = "txtPreco";
            txtPreco.Size = new Size(210, 23);
            txtPreco.TabIndex = 12;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(33, 235);
            label1.Name = "label1";
            label1.Size = new Size(100, 15);
            label1.TabIndex = 13;
            label1.Text = "Estoque Mínimo: ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(347, 235);
            label2.Name = "label2";
            label2.Size = new Size(89, 15);
            label2.TabIndex = 14;
            label2.Text = "Estoque Inicial: ";
            // 
            // numEstoqueMinimo
            // 
            numEstoqueMinimo.Location = new Point(33, 253);
            numEstoqueMinimo.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numEstoqueMinimo.Name = "numEstoqueMinimo";
            numEstoqueMinimo.Size = new Size(120, 23);
            numEstoqueMinimo.TabIndex = 15;
            // 
            // numEstoqueInicial
            // 
            numEstoqueInicial.Location = new Point(347, 253);
            numEstoqueInicial.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numEstoqueInicial.Name = "numEstoqueInicial";
            numEstoqueInicial.Size = new Size(120, 23);
            numEstoqueInicial.TabIndex = 16;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(33, 319);
            label3.Name = "label3";
            label3.Size = new Size(77, 15);
            label3.TabIndex = 17;
            label3.Text = "Observações:";
            // 
            // txtObservacoes
            // 
            txtObservacoes.Location = new Point(33, 337);
            txtObservacoes.Multiline = true;
            txtObservacoes.Name = "txtObservacoes";
            txtObservacoes.Size = new Size(485, 23);
            txtObservacoes.TabIndex = 18;
            // 
            // btnSalvar
            // 
            btnSalvar.Location = new Point(330, 406);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(92, 25);
            btnSalvar.TabIndex = 19;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = true;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(465, 406);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(92, 25);
            btnCancelar.TabIndex = 20;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // frmProduto
            // 
            AcceptButton = btnSalvar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancelar;
            ClientSize = new Size(569, 456);
            Controls.Add(btnCancelar);
            Controls.Add(btnSalvar);
            Controls.Add(txtObservacoes);
            Controls.Add(label3);
            Controls.Add(numEstoqueInicial);
            Controls.Add(numEstoqueMinimo);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtPreco);
            Controls.Add(lblPreco);
            Controls.Add(cboFornecedor);
            Controls.Add(lblFornecedor);
            Controls.Add(txtDescricao);
            Controls.Add(lblDescricao);
            Controls.Add(cboUnidade);
            Controls.Add(cboCategoria);
            Controls.Add(lblUnidade);
            Controls.Add(lblCategoria);
            Controls.Add(txtCodigo);
            Controls.Add(lblCodigo);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmProduto";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Novo Produto";
            Load += frmProduto_Load;
            ((System.ComponentModel.ISupportInitialize)numEstoqueMinimo).EndInit();
            ((System.ComponentModel.ISupportInitialize)numEstoqueInicial).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCodigo;
        private TextBox txtCodigo;
        private Label lblCategoria;
        private Label lblUnidade;
        private ComboBox cboCategoria;
        private ComboBox cboUnidade;
        private Label lblDescricao;
        private TextBox txtDescricao;
        private Label lblFornecedor;
        private ComboBox cboFornecedor;
        private Label lblPreco;
        private TextBox txtPreco;
        private Label label1;
        private Label label2;
        private NumericUpDown numEstoqueMinimo;
        private NumericUpDown numEstoqueInicial;
        private Label label3;
        private TextBox txtObservacoes;
        private Button btnSalvar;
        private Button btnCancelar;
    }
}