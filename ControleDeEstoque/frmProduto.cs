using ControleDeEstoque.Data;
using ControleDeEstoque.Models;

namespace ControleDeEstoque
{
    public partial class frmProduto : Form
    {
        private readonly OpcoesRepository _opcoes = new OpcoesRepository();

        public frmProduto()
        {
            InitializeComponent();
        }

        private void frmProduto_Load(object sender, EventArgs e)
        {
            try
            {
                PreencherCombo(cboCategoria, _opcoes.Categorias());
                PreencherCombo(cboUnidade, _opcoes.Unidades());
                PreencherCombo(cboFornecedor, _opcoes.Fornecedores());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Não foi possível carregar as listas.\n\n" + ex.Message,
                                "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void PreencherCombo(ComboBox combo, List<ItemCombo> itens)
        {
            combo.DropDownStyle = ComboBoxStyle.DropDownList;
            combo.DisplayMember = "Nome";   // o que aparece
            combo.ValueMember = "Id";       // o que o programa guarda
            combo.DataSource = itens;
            combo.SelectedIndex = -1;       // começa sem nada escolhido
        }
    }
}