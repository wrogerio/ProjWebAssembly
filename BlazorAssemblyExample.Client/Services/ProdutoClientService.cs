using System.Net.Http.Json;
using BlazorAssemblyExample.Client.Services.Interfaces;
using BlazorAssemblyExample.Shared.DTOs;

namespace BlazorAssemblyExample.Client.Services;

/// <summary>
/// Serviço HTTP client para comunicação com a API de Produtos.
/// </summary>
public class ProdutoClientService : IProdutoClientService
{
  private readonly HttpClient _http;
  private const string BaseUrl = "api/produtos";

  public ProdutoClientService(HttpClient http) => _http = http;

  public async Task<List<ProdutoDto>> ObterTodosAsync()
  {
    var result = await _http.GetFromJsonAsync<List<ProdutoDto>>(BaseUrl);
    return result ?? [];
  }

  public async Task<ProdutoDto?> ObterPorIdAsync(Guid id) =>
      await _http.GetFromJsonAsync<ProdutoDto>($"{BaseUrl}/{id}");

  public async Task<List<ProdutoDto>> ObterPorCategoriaAsync(Guid categoriaId)
  {
    var result = await _http.GetFromJsonAsync<List<ProdutoDto>>($"{BaseUrl}/categoria/{categoriaId}");
    return result ?? [];
  }

  public async Task<ProdutoDto?> CriarAsync(CreateProdutoDto dto)
  {
    var response = await _http.PostAsJsonAsync(BaseUrl, dto);
    return response.IsSuccessStatusCode
        ? await response.Content.ReadFromJsonAsync<ProdutoDto>()
        : null;
  }

  public async Task<ProdutoDto?> AtualizarAsync(Guid id, UpdateProdutoDto dto)
  {
    var response = await _http.PutAsJsonAsync($"{BaseUrl}/{id}", dto);
    return response.IsSuccessStatusCode
        ? await response.Content.ReadFromJsonAsync<ProdutoDto>()
        : null;
  }

  public async Task<bool> RemoverAsync(Guid id)
  {
    var response = await _http.DeleteAsync($"{BaseUrl}/{id}");
    return response.IsSuccessStatusCode;
  }

  public async Task<bool> AtivarAsync(Guid id)
  {
    var response = await _http.PatchAsync($"{BaseUrl}/{id}/ativar", null);
    return response.IsSuccessStatusCode;
  }

  public async Task<bool> DesativarAsync(Guid id)
  {
    var response = await _http.PatchAsync($"{BaseUrl}/{id}/desativar", null);
    return response.IsSuccessStatusCode;
  }

  public async Task<bool> AdicionarEstoqueAsync(Guid id, int quantidade)
  {
    var response = await _http.PatchAsync($"{BaseUrl}/{id}/estoque/adicionar/{quantidade}", null);
    return response.IsSuccessStatusCode;
  }

  public async Task<bool> RemoverEstoqueAsync(Guid id, int quantidade)
  {
    var response = await _http.PatchAsync($"{BaseUrl}/{id}/estoque/remover/{quantidade}", null);
    return response.IsSuccessStatusCode;
  }
}
