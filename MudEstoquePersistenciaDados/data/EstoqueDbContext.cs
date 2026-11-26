using Microsoft.EntityFrameworkCore;
using MudEstoquePersistenciaDados.Models;

namespace MudEstoquePersistenciaDados.data
{
    public class EstoqueDbContext:DbContext
    {
    public EstoqueDbContext(DbContextOptions<EstoqueDbContext> options) : base(options) { }

    public DbSet<Categoria> Categorias {  get; set; }
    public DbSet<Fornecedor> Fornecedores { get; set; }

    public DbSet<Estoque> Estoques { get; set; }

    public DbSet<Produto> Produtos { get; set; }
    public DbSet<MovimentacaoEstoque> Movimentacoes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Mapeamento de colunas com nomes divergentes no banco de dados existente
            modelBuilder.Entity<Categoria>()
                .Property(c => c.Ativo)
                .HasColumnName("Ativa");

            modelBuilder.Entity<Estoque>()
                .Property(e => e.EstoqueMaximo)
                .HasColumnName("EstoqeuMaximo");

            var produto = modelBuilder.Entity<Produto>();

            // Produto 1:1 Estoque, com cascata (igual ao script)
            produto.HasOne(p => p.Estoque).WithOne(e => e.Produto)
                   .HasForeignKey<Estoque>(e => e.ProdutoId)
                   .OnDelete(DeleteBehavior.Cascade);

            // No banco estas FKs não têm cascata
            produto.HasOne(p => p.Categoria).WithMany(c => c.Produtos)
                   .OnDelete(DeleteBehavior.Restrict);
            produto.HasOne(p => p.Fornecedor).WithMany(f => f.Produtos)
                   .OnDelete(DeleteBehavior.Restrict);
            produto.HasMany(p => p.Movimentacoes).WithOne(m => m.Produto)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
