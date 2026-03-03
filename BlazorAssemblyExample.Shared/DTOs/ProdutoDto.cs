using System.ComponentModel.DataAnnotations;

namespace BlazorAssemblyExample.Shared.DTOs;

public record ProdutoDto(
    Guid Id,
    string Nome,
    string? Descricao,
    decimal Preco,
    int QuantidadeEmEstoque,
    bool Ativo,
    Guid CategoriaId,
    string? CategoriaNome,
    DateTime CriadoEm,
    DateTime? AtualizadoEm
);

public class CreateProdutoDto
{
  [Required(ErrorMessage = "O nome é obrigatório.")]
  [MaxLength(150, ErrorMessage = "Máximo de 150 caracteres.")]
  public string Nome { get; set; } = string.Empty;

  [MaxLength(1000, ErrorMessage = "Máximo de 1000 caracteres.")]
  public string? Descricao { get; set; }

  [Range(0, double.MaxValue, ErrorMessage = "O preço não pode ser negativo.")]
  public decimal Preco { get; set; }

  [Range(0, int.MaxValue, ErrorMessage = "A quantidade não pode ser negativa.")]
  public int QuantidadeEmEstoque { get; set; }

  [Required(ErrorMessage = "A categoria é obrigatória.")]
  public Guid CategoriaId { get; set; }
}

public class UpdateProdutoDto
{
  [Required(ErrorMessage = "O nome é obrigatório.")]
  [MaxLength(150, ErrorMessage = "Máximo de 150 caracteres.")]
  public string Nome { get; set; } = string.Empty;

  [MaxLength(1000, ErrorMessage = "Máximo de 1000 caracteres.")]
  public string? Descricao { get; set; }

  [Range(0, double.MaxValue, ErrorMessage = "O preço não pode ser negativo.")]
  public decimal Preco { get; set; }

  [Range(0, int.MaxValue, ErrorMessage = "A quantidade não pode ser negativa.")]
  public int QuantidadeEmEstoque { get; set; }

  [Required(ErrorMessage = "A categoria é obrigatória.")]
  public Guid CategoriaId { get; set; }
}
