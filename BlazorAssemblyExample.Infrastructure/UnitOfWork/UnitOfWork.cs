using BlazorAssemblyExample.Domain.Interfaces;
using BlazorAssemblyExample.Infrastructure.Data;
using BlazorAssemblyExample.Infrastructure.Repositories;

namespace BlazorAssemblyExample.Infrastructure.UnitOfWork;

/// <summary>
/// Implementação do Unit of Work coordenando repositórios e transação.
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private ICategoriaRepository? _categorias;
    private IProdutoRepository? _produtos;

    public UnitOfWork(AppDbContext context) => _context = context;

    public ICategoriaRepository Categorias => _categorias ??= new CategoriaRepository(_context);

    public IProdutoRepository Produtos => _produtos ??= new ProdutoRepository(_context);

    public async Task<int> CommitAsync(CancellationToken ct = default) => await _context.SaveChangesAsync(ct);

    public void Dispose() => _context.Dispose();
}
