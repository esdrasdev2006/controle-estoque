using ControleDeEstoque.Data;
using ControleDeEstoque.Models;

namespace ControleDeEstoque
{
    public partial class frmPrincipal : Form
    {
        private readonly Font _negrito;
        public frmPrincipal()
        {
            InitializeComponent();
            _negrito = new Font("Segoe UI", 9f, FontStyle.Bold);
        }

        private void frmPrincipal_Load(object sender, EventArgs e)
        {
            cboCategoria.Items.AddRange(new object[]
               { "(Todas)", "Cimento", "Argamassa", "Rejunte", "Cal", "Agregados", "Aditivos", "Ferragens" });
            cboSituacao.Items.AddRange(new object[]
                { "(Todas)", "Normal", "Abaixo do mínimo", "Sem estoque" });
            cboCategoria.SelectedIndex = 0;
            cboSituacao.SelectedIndex = 0;

            lblData.Text = DateTime.Now.ToString("dd/MM/yyyy");

            CarregarGrade();
        }
        private readonly ProdutoRepository _produtos = new ProdutoRepository();
        private List<ProdutoLista> _lista = new List<ProdutoLista>();

        private void CarregarGrade()
        {
            try
            {
                _lista = _produtos.ListarParaGrade();
                dgvProdutos.AutoGenerateColumns = false;
                dgvProdutos.DataSource = _lista;
                AtualizarResumo();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Não foi possível carregar os produtos.\n\n" + ex.Message,
                                "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AtualizarResumo()
        {
            int total = _lista.Count;
            int abaixo = _lista.Count(p => p.Situacao == "Abaixo do mínimo");
            int sem = _lista.Count(p => p.Situacao == "Sem estoque");
            lblResumo.Text = $"{total} produtos cadastrados  |  {abaixo} abaixo do mínimo  |  {sem} sem estoque";
        }
        private void dgvProdutos_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || dgvProdutos.Columns[e.ColumnIndex].Name != "colSituacao") return;

            e.CellStyle.Font = _negrito;

            // Na linha selecionada, o texto continua branco (cor padrão da seleção)
            if (dgvProdutos.Rows[e.RowIndex].Selected) return;

            switch (e.Value?.ToString())
            {
                case "Normal":
                    e.CellStyle.ForeColor = Color.FromArgb(46, 125, 50);
                    break;
                case "Abaixo do mínimo":
                    e.CellStyle.ForeColor = Color.FromArgb(230, 81, 0);
                    break;
                case "Sem estoque":
                    e.CellStyle.ForeColor = Color.FromArgb(198, 40, 40);
                    break;
            }
        }

        private void btnNovoproduto_Click(object sender, EventArgs e)
        {
            using var tela = new frmProduto();
            tela.ShowDialog(this);
            CarregarGrade();
        }

        private void btnRegistrarEntrada_Click(object sender, EventArgs e)
        {
            using var tela = new frmMovimentacao();
            tela.ShowDialog(this);
            CarregarGrade();
        }
    }
}
