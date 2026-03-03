using AutoMapper;
using BlazorAssemblyExample.Application.Interfaces;
using BlazorAssemblyExample.Domain.Entities;
using BlazorAssemblyExample.Domain.Exceptions;
using BlazorAssemblyExample.Domain.Interfaces;
using BlazorAssemblyExample.Shared.DTOs;

namespace BlazorAssemblyExample.Application.Services;

/// <summary>
/// Serviço de aplicação responsável pelas operações de Categoria.
/// </summary>
public class CategoriaService : ICategoriaService
{
  private readonly IUnitOfWork _uow;
  private readonly IMapper _mapper;

  public CategoriaService(IUnitOfWork uow, IMapper mapper)
  {
    _uow = uow;
    _mapper = mapper;
  }

  public async Task<IEnumerable<CategoriaDto>> ObterTodasAsync(CancellationToken ct = default)
  {
    var categorias = await _uow.Categorias.ObterTodosAsync(ct);
    return _mapper.Map<IEnumerable<CategoriaDto>>(categorias);
  }

  public async Task<CategoriaDto?> ObterPorIdAsync(Guid id, CancellationToken ct = default)
  {
    var categoria = await _uow.Categorias.ObterPorIdAsync(id, ct);
    return categoria is null ? null : _mapper.Map<CategoriaDto>(categoria);
  }

  public async Task<CategoriaDto> CriarAsync(CreateCategoriaDto dto, CancellationToken ct = default)
  {
    if (await _uow.Categorias.ExisteNomeAsync(dto.Nome, null, ct))
      throw new DomainException($"Já existe uma categoria com o nome '{dto.Nome}'.");

    var categoria = Categoria.Criar(dto.Nome, dto.Descricao);
    await _uow.Categorias.AdicionarAsync(categoria, ct);
    await _uow.CommitAsync(ct);

    return _mapper.Map<CategoriaDto>(categoria);
  }

  public async Task<CategoriaDto> AtualizarAsync(Guid id, UpdateCategoriaDto dto, CancellationToken ct = default)
  {
    var categoria = await ObterOuFalhar(id, ct);

    if (await _uow.Categorias.ExisteNomeAsync(dto.Nome, id, ct))
      throw new DomainException($"Já existe outra categoria com o nome '{dto.Nome}'.");

    categoria.Atualizar(dto.Nome, dto.Descricao);
    _uow.Categorias.Atualizar(categoria);
    await _uow.CommitAsync(ct);

    return _mapper.Map<CategoriaDto>(categoria);
  }

  public async Task RemoverAsync(Guid id, CancellationToken ct = default)
  {
    var categoria = await ObterOuFalhar(id, ct);
    _uow.Categorias.Remover(categoria);
    await _uow.CommitAsync(ct);
  }

  public async Task AtivarAsync(Guid id, CancellationToken ct = default)
  {
    var categoria = await ObterOuFalhar(id, ct);
    categoria.Ativar();
    _uow.Categorias.Atualizar(categoria);
    await _uow.CommitAsync(ct);
  }

  public async Task DesativarAsync(Guid id, CancellationToken ct = default)
  {
    var categoria = await ObterOuFalhar(id, ct);
    categoria.Desativar();
    _uow.Categorias.Atualizar(categoria);
    await _uow.CommitAsync(ct);
  }

  private async Task<Categoria> ObterOuFalhar(Guid id, CancellationToken ct)
  {
    var categoria = await _uow.Categorias.ObterPorIdAsync(id, ct);
    if (categoria is null)
      throw new DomainException($"Categoria com Id '{id}' não encontrada.");
    return categoria;
  }
}
