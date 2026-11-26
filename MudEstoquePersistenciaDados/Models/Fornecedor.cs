using System.ComponentModel.DataAnnotations;

namespace MudEstoquePersistenciaDados.Models
{
    public class Fornecedor
    {

        [Key]
        public int Id { get; set; }
        [Required,MaxLength(200)]
        public string RazaoSocial { get; set; }
        [Required, MaxLength(18)]
        public string CNPJ { get; set; }
        [MaxLength(200), EmailAddress]
        public string Email { get; set; }
        [MaxLength(20)]
        public string Telefone { get; set; }
        [MaxLength(300)]
        public string Endereco {  get; set; }
        public bool Ativo {  get; set; }
        public ICollection<Produto> Produtos
        { get; set; } = [];
    }
}
