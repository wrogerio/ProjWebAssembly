using BlazorAssemblyExample.Domain.Entities;

namespace BlazorAssemblyExample.Domain.Interfaces;

/// <summary>
/// Repositório específico de Categoria.
/// </summary>
public interface ICategoriaRepository : IRepository<Categoria>
{
  Task<bool> ExisteNomeAsync(string nome, Guid? ignorarId = null, CancellationToken ct = default);
  Task<Categoria?> ObterComProdutosAsync(Guid id, CancellationToken ct = default);
}
