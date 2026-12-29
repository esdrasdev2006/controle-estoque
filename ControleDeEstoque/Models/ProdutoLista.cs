using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControleDeEstoque.Models
{
    public class ProdutoLista
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Produto { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public string Unidade { get; set; } = string.Empty;
        public int Saldo { get; set; }
        public int EstoqueMin { get; set; }
        public decimal Preco { get; set; }

        // Calculada: não existe coluna no banco
        public string Situacao =>
            Saldo <= 0 ? "Sem estoque" :
            Saldo < EstoqueMin ? "Abaixo do mínimo" : "Normal";
    }
}
