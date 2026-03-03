using System.Linq.Expressions;
using BlazorAssemblyExample.Domain.Entities;
using BlazorAssemblyExample.Domain.Interfaces;
using BlazorAssemblyExample.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BlazorAssemblyExample.Infrastructure.Repositories;

/// <summary>
/// Implementação genérica do repositório base usando EF Core.
/// </summary>
public abstract class BaseRepository<TEntity> : IRepository<TEntity> where TEntity : BaseEntity
{
    protected readonly AppDbContext _context;
    protected readonly DbSet<TEntity> _dbSet;

    protected BaseRepository(AppDbContext context)
    {
        _context = context;
        _dbSet = context.Set<TEntity>();
    }

    public virtual async Task<TEntity?> ObterPorIdAsync(Guid id, CancellationToken ct = default) =>
        await _dbSet.FindAsync([id], ct);

    public virtual async Task<IEnumerable<TEntity>> ObterTodosAsync(CancellationToken ct = default) =>
        await _dbSet.AsNoTracking().ToListAsync(ct);

    public virtual async Task<IEnumerable<TEntity>> BuscarAsync(
        Expression<Func<TEntity, bool>> predicado, CancellationToken ct = default) =>
        await _dbSet.AsNoTracking().Where(predicado).ToListAsync(ct);

    public virtual async Task AdicionarAsync(TEntity entity, CancellationToken ct = default) =>
        await _dbSet.AddAsync(entity, ct);

    public virtual void Atualizar(TEntity entity) =>
        _dbSet.Update(entity);

    public virtual void Remover(TEntity entity) =>
        _dbSet.Remove(entity);
}
