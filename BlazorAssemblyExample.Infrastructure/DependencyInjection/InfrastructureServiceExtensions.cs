using BlazorAssemblyExample.Domain.Entities;
using BlazorAssemblyExample.Domain.Interfaces;
using BlazorAssemblyExample.Infrastructure.Data;
using BlazorAssemblyExample.Infrastructure.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BlazorAssemblyExample.Infrastructure.DependencyInjection;

/// <summary>
/// Extensões de DI para registrar os serviços da camada de infraestrutura.
/// </summary>
public static class InfrastructureServiceExtensions
{
    /// <summary>
    /// Registra o DbContext com banco de dados InMemory e os repositórios.
    /// Substitua UseInMemoryDatabase por UseSqlServer/UseNpgsql em produção.
    /// </summary>
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        string? connectionString = null)
    {
        // Para produção, substitua UseInMemoryDatabase por um provedor relacional,
        // ex: options.UseSqlServer(connectionString) após instalar o pacote EF Core SqlServer
        services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase("BlazorAssemblyExampleDb"));

        services.AddScoped<IUnitOfWork, UnitOfWork.UnitOfWork>();

        return services;
    }

    /// <summary>
    /// Popula o banco InMemory com dados de exemplo na inicialização.
    /// </summary>
    public static async Task SeedDatabaseAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        if (await context.Categorias.AnyAsync()) return;

        var eletronicos = Categoria.Criar("Eletrônicos", "Produtos eletrônicos em geral");
        var informatica = Categoria.Criar("Informática", "Computadores, notebooks e periféricos");
        var escritorio = Categoria.Criar("Escritório", "Materiais de escritório");

        await context.Categorias.AddRangeAsync(eletronicos, informatica, escritorio);

        await context.Produtos.AddRangeAsync(
            Produto.Criar("Smartphone XYZ", "Smartphone tela 6.5\"", 1999.90m, 50, eletronicos.Id),
            Produto.Criar("TV LED 55\"", "Smart TV 4K HDR", 3499.00m, 20, eletronicos.Id),
            Produto.Criar("Notebook Pro 15", "Intel i7, 16GB, 512GB SSD", 5299.00m, 15, informatica.Id),
            Produto.Criar("Mouse Sem Fio", "Mouse ergonômico 2.4GHz", 89.90m, 200, informatica.Id),
            Produto.Criar("Teclado Mecânico", "Switch Red, RGB", 299.90m, 100, informatica.Id),
            Produto.Criar("Caneta Esferográfica", "Pacote com 10 unidades", 5.90m, 500, escritorio.Id),
            Produto.Criar("Resma de Papel A4", "500 folhas 75g/m²", 24.90m, 300, escritorio.Id)
        );

        await context.SaveChangesAsync();
    }
}
