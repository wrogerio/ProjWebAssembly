using BlazorAssemblyExample.Application.Interfaces;
using BlazorAssemblyExample.Domain.Exceptions;
using BlazorAssemblyExample.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace BlazorAssemblyExample.API.Controllers;

/// <summary>
/// Endpoints REST para gerenciamento de Produtos.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ProdutosController : ControllerBase
{
    private readonly IProdutoService _service;
    private readonly ILogger<ProdutosController> _logger;

    public ProdutosController(IProdutoService service, ILogger<ProdutosController> logger)
    {
        _service = service;
        _logger = logger;
    }

    /// <summary>Retorna todos os produtos.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ProdutoDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await _service.ObterTodosAsync(ct);
        return Ok(result);
    }

    /// <summary>Retorna um produto pelo Id.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ProdutoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await _service.ObterPorIdAsync(id, ct);
        return result is null ? NotFound() : Ok(result);
    }

    /// <summary>Retorna produtos por categoria.</summary>
    [HttpGet("categoria/{categoriaId:guid}")]
    [ProducesResponseType(typeof(IEnumerable<ProdutoDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByCategoria(Guid categoriaId, CancellationToken ct)
    {
        var result = await _service.ObterPorCategoriaAsync(categoriaId, ct);
        return Ok(result);
    }

    /// <summary>Cria um novo produto.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ProdutoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateProdutoDto dto, CancellationToken ct)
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

    /// <summary>Atualiza um produto existente.</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ProdutoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProdutoDto dto, CancellationToken ct)
    {
        try
        {
            var updated = await _service.AtualizarAsync(id, dto, ct);
            return Ok(updated);
        }
        catch (DomainException ex)
        {
            return ex.Message.Contains("não encontrado", StringComparison.OrdinalIgnoreCase)
                ? NotFound(new { erro = ex.Message })
                : BadRequest(new { erro = ex.Message });
        }
    }

    /// <summary>Remove um produto.</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        try { await _service.RemoverAsync(id, ct); return NoContent(); }
        catch (DomainException ex) { return NotFound(new { erro = ex.Message }); }
    }

    /// <summary>Ativa um produto.</summary>
    [HttpPatch("{id:guid}/ativar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Ativar(Guid id, CancellationToken ct)
    {
        try { await _service.AtivarAsync(id, ct); return NoContent(); }
        catch (DomainException ex) { return NotFound(new { erro = ex.Message }); }
    }

    /// <summary>Desativa um produto.</summary>
    [HttpPatch("{id:guid}/desativar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Desativar(Guid id, CancellationToken ct)
    {
        try { await _service.DesativarAsync(id, ct); return NoContent(); }
        catch (DomainException ex) { return NotFound(new { erro = ex.Message }); }
    }

    /// <summary>Adiciona unidades ao estoque.</summary>
    [HttpPatch("{id:guid}/estoque/adicionar/{quantidade:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> AdicionarEstoque(Guid id, int quantidade, CancellationToken ct)
    {
        try { await _service.AdicionarEstoqueAsync(id, quantidade, ct); return NoContent(); }
        catch (DomainException ex) { return BadRequest(new { erro = ex.Message }); }
    }

    /// <summary>Remove unidades do estoque.</summary>
    [HttpPatch("{id:guid}/estoque/remover/{quantidade:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RemoverEstoque(Guid id, int quantidade, CancellationToken ct)
    {
        try { await _service.RemoverEstoqueAsync(id, quantidade, ct); return NoContent(); }
        catch (DomainException ex) { return BadRequest(new { erro = ex.Message }); }
    }
}
