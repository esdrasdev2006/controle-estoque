using Microsoft.Data.SqlClient;
using ControleDeEstoque.Models;

namespace ControleDeEstoque.Data
{
    public class OpcoesRepository
    {
        public List<ItemCombo> Categorias() => Buscar("SELECT Id, Nome FROM Categorias ORDER BY Nome");
        public List<ItemCombo> Unidades() => Buscar("SELECT Id, Sigla + N' - ' + Nome FROM Unidades ORDER BY Id");
        public List<ItemCombo> Fornecedores() => Buscar("SELECT Id, Nome FROM Fornecedores WHERE Ativo = 1 ORDER BY Nome");

        private List<ItemCombo> Buscar(string sql)
        {
            var itens = new List<ItemCombo>();

            using var conexao = new SqlConnection(Conexao.Texto);
            using var comando = new SqlCommand(sql, conexao);
            conexao.Open();
            using var leitor = comando.ExecuteReader();

            while (leitor.Read())
            {
                itens.Add(new ItemCombo
                {
                    Id = leitor.GetInt32(0),
                    Nome = leitor.GetString(1)
                });
            }
            return itens;
        }
    }
}