using BlazorAssemblyExample.Domain.Entities;
using BlazorAssemblyExample.Domain.Interfaces;
using BlazorAssemblyExample.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BlazorAssemblyExample.Infrastructure.Repositories;

public class CategoriaRepository : BaseRepository<Categoria>, ICategoriaRepository
{
  public CategoriaRepository(AppDbContext context) : base(context) { }

  public async Task<bool> ExisteNomeAsync(string nome, Guid? ignorarId = null, CancellationToken ct = default)
  {
    var query = _dbSet.Where(c => c.Nome.ToLower() == nome.ToLower().Trim());
    if (ignorarId.HasValue)
      query = query.Where(c => c.Id != ignorarId.Value);
    return await query.AnyAsync(ct);
  }

  public async Task<Categoria?> ObterComProdutosAsync(Guid id, CancellationToken ct = default) =>
      await _dbSet.Include(c => c.Produtos)
                  .FirstOrDefaultAsync(c => c.Id == id, ct);
}
