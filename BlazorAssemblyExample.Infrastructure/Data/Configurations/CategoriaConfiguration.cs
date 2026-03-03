using BlazorAssemblyExample.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BlazorAssemblyExample.Infrastructure.Data.Configurations;

public class CategoriaConfiguration : IEntityTypeConfiguration<Categoria>
{
  public void Configure(EntityTypeBuilder<Categoria> builder)
  {
    builder.ToTable("Categorias");
    builder.HasKey(c => c.Id);
    builder.Property(c => c.Nome).IsRequired().HasMaxLength(100);
    builder.Property(c => c.Descricao).HasMaxLength(500);
    builder.Property(c => c.Ativo).IsRequired();
    builder.Property(c => c.CriadoEm).IsRequired();

    builder.HasIndex(c => c.Nome).IsUnique();

    builder.HasMany(c => c.Produtos)
           .WithOne(p => p.Categoria)
           .HasForeignKey(p => p.CategoriaId)
           .OnDelete(DeleteBehavior.Restrict);
  }
}
