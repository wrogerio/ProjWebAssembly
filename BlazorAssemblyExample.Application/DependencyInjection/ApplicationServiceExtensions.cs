using BlazorAssemblyExample.Application.Interfaces;
using BlazorAssemblyExample.Application.Mappings;
using BlazorAssemblyExample.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace BlazorAssemblyExample.Application.DependencyInjection;

/// <summary>
/// Extensões de DI para registrar os serviços da camada de aplicação.
/// </summary>
public static class ApplicationServiceExtensions
{
  public static IServiceCollection AddApplicationServices(this IServiceCollection services)
  {
    services.AddAutoMapper(cfg => cfg.AddProfile<ApplicationMappingProfile>());
    services.AddScoped<ICategoriaService, CategoriaService>();
    services.AddScoped<IProdutoService, ProdutoService>();
    return services;
  }
}
