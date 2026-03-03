using AutoMapper;
using BlazorAssemblyExample.Application.Interfaces;
using BlazorAssemblyExample.Domain.Entities;
using BlazorAssemblyExample.Domain.Exceptions;
using BlazorAssemblyExample.Domain.Interfaces;
using BlazorAssemblyExample.Shared.DTOs;

namespace BlazorAssemblyExample.Application.Services;

/// <summary>
/// Serviço de aplicação responsável pelas operações de Produto.
/// </summary>
public class ProdutoService : IProdutoService
{
  private readonly IUnitOfWork _uow;
  private readonly IMapper _mapper;

  public ProdutoService(IUnitOfWork uow, IMapper mapper)
  {
    _uow = uow;
    _mapper = mapper;
  }

  public async Task<IEnumerable<ProdutoDto>> ObterTodosAsync(CancellationToken ct = default)
  {
    var produtos = await _uow.Produtos.ObterComCategoriaAsync(ct);
    return _mapper.Map<IEnumerable<ProdutoDto>>(produtos);
  }

  public async Task<ProdutoDto?> ObterPorIdAsync(Guid id, CancellationToken ct = default)
  {
    var produto = await _uow.Produtos.ObterComCategoriaAsync(id, ct);
    return produto is null ? null : _mapper.Map<ProdutoDto>(produto);
  }

  public async Task<IEnumerable<ProdutoDto>> ObterPorCategoriaAsync(Guid categoriaId, CancellationToken ct = default)
  {
    var produtos = await _uow.Produtos.ObterPorCategoriaAsync(categoriaId, ct);
    return _mapper.Map<IEnumerable<ProdutoDto>>(produtos);
  }

  public async Task<ProdutoDto> CriarAsync(CreateProdutoDto dto, CancellationToken ct = default)
  {
    await ValidarCategoriaExiste(dto.CategoriaId, ct);

    var produto = Produto.Criar(dto.Nome, dto.Descricao, dto.Preco, dto.QuantidadeEmEstoque, dto.CategoriaId);
    await _uow.Produtos.AdicionarAsync(produto, ct);
    await _uow.CommitAsync(ct);

    // Recarregar com categoria para mapear CategoriaNome
    var produtoCompleto = await _uow.Produtos.ObterComCategoriaAsync(produto.Id, ct) ?? produto;
    return _mapper.Map<ProdutoDto>(produtoCompleto);
  }

  public async Task<ProdutoDto> AtualizarAsync(Guid id, UpdateProdutoDto dto, CancellationToken ct = default)
  {
    var produto = await ObterOuFalhar(id, ct);
    await ValidarCategoriaExiste(dto.CategoriaId, ct);

    produto.Atualizar(dto.Nome, dto.Descricao, dto.Preco, dto.QuantidadeEmEstoque, dto.CategoriaId);
    _uow.Produtos.Atualizar(produto);
    await _uow.CommitAsync(ct);

    var produtoCompleto = await _uow.Produtos.ObterComCategoriaAsync(produto.Id, ct) ?? produto;
    return _mapper.Map<ProdutoDto>(produtoCompleto);
  }

  public async Task RemoverAsync(Guid id, CancellationToken ct = default)
  {
    var produto = await ObterOuFalhar(id, ct);
    _uow.Produtos.Remover(produto);
    await _uow.CommitAsync(ct);
  }

  public async Task AtivarAsync(Guid id, CancellationToken ct = default)
  {
    var produto = await ObterOuFalhar(id, ct);
    produto.Ativar();
    _uow.Produtos.Atualizar(produto);
    await _uow.CommitAsync(ct);
  }

  public async Task DesativarAsync(Guid id, CancellationToken ct = default)
  {
    var produto = await ObterOuFalhar(id, ct);
    produto.Desativar();
    _uow.Produtos.Atualizar(produto);
    await _uow.CommitAsync(ct);
  }

  public async Task AdicionarEstoqueAsync(Guid id, int quantidade, CancellationToken ct = default)
  {
    var produto = await ObterOuFalhar(id, ct);
    produto.AdicionarEstoque(quantidade);
    _uow.Produtos.Atualizar(produto);
    await _uow.CommitAsync(ct);
  }

  public async Task RemoverEstoqueAsync(Guid id, int quantidade, CancellationToken ct = default)
  {
    var produto = await ObterOuFalhar(id, ct);
    produto.RemoverEstoque(quantidade);
    _uow.Produtos.Atualizar(produto);
    await _uow.CommitAsync(ct);
  }

  private async Task<Produto> ObterOuFalhar(Guid id, CancellationToken ct)
  {
    var produto = await _uow.Produtos.ObterPorIdAsync(id, ct);
    if (produto is null)
      throw new DomainException($"Produto com Id '{id}' não encontrado.");
    return produto;
  }

  private async Task ValidarCategoriaExiste(Guid categoriaId, CancellationToken ct)
  {
    var categoria = await _uow.Categorias.ObterPorIdAsync(categoriaId, ct);
    if (categoria is null)
      throw new DomainException($"Categoria com Id '{categoriaId}' não encontrada.");
  }
}
