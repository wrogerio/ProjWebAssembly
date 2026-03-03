using System.Net.Http.Json;
using BlazorAssemblyExample.Client.Services.Interfaces;
using BlazorAssemblyExample.Shared.DTOs;

namespace BlazorAssemblyExample.Client.Services;

/// <summary>
/// Serviço HTTP client para comunicação com a API de Categorias.
/// </summary>
public class CategoriaClientService : ICategoriaClientService
{
  private readonly HttpClient _http;
  private const string BaseUrl = "api/categorias";

  public CategoriaClientService(HttpClient http) => _http = http;

  public async Task<List<CategoriaDto>> ObterTodasAsync()
  {
    var result = await _http.GetFromJsonAsync<List<CategoriaDto>>(BaseUrl);
    return result ?? [];
  }

  public async Task<CategoriaDto?> ObterPorIdAsync(Guid id) =>
      await _http.GetFromJsonAsync<CategoriaDto>($"{BaseUrl}/{id}");

  public async Task<CategoriaDto?> CriarAsync(CreateCategoriaDto dto)
  {
    var response = await _http.PostAsJsonAsync(BaseUrl, dto);
    return response.IsSuccessStatusCode
        ? await response.Content.ReadFromJsonAsync<CategoriaDto>()
        : null;
  }

  public async Task<CategoriaDto?> AtualizarAsync(Guid id, UpdateCategoriaDto dto)
  {
    var response = await _http.PutAsJsonAsync($"{BaseUrl}/{id}", dto);
    return response.IsSuccessStatusCode
        ? await response.Content.ReadFromJsonAsync<CategoriaDto>()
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
}
