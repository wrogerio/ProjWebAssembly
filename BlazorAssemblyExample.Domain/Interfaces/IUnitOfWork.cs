namespace BlazorAssemblyExample.Domain.Interfaces;

/// <summary>
/// Contrato Unit of Work para coordenar transações.
/// </summary>
public interface IUnitOfWork : IDisposable
{
  ICategoriaRepository Categorias { get; }
  IProdutoRepository Produtos { get; }
  Task<int> CommitAsync(CancellationToken ct = default);
}
