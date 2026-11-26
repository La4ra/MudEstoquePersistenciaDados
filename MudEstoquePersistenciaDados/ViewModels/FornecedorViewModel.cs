using System.ComponentModel.DataAnnotations;
using MudEstoquePersistenciaDados.Models;

namespace MudEstoquePersistenciaDados.ViewModels
{
    // Dados do formulário de fornecedor: o que a tela edita e como valida
    public class FornecedorViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Informe a razão social.")]
        [MaxLength(200, ErrorMessage = "Use no máximo 200 caracteres.")]
        public string RazaoSocial { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe o CNPJ.")]
        [MaxLength(18, ErrorMessage = "O CNPJ deve ter no máximo 18 caracteres.")]
        public string CNPJ { get; set; } = string.Empty;

        // RegularExpression aceita vazio (o campo é opcional); [EmailAddress] rejeitaria ""
        [MaxLength(200, ErrorMessage = "Use no máximo 200 caracteres.")]
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Informe um e-mail válido.")]
        public string? Email { get; set; }

        [MaxLength(20, ErrorMessage = "Use no máximo 20 caracteres.")]
        public string? Telefone { get; set; }

        [MaxLength(300, ErrorMessage = "Use no máximo 300 caracteres.")]
        public string? Endereco { get; set; }

        public bool Ativo { get; set; } = true;

        // Id 0 = inclusão; outro valor = edição
        public bool EmEdicao => Id != 0;

        // Banco -> tela (edição)
        // Copia os dados da entidade para o formulário (edição)
        // Vai do Banco de Dados para a tela (Processo de Edição do Registro)
        public static FornecedorViewModel DaEntidade(Fornecedor fornecedor)
        {
            ArgumentNullException.ThrowIfNull(fornecedor);

            return new FornecedorViewModel
            {
                Id = fornecedor.Id,
                RazaoSocial = fornecedor.RazaoSocial,
                CNPJ = fornecedor.CNPJ,
                Email = fornecedor.Email,
                Telefone = fornecedor.Telefone,
                Endereco = fornecedor.Endereco,
                Ativo = fornecedor.Ativo
            };
        }

        // Vai da Tela para o Banco para salvar o que acabou de ser preenchido
        // Monta a entidade que vai para o serviço
        public Fornecedor ParaEntidade()
        {
            return new Fornecedor
            {
                Id = Id,
                RazaoSocial = RazaoSocial.Trim(),
                CNPJ = CNPJ.Trim(),
                Email = TextoOuNulo(Email)!,
                Telefone = TextoOuNulo(Telefone)!,
                Endereco = TextoOuNulo(Endereco)!,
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
