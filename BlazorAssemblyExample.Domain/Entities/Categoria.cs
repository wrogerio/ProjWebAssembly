using BlazorAssemblyExample.Domain.Exceptions;

namespace BlazorAssemblyExample.Domain.Entities;

/// <summary>
/// Representa uma categoria de produtos.
/// </summary>
public class Categoria : BaseEntity
{
  public string Nome { get; private set; } = string.Empty;
  public string? Descricao { get; private set; }
  public bool Ativo { get; private set; } = true;

  // Relacionamento
  private readonly List<Produto> _produtos = [];
  public IReadOnlyCollection<Produto> Produtos => _produtos.AsReadOnly();

  // Construtor protegido para EF Core
  protected Categoria() { }

  private Categoria(string nome, string? descricao)
  {
    Validar(nome);
    Nome = nome.Trim();
    Descricao = descricao?.Trim();
  }

  /// <summary>Cria uma nova categoria validando regras de negócio.</summary>
  public static Categoria Criar(string nome, string? descricao = null) =>
      new(nome, descricao);

  /// <summary>Atualiza os dados da categoria.</summary>
  public void Atualizar(string nome, string? descricao)
  {
    Validar(nome);
    Nome = nome.Trim();
    Descricao = descricao?.Trim();
    MarcarComoAtualizado();
  }

  public void Ativar() { Ativo = true; MarcarComoAtualizado(); }
  public void Desativar() { Ativo = false; MarcarComoAtualizado(); }

  private static void Validar(string nome)
  {
    if (string.IsNullOrWhiteSpace(nome))
      throw new DomainException("O nome da categoria é obrigatório.");

    if (nome.Length > 100)
      throw new DomainException("O nome da categoria deve ter no máximo 100 caracteres.");
  }
}
