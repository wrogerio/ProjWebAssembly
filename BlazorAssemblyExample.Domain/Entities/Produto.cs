using BlazorAssemblyExample.Domain.Exceptions;

namespace BlazorAssemblyExample.Domain.Entities;

/// <summary>
/// Representa um produto no catálogo.
/// </summary>
public class Produto : BaseEntity
{
  public string Nome { get; private set; } = string.Empty;
  public string? Descricao { get; private set; }
  public decimal Preco { get; private set; }
  public int QuantidadeEmEstoque { get; private set; }
  public bool Ativo { get; private set; } = true;

  // FK e navegação
  public Guid CategoriaId { get; private set; }
  public Categoria? Categoria { get; private set; }

  protected Produto() { }

  private Produto(string nome, string? descricao, decimal preco, int quantidade, Guid categoriaId)
  {
    Validar(nome, preco, quantidade);
    Nome = nome.Trim();
    Descricao = descricao?.Trim();
    Preco = preco;
    QuantidadeEmEstoque = quantidade;
    CategoriaId = categoriaId;
  }

  /// <summary>Cria um novo produto validando regras de negócio.</summary>
  public static Produto Criar(string nome, string? descricao, decimal preco, int quantidade, Guid categoriaId) =>
      new(nome, descricao, preco, quantidade, categoriaId);

  /// <summary>Atualiza os dados do produto.</summary>
  public void Atualizar(string nome, string? descricao, decimal preco, int quantidade, Guid categoriaId)
  {
    Validar(nome, preco, quantidade);
    Nome = nome.Trim();
    Descricao = descricao?.Trim();
    Preco = preco;
    QuantidadeEmEstoque = quantidade;
    CategoriaId = categoriaId;
    MarcarComoAtualizado();
  }

  /// <summary>Adiciona unidades ao estoque.</summary>
  public void AdicionarEstoque(int quantidade)
  {
    if (quantidade <= 0)
      throw new DomainException("A quantidade a adicionar deve ser maior que zero.");

    QuantidadeEmEstoque += quantidade;
    MarcarComoAtualizado();
  }

  /// <summary>Remove unidades do estoque.</summary>
  public void RemoverEstoque(int quantidade)
  {
    if (quantidade <= 0)
      throw new DomainException("A quantidade a remover deve ser maior que zero.");

    if (quantidade > QuantidadeEmEstoque)
      throw new DomainException("Estoque insuficiente para realizar a operação.");

    QuantidadeEmEstoque -= quantidade;
    MarcarComoAtualizado();
  }

  public void Ativar() { Ativo = true; MarcarComoAtualizado(); }
  public void Desativar() { Ativo = false; MarcarComoAtualizado(); }

  private static void Validar(string nome, decimal preco, int quantidade)
  {
    if (string.IsNullOrWhiteSpace(nome))
      throw new DomainException("O nome do produto é obrigatório.");

    if (nome.Length > 150)
      throw new DomainException("O nome do produto deve ter no máximo 150 caracteres.");

    if (preco < 0)
      throw new DomainException("O preço do produto não pode ser negativo.");

    if (quantidade < 0)
      throw new DomainException("A quantidade em estoque não pode ser negativa.");
  }
}
