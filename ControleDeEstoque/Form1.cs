namespace ControleDeEstoque
{
    public partial class frmPrincipal : Form
    {
        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            frmProduto TelaProdutos = new frmProduto();

            TelaProdutos.Show();
        }

        private void btnEntrada_Click(object sender, EventArgs e)
        {
            frmMovimentacao TelaEntrada = new frmMovimentacao();

            TelaEntrada.Show();
        }
    }
}
