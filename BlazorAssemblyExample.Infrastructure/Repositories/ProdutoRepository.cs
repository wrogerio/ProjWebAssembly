using BlazorAssemblyExample.Domain.Entities;
using BlazorAssemblyExample.Domain.Interfaces;
using BlazorAssemblyExample.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BlazorAssemblyExample.Infrastructure.Repositories;

public class ProdutoRepository : BaseRepository<Produto>, IProdutoRepository
{
  public ProdutoRepository(AppDbContext context) : base(context) { }

  public async Task<IEnumerable<Produto>> ObterPorCategoriaAsync(Guid categoriaId, CancellationToken ct = default) =>
      await _dbSet.AsNoTracking()
                  .Include(p => p.Categoria)
                  .Where(p => p.CategoriaId == categoriaId)
                  .ToListAsync(ct);

  public async Task<IEnumerable<Produto>> ObterComCategoriaAsync(CancellationToken ct = default) =>
      await _dbSet.AsNoTracking()
                  .Include(p => p.Categoria)
                  .ToListAsync(ct);

  public async Task<Produto?> ObterComCategoriaAsync(Guid id, CancellationToken ct = default) =>
      await _dbSet.Include(p => p.Categoria)
                  .FirstOrDefaultAsync(p => p.Id == id, ct);
}
