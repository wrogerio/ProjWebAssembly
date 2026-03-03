using BlazorAssemblyExample.Shared.DTOs;

namespace BlazorAssemblyExample.Application.Interfaces;

/// <summary>
/// Contrato de serviço de aplicação para Categoria.
/// </summary>
public interface ICategoriaService
{
  Task<IEnumerable<CategoriaDto>> ObterTodasAsync(CancellationToken ct = default);
  Task<CategoriaDto?> ObterPorIdAsync(Guid id, CancellationToken ct = default);
  Task<CategoriaDto> CriarAsync(CreateCategoriaDto dto, CancellationToken ct = default);
  Task<CategoriaDto> AtualizarAsync(Guid id, UpdateCategoriaDto dto, CancellationToken ct = default);
  Task RemoverAsync(Guid id, CancellationToken ct = default);
  Task AtivarAsync(Guid id, CancellationToken ct = default);
  Task DesativarAsync(Guid id, CancellationToken ct = default);
}
