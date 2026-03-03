using BlazorAssemblyExample.Shared.DTOs;

namespace BlazorAssemblyExample.Application.Interfaces;

/// <summary>
/// Contrato de serviço de aplicação para Produto.
/// </summary>
public interface IProdutoService
{
  Task<IEnumerable<ProdutoDto>> ObterTodosAsync(CancellationToken ct = default);
  Task<ProdutoDto?> ObterPorIdAsync(Guid id, CancellationToken ct = default);
  Task<IEnumerable<ProdutoDto>> ObterPorCategoriaAsync(Guid categoriaId, CancellationToken ct = default);
  Task<ProdutoDto> CriarAsync(CreateProdutoDto dto, CancellationToken ct = default);
  Task<ProdutoDto> AtualizarAsync(Guid id, UpdateProdutoDto dto, CancellationToken ct = default);
  Task RemoverAsync(Guid id, CancellationToken ct = default);
  Task AtivarAsync(Guid id, CancellationToken ct = default);
  Task DesativarAsync(Guid id, CancellationToken ct = default);
  Task AdicionarEstoqueAsync(Guid id, int quantidade, CancellationToken ct = default);
  Task RemoverEstoqueAsync(Guid id, int quantidade, CancellationToken ct = default);
}
