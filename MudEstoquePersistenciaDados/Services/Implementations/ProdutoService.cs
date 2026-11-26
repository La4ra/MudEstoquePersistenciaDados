using Microsoft.EntityFrameworkCore;
using MudEstoquePersistenciaDados.data;
using MudEstoquePersistenciaDados.Models;
using MudEstoquePersistenciaDados.Services.Interfaces;

namespace MudEstoquePersistenciaDados.Services.Implementations
{
    public class ProdutoService : IProdutoService
    {
        private readonly IDbContextFactory<EstoqueDbContext> _fabrica;

        // Injeção de dependência via IDbContextFactory para garantir contextos curtos e seguros em Blazor Server
        public ProdutoService(IDbContextFactory<EstoqueDbContext> fabrica)
        {
            _fabrica = fabrica;
        }

        public async Task<int> AdicionarAsync(Produto produto)
        {
            await using EstoqueDbContext contexto = await _fabrica.CreateDbContextAsync();

            // Validação de unicidade do Nome
            bool nomeEmUso = await contexto.Produtos.AnyAsync(p => p.Nome == produto.Nome);
            if (nomeEmUso)
            {
                throw new InvalidOperationException($"Desculpe, já existe um produto chamado {produto.Nome}");
            }

            // Validação de unicidade do Código de Barras (quando preenchido)
            if (!string.IsNullOrWhiteSpace(produto.CodigoBarras))
            {
                bool codigoEmUso = await contexto.Produtos.AnyAsync(p => p.CodigoBarras == produto.CodigoBarras);
                if (codigoEmUso)
                {
                    throw new InvalidOperationException($"Já existe um produto com o código de barras {produto.CodigoBarras}");
                }
            }

            // Garante que objetos de navegação desanexados não causem inserções duplicadas no EF Core
            produto.Categoria = null;
            produto.Fornecedor = null;

            contexto.Produtos.Add(produto);
            await contexto.SaveChangesAsync();
            return produto.Id;
        }

        public async Task<bool> AlterarAsync(Produto produto)
        {
            await using EstoqueDbContext contexto = await _fabrica.CreateDbContextAsync();
            Produto? produtoExistente = await contexto.Produtos.FindAsync(produto.Id);
            if (produtoExistente == null)
            {
                return false;
            }

            // Validação de unicidade do Nome (desconsiderando o próprio produto)
            bool nomeEmUso = await contexto.Produtos.AnyAsync(p => p.Nome == produto.Nome && p.Id != produto.Id);
            if (nomeEmUso)
            {
                throw new InvalidOperationException($"Já existe um produto chamado {produto.Nome}");
            }

            // Validação de unicidade do Código de Barras (desconsiderando o próprio produto)
            if (!string.IsNullOrWhiteSpace(produto.CodigoBarras))
            {
                bool codigoEmUso = await contexto.Produtos.AnyAsync(p => p.CodigoBarras == produto.CodigoBarras && p.Id != produto.Id);
                if (codigoEmUso)
                {
                    throw new InvalidOperationException($"Já existe um produto com o código de barras {produto.CodigoBarras}");
                }
            }

            // Atualização dos campos na entidade rastreada
            produtoExistente.Nome = produto.Nome;
            produtoExistente.Descricao = produto.Descricao;
            produtoExistente.CodigoBarras = produto.CodigoBarras;
            produtoExistente.PrecoUnitario = produto.PrecoUnitario;
            produtoExistente.CategoriaId = produto.CategoriaId;
            produtoExistente.FornecedorId = produto.FornecedorId;
            produtoExistente.Ativo = produto.Ativo;

            await contexto.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExcluirAsync(int id)
        {
            await using EstoqueDbContext contexto = await _fabrica.CreateDbContextAsync();
            Produto? produtoExistente = await contexto.Produtos.FindAsync(id);
            if (produtoExistente == null)
            {
                return false;
            }

            // Impede exclusão caso haja histórico de movimentações (relação Restrict no banco)
            bool temMovimentacoes = await contexto.Movimentacoes.AnyAsync(m => m.ProdutoId == id);
            if (temMovimentacoes)
            {
                throw new InvalidOperationException("Desculpe, este produto não pode ser excluído pois possui movimentações de estoque registradas.");
            }

            contexto.Produtos.Remove(produtoExistente);
            await contexto.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Produto>> ListarTodosAsync()
        {
            await using EstoqueDbContext contexto = await _fabrica.CreateDbContextAsync();
            return await contexto.Produtos
                .AsNoTracking()
                .Include(p => p.Categoria)
                .Include(p => p.Fornecedor)
                .Include(p => p.Estoque)
                .OrderBy(p => p.Nome)
                .ToListAsync();
        }

        public async Task<Produto?> ObterPorIdAsync(int id)
        {
            await using EstoqueDbContext contexto = await _fabrica.CreateDbContextAsync();
            return await contexto.Produtos
                .AsNoTracking()
                .Include(p => p.Categoria)
                .Include(p => p.Fornecedor)
                .Include(p => p.Estoque)
                .FirstOrDefaultAsync(p => p.Id == id);
        }
    }
}
