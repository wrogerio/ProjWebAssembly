namespace BlazorAssemblyExample.Shared.Common;

/// <summary>
/// Envelope de resposta padrão para operações da API.
/// </summary>
public class ApiResult<T>
{
  public bool Sucesso { get; private set; }
  public T? Dados { get; private set; }
  public string? Mensagem { get; private set; }
  public IEnumerable<string> Erros { get; private set; } = [];

  private ApiResult() { }

  public static ApiResult<T> Ok(T dados, string? mensagem = null) =>
      new() { Sucesso = true, Dados = dados, Mensagem = mensagem };

  public static ApiResult<T> Falha(string mensagem, IEnumerable<string>? erros = null) =>
      new() { Sucesso = false, Mensagem = mensagem, Erros = erros ?? [] };
}

/// <summary>
/// Resultado paginado genérico.
/// </summary>
public class PagedResult<T>
{
  public IEnumerable<T> Itens { get; init; } = [];
  public int TotalItens { get; init; }
  public int Pagina { get; init; }
  public int TamanhoPagina { get; init; }
  public int TotalPaginas => (int)Math.Ceiling((double)TotalItens / TamanhoPagina);
}
