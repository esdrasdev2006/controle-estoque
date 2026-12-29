namespace ControleDeEstoque
{
    partial class frmMovimentacao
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
            grpTipo = new GroupBox();
            radSaida = new RadioButton();
            radEntrada = new RadioButton();
            label1 = new Label();
            cboProduto = new ComboBox();
            cboParceiro = new ComboBox();
            lblParceiro = new Label();
            label3 = new Label();
            numQuantidade = new NumericUpDown();
            label4 = new Label();
            dtpData = new DateTimePicker();
            label5 = new Label();
            txtNota = new TextBox();
            txtObservacoes = new TextBox();
            label6 = new Label();
            btnConfirmar = new Button();
            btnCancelar = new Button();
            grpTipo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numQuantidade).BeginInit();
            SuspendLayout();
            // 
            // grpTipo
            // 
            grpTipo.Controls.Add(radSaida);
            grpTipo.Controls.Add(radEntrada);
            grpTipo.Location = new Point(12, 12);
            grpTipo.Name = "grpTipo";
            grpTipo.Size = new Size(516, 55);
            grpTipo.TabIndex = 0;
            grpTipo.TabStop = false;
            grpTipo.Text = "Tipo de Movimentação";
            // 
            // radSaida
            // 
            radSaida.AutoSize = true;
            radSaida.Location = new Point(288, 30);
            radSaida.Name = "radSaida";
            radSaida.Size = new Size(161, 19);
            radSaida.TabIndex = 1;
            radSaida.Text = "Saída (Venda / Expedição)";
            radSaida.UseVisualStyleBackColor = true;
            // 
            // radEntrada
            // 
            radEntrada.AutoSize = true;
            radEntrada.Checked = true;
            radEntrada.Location = new Point(6, 30);
            radEntrada.Name = "radEntrada";
            radEntrada.Size = new Size(146, 19);
            radEntrada.TabIndex = 0;
            radEntrada.TabStop = true;
            radEntrada.Text = "Entrada (Recebimento)";
            radEntrada.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 85);
            label1.Name = "label1";
            label1.Size = new Size(56, 15);
            label1.TabIndex = 1;
            label1.Text = "Produto: ";
            // 
            // cboProduto
            // 
            cboProduto.FormattingEnabled = true;
            cboProduto.Location = new Point(12, 103);
            cboProduto.Name = "cboProduto";
            cboProduto.Size = new Size(516, 23);
            cboProduto.TabIndex = 2;
            // 
            // cboParceiro
            // 
            cboParceiro.FormattingEnabled = true;
            cboParceiro.Location = new Point(12, 235);
            cboParceiro.Name = "cboParceiro";
            cboParceiro.Size = new Size(443, 23);
            cboParceiro.TabIndex = 4;
            // 
            // lblParceiro
            // 
            lblParceiro.AutoSize = true;
            lblParceiro.Location = new Point(12, 217);
            lblParceiro.Name = "lblParceiro";
            lblParceiro.Size = new Size(70, 15);
            lblParceiro.TabIndex = 3;
            lblParceiro.Text = "Fornecedor:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(13, 152);
            label3.Name = "label3";
            label3.Size = new Size(72, 15);
            label3.TabIndex = 5;
            label3.Text = "Quantidade:";
            // 
            // numQuantidade
            // 
            numQuantidade.Location = new Point(12, 170);
            numQuantidade.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numQuantidade.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numQuantidade.Name = "numQuantidade";
            numQuantidade.Size = new Size(152, 23);
            numQuantidade.TabIndex = 6;
            numQuantidade.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(201, 152);
            label4.Name = "label4";
            label4.Size = new Size(37, 15);
            label4.TabIndex = 7;
            label4.Text = "Data: ";
            // 
            // dtpData
            // 
            dtpData.Format = DateTimePickerFormat.Short;
            dtpData.Location = new Point(201, 170);
            dtpData.Name = "dtpData";
            dtpData.Size = new Size(129, 23);
            dtpData.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(370, 152);
            label5.Name = "label5";
            label5.Size = new Size(85, 15);
            label5.TabIndex = 9;
            label5.Text = "Nº Nota Fiscal:";
            // 
            // txtNota
            // 
            txtNota.Location = new Point(377, 169);
            txtNota.Name = "txtNota";
            txtNota.Size = new Size(151, 23);
            txtNota.TabIndex = 10;
            // 
            // txtObservacoes
            // 
            txtObservacoes.Location = new Point(13, 310);
            txtObservacoes.Name = "txtObservacoes";
            txtObservacoes.Size = new Size(485, 23);
            txtObservacoes.TabIndex = 20;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 292);
            label6.Name = "label6";
            label6.Size = new Size(77, 15);
            label6.TabIndex = 19;
            label6.Text = "Observações:";
            // 
            // btnConfirmar
            // 
            btnConfirmar.Location = new Point(252, 409);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(118, 23);
            btnConfirmar.TabIndex = 21;
            btnConfirmar.Text = "Confirmar";
            btnConfirmar.UseVisualStyleBackColor = true;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(410, 409);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(118, 23);
            btnCancelar.TabIndex = 22;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // frmMovimentacao
            // 
            AcceptButton = btnConfirmar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancelar;
            ClientSize = new Size(540, 454);
            Controls.Add(btnCancelar);
            Controls.Add(btnConfirmar);
            Controls.Add(txtObservacoes);
            Controls.Add(label6);
            Controls.Add(txtNota);
            Controls.Add(label5);
            Controls.Add(dtpData);
            Controls.Add(label4);
            Controls.Add(numQuantidade);
            Controls.Add(label3);
            Controls.Add(cboParceiro);
            Controls.Add(lblParceiro);
            Controls.Add(cboProduto);
            Controls.Add(label1);
            Controls.Add(grpTipo);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmMovimentacao";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Registrar Movimentação";
            grpTipo.ResumeLayout(false);
            grpTipo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numQuantidade).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpTipo;
        private RadioButton radSaida;
        private RadioButton radEntrada;
        private Label label1;
        private ComboBox cboProduto;
        private ComboBox cboParceiro;
        private Label lblParceiro;
        private Label label3;
        private NumericUpDown numQuantidade;
        private Label label4;
        private DateTimePicker dtpData;
        private Label label5;
        private TextBox txtNota;
        private TextBox txtObservacoes;
        private Label label6;
        private Button btnConfirmar;
        private Button btnCancelar;
    }
}