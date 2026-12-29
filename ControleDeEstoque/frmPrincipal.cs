using System.Data;

namespace ControleDeEstoque
{
    public partial class frmPrincipal : Form
    {
        private DataTable _tabela;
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

            _tabela = CriarDadosDeTeste();
            dgvProdutos.AutoGenerateColumns = false;
            dgvProdutos.DataSource = _tabela;
            AtualizarResumo();
        }

        private DataTable CriarDadosDeTeste()
        {
            var t = new DataTable();
            t.Columns.Add("Codigo", typeof(string));
            t.Columns.Add("Produto", typeof(string));
            t.Columns.Add("Categoria", typeof(string));
            t.Columns.Add("Unidade", typeof(string));
            t.Columns.Add("Saldo", typeof(int));
            t.Columns.Add("EstoqueMin", typeof(int));
            t.Columns.Add("Preco", typeof(decimal));
            t.Columns.Add("Situacao", typeof(string));

            Adicionar(t, "CIM-001", "Cimento CP II-E-32 50 kg", "Cimento", "SC", 420, 200, 38.90m);
            Adicionar(t, "CIM-002", "Cimento CP III-40 RS 50 kg", "Cimento", "SC", 85, 150, 42.50m);
            Adicionar(t, "CIM-003", "Cimento CP V ARI 50 kg", "Cimento", "SC", 260, 100, 44.90m);
            Adicionar(t, "ARG-001", "Argamassa AC-I 20 kg", "Argamassa", "SC", 130, 80, 17.80m);
            Adicionar(t, "ARG-002", "Argamassa AC-III 20 kg", "Argamassa", "SC", 0, 60, 29.90m);
            Adicionar(t, "REJ-001", "Rejunte cinza 1 kg", "Rejunte", "PCT", 48, 50, 6.50m);
            return t;
        }

        private void Adicionar(DataTable t, string cod, string prod, string cat,
                               string un, int saldo, int min, decimal preco)
        {
            t.Rows.Add(cod, prod, cat, un, saldo, min, preco, CalcularSituacao(saldo, min));
        }

        private string CalcularSituacao(int saldo, int minimo)
        {
            if (saldo <= 0) return "Sem estoque";
            if (saldo < minimo) return "Abaixo do mínimo";
            return "Normal";
        }

        private void AtualizarResumo()
        {
            int total = _tabela.Rows.Count;
            int abaixo = _tabela.Select("Situacao = 'Abaixo do mínimo'").Length;
            int sem = _tabela.Select("Situacao = 'Sem estoque'").Length;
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
            frmProduto Tela = new frmProduto();
            Tela.Show();
        }

        private void btnRegistrarEntrada_Click(object sender, EventArgs e)
        {
            frmMovimentacao Tela = new frmMovimentacao();
            Tela.Show();
        }
    }
}
