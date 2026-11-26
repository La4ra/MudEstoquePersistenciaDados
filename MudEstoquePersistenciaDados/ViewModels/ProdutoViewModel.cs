using System.ComponentModel.DataAnnotations;
using MudEstoquePersistenciaDados.Models;

namespace MudEstoquePersistenciaDados.ViewModels
{
    // Dados do formulário de produto: o que a tela edita e como valida
    public class ProdutoViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Informe o nome.")]
        [MaxLength(100, ErrorMessage = "Use no máximo 100 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [MaxLength(500, ErrorMessage = "Use no máximo 500 caracteres.")]
        public string? Descricao { get; set; }

        [MaxLength(50, ErrorMessage = "Use no máximo 50 caracteres.")]
        public string? CodigoBarras { get; set; }

        [Range(0.01, (double)decimal.MaxValue, ErrorMessage = "O preço unitário deve ser maior que zero.")]
        public decimal PrecoUnitario { get; set; }

        // N:1 com Categoria: FK + navegação para suporte em UI
        [Range(1, int.MaxValue, ErrorMessage = "Selecione uma categoria.")]
        public int CategoriaId { get; set; }
        public Categoria? Categoria { get; set; }

        // N:1 com Fornecedor: FK + navegação para suporte em UI
        [Range(1, int.MaxValue, ErrorMessage = "Selecione um fornecedor.")]
        public int FornecedorId { get; set; }
        public Fornecedor? Fornecedor { get; set; }

        public bool Ativo { get; set; } = true;

        public DateTime DataCadastro { get; set; } = DateTime.Now;

        // Id 0 = inclusão; outro valor = edição
        public bool EmEdicao => Id != 0;

        // Copia os dados da entidade para o formulário (edição)
        // Vai do Banco de Dados para a tela (Processo de Edição do Registro)
        public static ProdutoViewModel DaEntidade(Produto produto)
        {
            ArgumentNullException.ThrowIfNull(produto);

            return new ProdutoViewModel
            {
                Id = produto.Id,
                Nome = produto.Nome,
                Descricao = produto.Descricao,
                CodigoBarras = produto.CodigoBarras,
                PrecoUnitario = produto.PrecoUnitario,
                CategoriaId = produto.CategoriaId,
                Categoria = produto.Categoria,
                FornecedorId = produto.FornecedorId,
                Fornecedor = produto.Fornecedor,
                Ativo = produto.Ativo,
                DataCadastro = produto.DataCadastro
            };
        }

        // Vai da Tela para o Banco para salvar o que acabou de ser preenchido
        // Monta a entidade que vai para o serviço
        public Produto ParaEntidade()
        {
            return new Produto
            {
                Id = Id,
                Nome = Nome.Trim(),
                Descricao = TextoOuNulo(Descricao),
                CodigoBarras = TextoOuNulo(CodigoBarras),
                PrecoUnitario = PrecoUnitario,
                CategoriaId = CategoriaId,
                FornecedorId = FornecedorId,
                Ativo = Ativo,
                DataCadastro = DataCadastro
            };
        }

        // Texto em branco vira null: o banco guarda NULL, não ""
        private static string? TextoOuNulo(string? texto)
        {
            return string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();
        }
    }
}
