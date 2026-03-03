using BlazorAssemblyExample.Domain.Entities;

namespace BlazorAssemblyExample.Domain.Interfaces;

/// <summary>
/// Repositório específico de Produto.
/// </summary>
public interface IProdutoRepository : IRepository<Produto>
{
  Task<IEnumerable<Produto>> ObterPorCategoriaAsync(Guid categoriaId, CancellationToken ct = default);
  Task<IEnumerable<Produto>> ObterComCategoriaAsync(CancellationToken ct = default);
  Task<Produto?> ObterComCategoriaAsync(Guid id, CancellationToken ct = default);
}
