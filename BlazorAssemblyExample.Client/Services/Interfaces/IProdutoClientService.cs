using BlazorAssemblyExample.Shared.DTOs;

namespace BlazorAssemblyExample.Client.Services.Interfaces;

public interface IProdutoClientService
{
  Task<List<ProdutoDto>> ObterTodosAsync();
  Task<ProdutoDto?> ObterPorIdAsync(Guid id);
  Task<List<ProdutoDto>> ObterPorCategoriaAsync(Guid categoriaId);
  Task<ProdutoDto?> CriarAsync(CreateProdutoDto dto);
  Task<ProdutoDto?> AtualizarAsync(Guid id, UpdateProdutoDto dto);
  Task<bool> RemoverAsync(Guid id);
  Task<bool> AtivarAsync(Guid id);
  Task<bool> DesativarAsync(Guid id);
  Task<bool> AdicionarEstoqueAsync(Guid id, int quantidade);
  Task<bool> RemoverEstoqueAsync(Guid id, int quantidade);
}
