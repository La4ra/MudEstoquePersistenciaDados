using System.ComponentModel.DataAnnotations;
using MudEstoquePersistenciaDados.Models;

namespace MudEstoquePersistenciaDados.ViewModels
{
    // Dados do formulário de categoria: o que a tela edita e como valida
    public class CategoriaViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Informe o nome.")]
        [MaxLength(100, ErrorMessage = "Use no máximo 100 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [MaxLength(500, ErrorMessage = "Use no máximo 500 caracteres.")]
        public string? Descricao { get; set; }

        public bool Ativo { get; set; } = true;

        // Id 0 = inclusão; outro valor = edição
        public bool EmEdicao => Id != 0;

        // Copia os dados da entidade para o formulário (edição)
        // Vai do Banco de Dados para a tela (Processo de Edição do Registro)
        public static CategoriaViewModel DaEntidade(Categoria categoria)
        {
            ArgumentNullException.ThrowIfNull(categoria);

            return new CategoriaViewModel
            {
                Id = categoria.Id,
                Nome = categoria.Nome,
                Descricao = categoria.Descricao,
                Ativo = categoria.Ativo
            };
        }

        // Vai da Tela para o Banco para salvar o que acabou de ser preenchido
        // Monta a entidade que vai para o serviço
        public Categoria ParaEntidade()
        {
            return new Categoria
            {
                Id = Id,
                Nome = Nome.Trim(),
                Descricao = TextoOuNulo(Descricao),
                Ativo = Ativo
            };
        }

        // Texto em branco vira null: o banco guarda NULL, não ""
        private static string? TextoOuNulo(string? texto)
        {
            return string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();
        }
    }
}
