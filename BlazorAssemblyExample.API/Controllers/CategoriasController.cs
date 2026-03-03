using BlazorAssemblyExample.Application.Interfaces;
using BlazorAssemblyExample.Domain.Exceptions;
using BlazorAssemblyExample.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace BlazorAssemblyExample.API.Controllers;

/// <summary>
/// Endpoints REST para gerenciamento de Categorias.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class CategoriasController : ControllerBase
{
  private readonly ICategoriaService _service;
  private readonly ILogger<CategoriasController> _logger;

  public CategoriasController(ICategoriaService service, ILogger<CategoriasController> logger)
  {
    _service = service;
    _logger = logger;
  }

  /// <summary>Retorna todas as categorias.</summary>
  [HttpGet]
  [ProducesResponseType(typeof(IEnumerable<CategoriaDto>), StatusCodes.Status200OK)]
  public async Task<IActionResult> GetAll(CancellationToken ct)
  {
    var result = await _service.ObterTodasAsync(ct);
    return Ok(result);
  }

  /// <summary>Retorna uma categoria pelo Id.</summary>
  [HttpGet("{id:guid}")]
  [ProducesResponseType(typeof(CategoriaDto), StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status404NotFound)]
  public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
  {
    var result = await _service.ObterPorIdAsync(id, ct);
    return result is null ? NotFound() : Ok(result);
  }

  /// <summary>Cria uma nova categoria.</summary>
  [HttpPost]
  [ProducesResponseType(typeof(CategoriaDto), StatusCodes.Status201Created)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  public async Task<IActionResult> Create([FromBody] CreateCategoriaDto dto, CancellationToken ct)
  {
    try
    {
      var created = await _service.CriarAsync(dto, ct);
      return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }
    catch (DomainException ex)
    {
      return BadRequest(new { erro = ex.Message });
    }
  }

  /// <summary>Atualiza uma categoria existente.</summary>
  [HttpPut("{id:guid}")]
  [ProducesResponseType(typeof(CategoriaDto), StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  [ProducesResponseType(StatusCodes.Status404NotFound)]
  public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCategoriaDto dto, CancellationToken ct)
  {
    try
    {
      var updated = await _service.AtualizarAsync(id, dto, ct);
      return Ok(updated);
    }
    catch (DomainException ex)
    {
      return ex.Message.Contains("não encontrada", StringComparison.OrdinalIgnoreCase)
          ? NotFound(new { erro = ex.Message })
          : BadRequest(new { erro = ex.Message });
    }
  }

  /// <summary>Remove uma categoria.</summary>
  [HttpDelete("{id:guid}")]
  [ProducesResponseType(StatusCodes.Status204NoContent)]
  [ProducesResponseType(StatusCodes.Status404NotFound)]
  public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
  {
    try
    {
      await _service.RemoverAsync(id, ct);
      return NoContent();
    }
    catch (DomainException ex)
    {
      return NotFound(new { erro = ex.Message });
    }
  }

  /// <summary>Ativa uma categoria.</summary>
  [HttpPatch("{id:guid}/ativar")]
  [ProducesResponseType(StatusCodes.Status204NoContent)]
  public async Task<IActionResult> Ativar(Guid id, CancellationToken ct)
  {
    try { await _service.AtivarAsync(id, ct); return NoContent(); }
    catch (DomainException ex) { return NotFound(new { erro = ex.Message }); }
  }

  /// <summary>Desativa uma categoria.</summary>
  [HttpPatch("{id:guid}/desativar")]
  [ProducesResponseType(StatusCodes.Status204NoContent)]
  public async Task<IActionResult> Desativar(Guid id, CancellationToken ct)
  {
    try { await _service.DesativarAsync(id, ct); return NoContent(); }
    catch (DomainException ex) { return NotFound(new { erro = ex.Message }); }
  }
}
