using System.Linq.Expressions;
using BlazorAssemblyExample.Domain.Entities;

namespace BlazorAssemblyExample.Domain.Interfaces;

/// <summary>
/// Contrato genérico de repositório seguindo o padrão Repository.
/// </summary>
public interface IRepository<TEntity> where TEntity : BaseEntity
{
  Task<TEntity?> ObterPorIdAsync(Guid id, CancellationToken ct = default);
  Task<IEnumerable<TEntity>> ObterTodosAsync(CancellationToken ct = default);
  Task<IEnumerable<TEntity>> BuscarAsync(Expression<Func<TEntity, bool>> predicado, CancellationToken ct = default);
  Task AdicionarAsync(TEntity entity, CancellationToken ct = default);
  void Atualizar(TEntity entity);
  void Remover(TEntity entity);
}
