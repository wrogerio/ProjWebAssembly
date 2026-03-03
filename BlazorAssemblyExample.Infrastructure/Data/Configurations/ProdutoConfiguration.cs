using BlazorAssemblyExample.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BlazorAssemblyExample.Infrastructure.Data.Configurations;

public class ProdutoConfiguration : IEntityTypeConfiguration<Produto>
{
  public void Configure(EntityTypeBuilder<Produto> builder)
  {
    builder.ToTable("Produtos");
    builder.HasKey(p => p.Id);
    builder.Property(p => p.Nome).IsRequired().HasMaxLength(150);
    builder.Property(p => p.Descricao).HasMaxLength(1000);
    builder.Property(p => p.Preco).IsRequired().HasColumnType("decimal(18,2)");
    builder.Property(p => p.QuantidadeEmEstoque).IsRequired();
    builder.Property(p => p.Ativo).IsRequired();
    builder.Property(p => p.CriadoEm).IsRequired();
    builder.Property(p => p.CategoriaId).IsRequired();
  }
}
