using BlazorAssemblyExample.Shared.DTOs;

namespace BlazorAssemblyExample.Client.Services.Interfaces;

public interface ICategoriaClientService
{
  Task<List<CategoriaDto>> ObterTodasAsync();
  Task<CategoriaDto?> ObterPorIdAsync(Guid id);
  Task<CategoriaDto?> CriarAsync(CreateCategoriaDto dto);
  Task<CategoriaDto?> AtualizarAsync(Guid id, UpdateCategoriaDto dto);
  Task<bool> RemoverAsync(Guid id);
  Task<bool> AtivarAsync(Guid id);
  Task<bool> DesativarAsync(Guid id);
}
