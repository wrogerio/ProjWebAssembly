using BlazorAssemblyExample.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BlazorAssemblyExample.Infrastructure.Data;

/// <summary>
/// Contexto principal do Entity Framework Core.
/// </summary>
public class AppDbContext : DbContext
{
  public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

  public DbSet<Categoria> Categorias => Set<Categoria>();
  public DbSet<Produto> Produtos => Set<Produto>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder);
    modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
  }
}
