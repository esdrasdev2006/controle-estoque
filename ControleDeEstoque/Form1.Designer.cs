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
            statusStrip1 = new StatusStrip();
            btnNovo = new Button();
            btnEntrada = new Button();
            SuspendLayout();
            // 
            // statusStrip1
            // 
            statusStrip1.Location = new Point(0, 757);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1192, 22);
            statusStrip1.TabIndex = 0;
            statusStrip1.Text = "statusStrip1";
            // 
            // btnNovo
            // 
            btnNovo.Location = new Point(12, 703);
            btnNovo.Name = "btnNovo";
            btnNovo.Size = new Size(174, 30);
            btnNovo.TabIndex = 1;
            btnNovo.Text = "Novo Produto";
            btnNovo.UseVisualStyleBackColor = true;
            btnNovo.Click += btnNovo_Click;
            // 
            // btnEntrada
            // 
            btnEntrada.Location = new Point(900, 703);
            btnEntrada.Name = "btnEntrada";
            btnEntrada.Size = new Size(162, 30);
            btnEntrada.TabIndex = 2;
            btnEntrada.Text = "Registrar Entrada";
            btnEntrada.UseVisualStyleBackColor = true;
            btnEntrada.Click += btnEntrada_Click;
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Window;
            ClientSize = new Size(1192, 779);
            Controls.Add(btnEntrada);
            Controls.Add(btnNovo);
            Controls.Add(statusStrip1);
            Name = "frmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Controle Estoque - Distribuidora de Cimento";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private StatusStrip statusStrip1;
        private Button btnNovo;
        private Button btnEntrada;
    }
}
