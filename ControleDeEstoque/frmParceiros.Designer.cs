namespace ControleDeEstoque
{
    partial class frmParceiros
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
            dgvParceiros = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colNome = new DataGridViewTextBoxColumn();
            colDocumento = new DataGridViewTextBoxColumn();
            colTelefone = new DataGridViewTextBoxColumn();
            grpDados = new GroupBox();
            txtTelefone = new TextBox();
            lblTelefone = new Label();
            txtDocumento = new TextBox();
            lblDocumento = new Label();
            txtNome = new TextBox();
            lblNome = new Label();
            btnNovo = new Button();
            btnSalvar = new Button();
            btnInativar = new Button();
            btnFechar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvParceiros).BeginInit();
            grpDados.SuspendLayout();
            SuspendLayout();
            // 
            // dgvParceiros
            // 
            dgvParceiros.AllowUserToAddRows = false;
            dgvParceiros.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvParceiros.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvParceiros.Columns.AddRange(new DataGridViewColumn[] { colId, colNome, colDocumento, colTelefone });
            dgvParceiros.Location = new Point(12, 12);
            dgvParceiros.MultiSelect = false;
            dgvParceiros.Name = "dgvParceiros";
            dgvParceiros.ReadOnly = true;
            dgvParceiros.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvParceiros.Size = new Size(342, 388);
            dgvParceiros.TabIndex = 0;
            // 
            // colId
            // 
            colId.DataPropertyName = "Id";
            colId.HeaderText = "Id";
            colId.Name = "colId";
            colId.ReadOnly = true;
            colId.Visible = false;
            // 
            // colNome
            // 
            colNome.DataPropertyName = "Nome";
            colNome.HeaderText = "Nome";
            colNome.Name = "colNome";
            colNome.ReadOnly = true;
            // 
            // colDocumento
            // 
            colDocumento.DataPropertyName = "Documento";
            colDocumento.HeaderText = "Documento";
            colDocumento.Name = "colDocumento";
            colDocumento.ReadOnly = true;
            // 
            // colTelefone
            // 
            colTelefone.DataPropertyName = "Telefone";
            colTelefone.HeaderText = "Telefone";
            colTelefone.Name = "colTelefone";
            colTelefone.ReadOnly = true;
            // 
            // grpDados
            // 
            grpDados.Controls.Add(txtTelefone);
            grpDados.Controls.Add(lblTelefone);
            grpDados.Controls.Add(txtDocumento);
            grpDados.Controls.Add(lblDocumento);
            grpDados.Controls.Add(txtNome);
            grpDados.Controls.Add(lblNome);
            grpDados.Location = new Point(360, 12);
            grpDados.Name = "grpDados";
            grpDados.Size = new Size(292, 104);
            grpDados.TabIndex = 1;
            grpDados.TabStop = false;
            grpDados.Text = "Dados";
            // 
            // txtTelefone
            // 
            txtTelefone.Location = new Point(86, 73);
            txtTelefone.MaxLength = 20;
            txtTelefone.Name = "txtTelefone";
            txtTelefone.Size = new Size(100, 23);
            txtTelefone.TabIndex = 5;
            // 
            // lblTelefone
            // 
            lblTelefone.AutoSize = true;
            lblTelefone.Location = new Point(7, 76);
            lblTelefone.Name = "lblTelefone";
            lblTelefone.Size = new Size(54, 15);
            lblTelefone.TabIndex = 4;
            lblTelefone.Text = "Telefone:";
            // 
            // txtDocumento
            // 
            txtDocumento.Location = new Point(86, 44);
            txtDocumento.MaxLength = 18;
            txtDocumento.Name = "txtDocumento";
            txtDocumento.Size = new Size(100, 23);
            txtDocumento.TabIndex = 3;
            // 
            // lblDocumento
            // 
            lblDocumento.AutoSize = true;
            lblDocumento.Location = new Point(7, 47);
            lblDocumento.Name = "lblDocumento";
            lblDocumento.Size = new Size(73, 15);
            lblDocumento.TabIndex = 2;
            lblDocumento.Text = "Documento:";
            // 
            // txtNome
            // 
            txtNome.Location = new Point(86, 10);
            txtNome.MaxLength = 100;
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(100, 23);
            txtNome.TabIndex = 1;
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Location = new Point(7, 18);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(43, 15);
            lblNome.TabIndex = 0;
            lblNome.Text = "Nome:";
            // 
            // btnNovo
            // 
            btnNovo.Location = new Point(12, 426);
            btnNovo.Name = "btnNovo";
            btnNovo.Size = new Size(90, 25);
            btnNovo.TabIndex = 2;
            btnNovo.Text = "Novo";
            btnNovo.UseVisualStyleBackColor = true;
            // 
            // btnSalvar
            // 
            btnSalvar.Location = new Point(466, 426);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(90, 25);
            btnSalvar.TabIndex = 3;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = true;
            // 
            // btnInativar
            // 
            btnInativar.Location = new Point(108, 426);
            btnInativar.Name = "btnInativar";
            btnInativar.Size = new Size(90, 25);
            btnInativar.TabIndex = 4;
            btnInativar.Text = "Inativar";
            btnInativar.UseVisualStyleBackColor = true;
            // 
            // btnFechar
            // 
            btnFechar.Location = new Point(562, 426);
            btnFechar.Name = "btnFechar";
            btnFechar.Size = new Size(90, 25);
            btnFechar.TabIndex = 5;
            btnFechar.Text = "Fechar";
            btnFechar.UseVisualStyleBackColor = true;
            // 
            // frmParceiros
            // 
            AcceptButton = btnSalvar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnFechar;
            ClientSize = new Size(664, 461);
            Controls.Add(btnFechar);
            Controls.Add(btnInativar);
            Controls.Add(btnSalvar);
            Controls.Add(btnNovo);
            Controls.Add(grpDados);
            Controls.Add(dgvParceiros);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmParceiros";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Cadastro";
            ((System.ComponentModel.ISupportInitialize)dgvParceiros).EndInit();
            grpDados.ResumeLayout(false);
            grpDados.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvParceiros;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colNome;
        private DataGridViewTextBoxColumn colDocumento;
        private DataGridViewTextBoxColumn colTelefone;
        private GroupBox grpDados;
        private TextBox txtNome;
        private Label lblNome;
        private TextBox txtDocumento;
        private Label lblDocumento;
        private TextBox txtTelefone;
        private Label lblTelefone;
        private Button btnNovo;
        private Button btnSalvar;
        private Button btnInativar;
        private Button btnFechar;
    }
}