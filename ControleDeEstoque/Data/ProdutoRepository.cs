using Microsoft.Data.SqlClient;
using ControleDeEstoque.Models;

namespace ControleDeEstoque.Data
{
    public class ProdutoRepository
    {
        public List<ProdutoLista> ListarParaGrade()
        {
            var lista = new List<ProdutoLista>();

            const string sql = @"
                SELECT p.Id, p.Codigo, p.Descricao, c.Nome AS Categoria, u.Sigla AS Unidade,
                       p.SaldoAtual, p.EstoqueMinimo, p.PrecoUnitario
                FROM Produtos p
                JOIN Categorias c ON c.Id = p.CategoriaId
                JOIN Unidades   u ON u.Id = p.UnidadeId
                WHERE p.Ativo = 1
                ORDER BY p.Id;";

            using var conexao = new SqlConnection(Conexao.Texto);
            using var comando = new SqlCommand(sql, conexao);
            conexao.Open();
            using var leitor = comando.ExecuteReader();

            while (leitor.Read())
            {
                lista.Add(new ProdutoLista
                {
                    Id = leitor.GetInt32(0),
                    Codigo = leitor.GetString(1),
                    Produto = leitor.GetString(2),
                    Categoria = leitor.GetString(3),
                    Unidade = leitor.GetString(4),
                    Saldo = leitor.GetInt32(5),
                    EstoqueMin = leitor.GetInt32(6),
                    Preco = leitor.GetDecimal(7)
                });
            }
            return lista;
        }
    }
}