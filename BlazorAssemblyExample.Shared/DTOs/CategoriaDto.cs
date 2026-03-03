using System.ComponentModel.DataAnnotations;

namespace BlazorAssemblyExample.Shared.DTOs;

public record CategoriaDto(
    Guid Id,
    string Nome,
    string? Descricao,
    bool Ativo,
    DateTime CriadoEm,
    DateTime? AtualizadoEm
);

public class CreateCategoriaDto
{
  [Required(ErrorMessage = "O nome é obrigatório.")]
  [MaxLength(100, ErrorMessage = "Máximo de 100 caracteres.")]
  public string Nome { get; set; } = string.Empty;

  [MaxLength(500, ErrorMessage = "Máximo de 500 caracteres.")]
  public string? Descricao { get; set; }
}

public class UpdateCategoriaDto
{
  [Required(ErrorMessage = "O nome é obrigatório.")]
  [MaxLength(100, ErrorMessage = "Máximo de 100 caracteres.")]
  public string Nome { get; set; } = string.Empty;

  [MaxLength(500, ErrorMessage = "Máximo de 500 caracteres.")]
  public string? Descricao { get; set; }
}
