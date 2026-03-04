# Guia para Novos Desenvolvedores — BlazorAssemblyExample

> Bem-vindo(a) ao projeto! Este guia foi escrito para você que está chegando agora e quer entender como o projeto funciona e como contribuir de forma eficaz — mesmo que ainda não seja especialista nas tecnologias usadas.

---

## Sumário

1. [O que é este projeto?](#1-o-que-é-este-projeto)
2. [Tecnologias Utilizadas](#2-tecnologias-utilizadas)
3. [Preparando o Ambiente](#3-preparando-o-ambiente)
4. [Rodando o Projeto](#4-rodando-o-projeto)
5. [Entendendo a Estrutura de Pastas](#5-entendendo-a-estrutura-de-pastas)
6. [Como o Projeto Funciona (Visão Simplificada)](#6-como-o-projeto-funciona-visão-simplificada)
7. [Criando uma Nova Entidade — Passo a Passo Completo](#7-criando-uma-nova-entidade--passo-a-passo-completo)
    - [Etapa 1 — Domain: Criar a Entidade](#etapa-1--domain-criar-a-entidade)
    - [Etapa 2 — Domain: Criar a Interface do Repositório](#etapa-2--domain-criar-a-interface-do-repositório)
    - [Etapa 3 — Shared: Criar os DTOs](#etapa-3--shared-criar-os-dtos)
    - [Etapa 4 — Infrastructure: Configuração EF Core](#etapa-4--infrastructure-configuração-ef-core)
    - [Etapa 5 — Infrastructure: Criar o Repositório](#etapa-5--infrastructure-criar-o-repositório)
    - [Etapa 6 — Infrastructure: Registrar no UnitOfWork](#etapa-6--infrastructure-registrar-no-unitofwork)
    - [Etapa 7 — Infrastructure: Registrar no DbContext](#etapa-7--infrastructure-registrar-no-dbcontext)
    - [Etapa 8 — Application: Criar o Serviço](#etapa-8--application-criar-o-serviço)
    - [Etapa 9 — Application: Registrar o AutoMapper](#etapa-9--application-registrar-o-automapper)
    - [Etapa 10 — Application: Registrar o Serviço na DI](#etapa-10--application-registrar-o-serviço-na-di)
    - [Etapa 11 — API: Criar o Controller](#etapa-11--api-criar-o-controller)
    - [Etapa 12 — Client: Criar o Client Service](#etapa-12--client-criar-o-client-service)
    - [Etapa 13 — Client: Criar as Páginas Razor](#etapa-13--client-criar-as-páginas-razor)
    - [Etapa 14 — Client: Registrar o Serviço](#etapa-14--client-registrar-o-serviço)
    - [Etapa 15 — Adicionar ao Menu de Navegação](#etapa-15--adicionar-ao-menu-de-navegação)
8. [Migrando de InMemory para SQL Server](#8-migrando-de-inmemory-para-sql-server)
9. [Perguntas Frequentes (FAQ)](#9-perguntas-frequentes-faq)

---

## 1. O que é este projeto?

Este projeto é um **template de referência** que serve como base para novos sistemas. Ele demonstra boas práticas de desenvolvimento com .NET 10 e Blazor WebAssembly.

Foram criadas duas entidades de exemplo — **Categoria** e **Produto** — apenas para demonstrar como o padrão funciona. As entidades reais do seu sistema serão adicionadas seguindo exatamente o mesmo padrão descrito neste guia.

**O que o projeto faz:**

- Uma API Web na qual você registra, edita, lista e remove dados.
- Uma interface web (SPA) que roda no navegador e consume essa API.
- Os dados estão salvos em memória enquanto o servidor está rodando (banco de dados real será configurado depois).

---

## 2. Tecnologias Utilizadas

Você não precisa dominar tudo antes de começar, mas é bom saber o que cada coisa faz:

| Tecnologia       | Para que serve                                                          |
| ---------------- | ----------------------------------------------------------------------- |
| **.NET 10**      | Plataforma base de desenvolvimento                                      |
| **C#**           | Linguagem de programação principal                                      |
| **ASP.NET Core** | Framework para criar a API web (o "servidor")                           |
| **Blazor WASM**  | Framework para criar a interface web que roda no navegador              |
| **EF Core**      | Biblioteca que conversa com o banco de dados (Object-Relational Mapper) |
| **AutoMapper**   | Biblioteca que converte objetos de um tipo para outro automaticamente   |
| **Swagger**      | Interface visual para testar os endpoints da API no navegador           |

---

## 3. Preparando o Ambiente

### O que você precisa instalar

1. **[.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)** — obrigatório
2. **[Visual Studio 2022](https://visualstudio.microsoft.com/)** (Community é gratuito) ou **[VS Code](https://code.visualstudio.com/)** com a extensão C#
3. **[Git](https://git-scm.com/)** — para controle de versão
4. **[SQL Server](https://www.microsoft.com/pt-br/sql-server/sql-server-downloads)** Express (gratuito) — somente quando for migrar o banco

### Verificando a instalação do .NET

Abra o terminal (PowerShell ou CMD) e execute:

```bash
dotnet --version
```

Deve aparecer `10.x.x`. Se não aparecer, reinstale o SDK.

### Clonando o repositório

```bash
git clone <URL_DO_REPOSITORIO>
cd ProjWebAssembly
```

---

## 4. Rodando o Projeto

O projeto tem duas partes que precisam rodar ao mesmo tempo:

- **API** (servidor de dados)
- **Client** (interface web)

### Opção A — Visual Studio 2022 (recomendado para iniciantes)

1. Abra o arquivo `BlazorAssemblyExample.slnx` no Visual Studio.
2. Clique com botão direito na solution → **Set Startup Projects**.
3. Selecione **Multiple startup projects**.
4. Configure `BlazorAssemblyExample.API` e `BlazorAssemblyExample.Client` ambos como **Start**.
5. Pressione `F5` ou clique no botão **Start**.

### Opção B — Terminal (VS Code ou linha de comando)

Abra **dois terminais** separados:

**Terminal 1 — API:**

```bash
cd BlazorAssemblyExample.API
dotnet run
```

**Terminal 2 — Client:**

```bash
cd BlazorAssemblyExample.Client
dotnet run
```

### Acessando o projeto

Após iniciar, acesse:

- **Interface Web (Client):** `https://localhost:7071` (ou porta exibida no terminal)
- **API + Swagger:** `https://localhost:7070/swagger`

> **Dica:** Se o navegador mostrar aviso de certificado SSL, clique em "Avançado" e "Prosseguir". Isso é normal em desenvolvimento local.

---

## 5. Entendendo a Estrutura de Pastas

O projeto é dividido em 6 "projetos" dentro da mesma solution. Pense neles como departamentos de uma empresa:

```
BlazorAssemblyExample.Domain         ← As regras de negócio (o "coração")
BlazorAssemblyExample.Application    ← A lógica de operações (os "gerentes")
BlazorAssemblyExample.Infrastructure ← O banco de dados e repositórios (o "almoxarifado")
BlazorAssemblyExample.API            ← A interface da API (a "recepção")
BlazorAssemblyExample.Shared         ← Modelos compartilhados (os "formulários")
BlazorAssemblyExample.Client         ← A interface web (o "site")
```

**Regra de ouro:** Quando for criar algo novo para uma entidade, você sempre seguirá a mesma ordem: **Domain → Shared → Infrastructure → Application → API → Client**.

---

## 6. Como o Projeto Funciona (Visão Simplificada)

Imagine que o usuário quer cadastrar uma nova Categoria pelo navegador:

```
1. Usuário preenche o formulário no navegador
         ↓
2. Client (Blazor) envia os dados para a API via HTTP
         ↓
3. API recebe a requisição no Controller
         ↓
4. Controller chama o Application Service (CategoriaService)
         ↓
5. CategoriaService valida as regras de negócio
         ↓
6. CategoriaService manda salvar via UnitOfWork
         ↓
7. UnitOfWork usa o Repositório que conversa com o EF Core
         ↓
8. EF Core salva no banco de dados
         ↓
9. O dado salvo volta mapeado como DTO para o Controller
         ↓
10. Controller retorna HTTP 201 para o Client
         ↓
11. Client atualiza a tela com a nova categoria
```

---

## 7. Criando uma Nova Entidade — Passo a Passo Completo

Vamos usar o exemplo de criar a entidade **`Fornecedor`** do zero. Siga cada etapa na ordem apresentada.

---

### Etapa 1 — Domain: Criar a Entidade

**Onde:** `BlazorAssemblyExample.Domain/Entities/`

**O que criar:** `Fornecedor.cs`

**Por que aqui:** As entidades de negócio vivem no Domain. Aqui você define quais dados um Fornecedor tem e as regras que ele deve seguir.

```csharp
using BlazorAssemblyExample.Domain.Exceptions;

namespace BlazorAssemblyExample.Domain.Entities;

public class Fornecedor : BaseEntity
{
    public string RazaoSocial { get; private set; } = string.Empty;
    public string CNPJ { get; private set; } = string.Empty;
    public string? Email { get; private set; }
    public bool Ativo { get; private set; } = true;

    // Construtor protegido obrigatório para o EF Core conseguir instanciar
    protected Fornecedor() { }

    private Fornecedor(string razaoSocial, string cnpj, string? email)
    {
        Validar(razaoSocial, cnpj);
        RazaoSocial = razaoSocial.Trim();
        CNPJ = cnpj.Trim();
        Email = email?.Trim();
    }

    /// <summary>Cria um novo fornecedor com validação.</summary>
    public static Fornecedor Criar(string razaoSocial, string cnpj, string? email = null) =>
        new(razaoSocial, cnpj, email);

    /// <summary>Atualiza os dados do fornecedor.</summary>
    public void Atualizar(string razaoSocial, string cnpj, string? email)
    {
        Validar(razaoSocial, cnpj);
        RazaoSocial = razaoSocial.Trim();
        CNPJ = cnpj.Trim();
        Email = email?.Trim();
        MarcarComoAtualizado();
    }

    public void Ativar() { Ativo = true; MarcarComoAtualizado(); }
    public void Desativar() { Ativo = false; MarcarComoAtualizado(); }

    private static void Validar(string razaoSocial, string cnpj)
    {
        if (string.IsNullOrWhiteSpace(razaoSocial))
            throw new DomainException("A razão social é obrigatória.");
        if (razaoSocial.Length > 200)
            throw new DomainException("A razão social deve ter no máximo 200 caracteres.");
        if (string.IsNullOrWhiteSpace(cnpj))
            throw new DomainException("O CNPJ é obrigatório.");
    }
}
```

---

### Etapa 2 — Domain: Criar a Interface do Repositório

**Onde:** `BlazorAssemblyExample.Domain/Interfaces/`

**O que criar:** `IFornecedorRepository.cs`

**Por que aqui:** A interface define o "contrato" (o que o repositório deve ser capaz de fazer). O Domain manda, a Infrastructure obedece.

```csharp
namespace BlazorAssemblyExample.Domain.Interfaces;

public interface IFornecedorRepository : IRepository<Fornecedor>
{
    // Adicione aqui métodos específicos de Fornecedor que você precisará
    Task<bool> ExisteCNPJAsync(string cnpj, Guid? ignorarId = null, CancellationToken ct = default);
}
```

**Não esqueça** de adicionar o novo repositório ao `IUnitOfWork`:

**Arquivo:** `BlazorAssemblyExample.Domain/Interfaces/IUnitOfWork.cs`

```csharp
public interface IUnitOfWork : IDisposable
{
    ICategoriaRepository Categorias { get; }
    IProdutoRepository Produtos { get; }
    IFornecedorRepository Fornecedores { get; }  // ← ADICIONAR esta linha
    Task<int> CommitAsync(CancellationToken ct = default);
}
```

---

### Etapa 3 — Shared: Criar os DTOs

**Onde:** `BlazorAssemblyExample.Shared/DTOs/`

**O que criar:** `FornecedorDto.cs`

**Por que aqui:** Os DTOs são os "formulários" que trafegam entre a API e o Client. Ficam no projeto Shared porque ambos precisam deles.

```csharp
using System.ComponentModel.DataAnnotations;

namespace BlazorAssemblyExample.Shared.DTOs;

// DTO de leitura — imutável (record)
public record FornecedorDto(
    Guid Id,
    string RazaoSocial,
    string CNPJ,
    string? Email,
    bool Ativo,
    DateTime CriadoEm,
    DateTime? AtualizadoEm
);

// DTO de criação
public class CreateFornecedorDto
{
    [Required(ErrorMessage = "A razão social é obrigatória.")]
    [MaxLength(200, ErrorMessage = "Máximo de 200 caracteres.")]
    public string RazaoSocial { get; set; } = string.Empty;

    [Required(ErrorMessage = "O CNPJ é obrigatório.")]
    [MaxLength(18, ErrorMessage = "Máximo de 18 caracteres.")]
    public string CNPJ { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    public string? Email { get; set; }
}

// DTO de atualização
public class UpdateFornecedorDto
{
    [Required(ErrorMessage = "A razão social é obrigatória.")]
    [MaxLength(200, ErrorMessage = "Máximo de 200 caracteres.")]
    public string RazaoSocial { get; set; } = string.Empty;

    [Required(ErrorMessage = "O CNPJ é obrigatório.")]
    [MaxLength(18, ErrorMessage = "Máximo de 18 caracteres.")]
    public string CNPJ { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    public string? Email { get; set; }
}
```

---

### Etapa 4 — Infrastructure: Configuração EF Core

**Onde:** `BlazorAssemblyExample.Infrastructure/Data/Configurations/`

**O que criar:** `FornecedorConfiguration.cs`

**Por que aqui:** Aqui você configura como o EF Core vai mapear a entidade para as colunas do banco de dados.

```csharp
using BlazorAssemblyExample.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BlazorAssemblyExample.Infrastructure.Data.Configurations;

public class FornecedorConfiguration : IEntityTypeConfiguration<Fornecedor>
{
    public void Configure(EntityTypeBuilder<Fornecedor> builder)
    {
        builder.ToTable("Fornecedores");

        builder.HasKey(f => f.Id);

        builder.Property(f => f.RazaoSocial)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(f => f.CNPJ)
            .IsRequired()
            .HasMaxLength(18);

        builder.Property(f => f.Email)
            .HasMaxLength(200);

        builder.Property(f => f.Preco)
            .HasColumnType("decimal(18,2)");  // Use apenas para decimais

        // Índice único para garantir CNPJ sem duplicatas no banco
        builder.HasIndex(f => f.CNPJ).IsUnique();
    }
}
```

> **Dica:** O `AppDbContext` já usa `ApplyConfigurationsFromAssembly`, então esta classe será detectada e aplicada **automaticamente**. Você não precisa registrá-la manualmente.

---

### Etapa 5 — Infrastructure: Criar o Repositório

**Onde:** `BlazorAssemblyExample.Infrastructure/Repositories/`

**O que criar:** `FornecedorRepository.cs`

**Por que aqui:** Aqui fica a implementação concreta que faz as queries no banco via EF Core.

```csharp
using BlazorAssemblyExample.Domain.Entities;
using BlazorAssemblyExample.Domain.Interfaces;
using BlazorAssemblyExample.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BlazorAssemblyExample.Infrastructure.Repositories;

public class FornecedorRepository : BaseRepository<Fornecedor>, IFornecedorRepository
{
    public FornecedorRepository(AppDbContext context) : base(context) { }

    public async Task<bool> ExisteCNPJAsync(string cnpj, Guid? ignorarId = null, CancellationToken ct = default)
    {
        return await _dbSet
            .AsNoTracking()
            .AnyAsync(f => f.CNPJ == cnpj && (!ignorarId.HasValue || f.Id != ignorarId.Value), ct);
    }
}
```

---

### Etapa 6 — Infrastructure: Registrar no UnitOfWork

**Arquivo:** `BlazorAssemblyExample.Infrastructure/UnitOfWork/UnitOfWork.cs`

Adicione a propriedade e o campo privado para `Fornecedores`:

```csharp
public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private ICategoriaRepository? _categorias;
    private IProdutoRepository? _produtos;
    private IFornecedorRepository? _fornecedores;  // ← ADICIONAR

    public UnitOfWork(AppDbContext context) => _context = context;

    public ICategoriaRepository Categorias => _categorias ??= new CategoriaRepository(_context);
    public IProdutoRepository Produtos => _produtos ??= new ProdutoRepository(_context);
    public IFornecedorRepository Fornecedores => _fornecedores ??= new FornecedorRepository(_context);  // ← ADICIONAR

    public async Task<int> CommitAsync(CancellationToken ct = default) => await _context.SaveChangesAsync(ct);
    public void Dispose() => _context.Dispose();
}
```

---

### Etapa 7 — Infrastructure: Registrar no DbContext

**Arquivo:** `BlazorAssemblyExample.Infrastructure/Data/AppDbContext.cs`

Adicione o `DbSet` da nova entidade:

```csharp
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Produto> Produtos => Set<Produto>();
    public DbSet<Fornecedor> Fornecedores => Set<Fornecedor>();  // ← ADICIONAR

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
```

---

### Etapa 8 — Application: Criar o Serviço

**Onde:** `BlazorAssemblyExample.Application/`

**Criar dois arquivos:**

**Arquivo 1:** `BlazorAssemblyExample.Application/Interfaces/IFornecedorService.cs`

```csharp
using BlazorAssemblyExample.Shared.DTOs;

namespace BlazorAssemblyExample.Application.Interfaces;

public interface IFornecedorService
{
    Task<IEnumerable<FornecedorDto>> ObterTodosAsync(CancellationToken ct = default);
    Task<FornecedorDto?> ObterPorIdAsync(Guid id, CancellationToken ct = default);
    Task<FornecedorDto> CriarAsync(CreateFornecedorDto dto, CancellationToken ct = default);
    Task<FornecedorDto> AtualizarAsync(Guid id, UpdateFornecedorDto dto, CancellationToken ct = default);
    Task RemoverAsync(Guid id, CancellationToken ct = default);
    Task AtivarAsync(Guid id, CancellationToken ct = default);
    Task DesativarAsync(Guid id, CancellationToken ct = default);
}
```

**Arquivo 2:** `BlazorAssemblyExample.Application/Services/FornecedorService.cs`

```csharp
using AutoMapper;
using BlazorAssemblyExample.Application.Interfaces;
using BlazorAssemblyExample.Domain.Entities;
using BlazorAssemblyExample.Domain.Exceptions;
using BlazorAssemblyExample.Domain.Interfaces;
using BlazorAssemblyExample.Shared.DTOs;

namespace BlazorAssemblyExample.Application.Services;

public class FornecedorService : IFornecedorService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public FornecedorService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<IEnumerable<FornecedorDto>> ObterTodosAsync(CancellationToken ct = default)
    {
        var fornecedores = await _uow.Fornecedores.ObterTodosAsync(ct);
        return _mapper.Map<IEnumerable<FornecedorDto>>(fornecedores);
    }

    public async Task<FornecedorDto?> ObterPorIdAsync(Guid id, CancellationToken ct = default)
    {
        var fornecedor = await _uow.Fornecedores.ObterPorIdAsync(id, ct);
        return fornecedor is null ? null : _mapper.Map<FornecedorDto>(fornecedor);
    }

    public async Task<FornecedorDto> CriarAsync(CreateFornecedorDto dto, CancellationToken ct = default)
    {
        if (await _uow.Fornecedores.ExisteCNPJAsync(dto.CNPJ, null, ct))
            throw new DomainException($"Já existe um fornecedor com o CNPJ '{dto.CNPJ}'.");

        var fornecedor = Fornecedor.Criar(dto.RazaoSocial, dto.CNPJ, dto.Email);
        await _uow.Fornecedores.AdicionarAsync(fornecedor, ct);
        await _uow.CommitAsync(ct);

        return _mapper.Map<FornecedorDto>(fornecedor);
    }

    public async Task<FornecedorDto> AtualizarAsync(Guid id, UpdateFornecedorDto dto, CancellationToken ct = default)
    {
        var fornecedor = await ObterOuFalhar(id, ct);

        if (await _uow.Fornecedores.ExisteCNPJAsync(dto.CNPJ, id, ct))
            throw new DomainException($"Já existe outro fornecedor com o CNPJ '{dto.CNPJ}'.");

        fornecedor.Atualizar(dto.RazaoSocial, dto.CNPJ, dto.Email);
        _uow.Fornecedores.Atualizar(fornecedor);
        await _uow.CommitAsync(ct);

        return _mapper.Map<FornecedorDto>(fornecedor);
    }

    public async Task RemoverAsync(Guid id, CancellationToken ct = default)
    {
        var fornecedor = await ObterOuFalhar(id, ct);
        _uow.Fornecedores.Remover(fornecedor);
        await _uow.CommitAsync(ct);
    }

    public async Task AtivarAsync(Guid id, CancellationToken ct = default)
    {
        var fornecedor = await ObterOuFalhar(id, ct);
        fornecedor.Ativar();
        _uow.Fornecedores.Atualizar(fornecedor);
        await _uow.CommitAsync(ct);
    }

    public async Task DesativarAsync(Guid id, CancellationToken ct = default)
    {
        var fornecedor = await ObterOuFalhar(id, ct);
        fornecedor.Desativar();
        _uow.Fornecedores.Atualizar(fornecedor);
        await _uow.CommitAsync(ct);
    }

    private async Task<Fornecedor> ObterOuFalhar(Guid id, CancellationToken ct)
    {
        var fornecedor = await _uow.Fornecedores.ObterPorIdAsync(id, ct);
        return fornecedor ?? throw new DomainException($"Fornecedor com Id '{id}' não encontrado.");
    }
}
```

---

### Etapa 9 — Application: Registrar o AutoMapper

**Arquivo:** `BlazorAssemblyExample.Application/Mappings/ApplicationMappingProfile.cs`

Adicione o mapeamento para `Fornecedor`:

```csharp
public class ApplicationMappingProfile : Profile
{
    public ApplicationMappingProfile()
    {
        CreateMap<Categoria, CategoriaDto>().ReverseMap();
        CreateMap<Produto, ProdutoDto>()
            .ForMember(dest => dest.CategoriaNome,
                       opt => opt.MapFrom(src => src.Categoria != null ? src.Categoria.Nome : null));

        // Adicionar:
        CreateMap<Fornecedor, FornecedorDto>().ReverseMap();
    }
}
```

---

### Etapa 10 — Application: Registrar o Serviço na DI

**Arquivo:** `BlazorAssemblyExample.Application/DependencyInjection/ApplicationServiceExtensions.cs`

```csharp
public static IServiceCollection AddApplicationServices(this IServiceCollection services)
{
    services.AddAutoMapper(cfg => cfg.AddProfile<ApplicationMappingProfile>());
    services.AddScoped<ICategoriaService, CategoriaService>();
    services.AddScoped<IProdutoService, ProdutoService>();
    services.AddScoped<IFornecedorService, FornecedorService>();  // ← ADICIONAR
    return services;
}
```

---

### Etapa 11 — API: Criar o Controller

**Onde:** `BlazorAssemblyExample.API/Controllers/`

**O que criar:** `FornecedoresController.cs`

```csharp
using BlazorAssemblyExample.Application.Interfaces;
using BlazorAssemblyExample.Domain.Exceptions;
using BlazorAssemblyExample.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace BlazorAssemblyExample.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class FornecedoresController : ControllerBase
{
    private readonly IFornecedorService _service;
    private readonly ILogger<FornecedoresController> _logger;

    public FornecedoresController(IFornecedorService service, ILogger<FornecedoresController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<FornecedorDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await _service.ObterTodosAsync(ct);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(FornecedorDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await _service.ObterPorIdAsync(id, ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(FornecedorDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateFornecedorDto dto, CancellationToken ct)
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

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(FornecedorDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateFornecedorDto dto, CancellationToken ct)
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

    [HttpPatch("{id:guid}/ativar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Ativar(Guid id, CancellationToken ct)
    {
        try { await _service.AtivarAsync(id, ct); return NoContent(); }
        catch (DomainException ex) { return NotFound(new { erro = ex.Message }); }
    }

    [HttpPatch("{id:guid}/desativar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Desativar(Guid id, CancellationToken ct)
    {
        try { await _service.DesativarAsync(id, ct); return NoContent(); }
        catch (DomainException ex) { return NotFound(new { erro = ex.Message }); }
    }
}
```

---

### Etapa 12 — Client: Criar o Client Service

**Onde:** `BlazorAssemblyExample.Client/Services/`

**Criar dois arquivos:**

**Arquivo 1:** `BlazorAssemblyExample.Client/Services/Interfaces/IFornecedorClientService.cs`

```csharp
using BlazorAssemblyExample.Shared.DTOs;

namespace BlazorAssemblyExample.Client.Services.Interfaces;

public interface IFornecedorClientService
{
    Task<List<FornecedorDto>> ObterTodosAsync();
    Task<FornecedorDto?> ObterPorIdAsync(Guid id);
    Task<FornecedorDto?> CriarAsync(CreateFornecedorDto dto);
    Task<FornecedorDto?> AtualizarAsync(Guid id, UpdateFornecedorDto dto);
    Task<bool> RemoverAsync(Guid id);
    Task<bool> AtivarAsync(Guid id);
    Task<bool> DesativarAsync(Guid id);
}
```

**Arquivo 2:** `BlazorAssemblyExample.Client/Services/FornecedorClientService.cs`

```csharp
using System.Net.Http.Json;
using BlazorAssemblyExample.Client.Services.Interfaces;
using BlazorAssemblyExample.Shared.DTOs;

namespace BlazorAssemblyExample.Client.Services;

public class FornecedorClientService : IFornecedorClientService
{
    private readonly HttpClient _http;
    private const string BaseUrl = "api/fornecedores";

    public FornecedorClientService(HttpClient http) => _http = http;

    public async Task<List<FornecedorDto>> ObterTodosAsync() =>
        await _http.GetFromJsonAsync<List<FornecedorDto>>(BaseUrl) ?? [];

    public async Task<FornecedorDto?> ObterPorIdAsync(Guid id) =>
        await _http.GetFromJsonAsync<FornecedorDto>($"{BaseUrl}/{id}");

    public async Task<FornecedorDto?> CriarAsync(CreateFornecedorDto dto)
    {
        var response = await _http.PostAsJsonAsync(BaseUrl, dto);
        return response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<FornecedorDto>()
            : null;
    }

    public async Task<FornecedorDto?> AtualizarAsync(Guid id, UpdateFornecedorDto dto)
    {
        var response = await _http.PutAsJsonAsync($"{BaseUrl}/{id}", dto);
        return response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<FornecedorDto>()
            : null;
    }

    public async Task<bool> RemoverAsync(Guid id) =>
        (await _http.DeleteAsync($"{BaseUrl}/{id}")).IsSuccessStatusCode;

    public async Task<bool> AtivarAsync(Guid id) =>
        (await _http.PatchAsync($"{BaseUrl}/{id}/ativar", null)).IsSuccessStatusCode;

    public async Task<bool> DesativarAsync(Guid id) =>
        (await _http.PatchAsync($"{BaseUrl}/{id}/desativar", null)).IsSuccessStatusCode;
}
```

---

### Etapa 13 — Client: Criar as Páginas Razor

**Onde:** `BlazorAssemblyExample.Client/Pages/Fornecedores/`

**Criar a pasta `Fornecedores`** dentro de `Pages/`.

**Arquivo 1:** `Index.razor` — Listagem

```cshtml
@page "/fornecedores"
@using BlazorAssemblyExample.Client.Services.Interfaces
@using BlazorAssemblyExample.Shared.DTOs
@inject IFornecedorClientService FornecedorService
@inject NavigationManager Nav

<PageTitle>Fornecedores</PageTitle>

<div class="container-fluid">
    <div class="d-flex justify-content-between align-items-center mb-4">
        <h2>Fornecedores</h2>
        <a href="/fornecedores/novo" class="btn btn-primary">Nova Fornecedor</a>
    </div>

    @if (_carregando)
    {
        <div class="text-center py-5">
            <div class="spinner-border text-primary" role="status"></div>
        </div>
    }
    else if (!_fornecedores.Any())
    {
        <div class="alert alert-info">Nenhum fornecedor cadastrado.</div>
    }
    else
    {
        <table class="table table-hover table-striped">
            <thead class="table-dark">
                <tr>
                    <th>Razão Social</th>
                    <th>CNPJ</th>
                    <th>E-mail</th>
                    <th>Status</th>
                    <th>Ações</th>
                </tr>
            </thead>
            <tbody>
                @foreach (var f in _fornecedores)
                {
                    <tr>
                        <td>@f.RazaoSocial</td>
                        <td>@f.CNPJ</td>
                        <td>@(f.Email ?? "-")</td>
                        <td>
                            <span class="badge @(f.Ativo ? "bg-success" : "bg-secondary")">
                                @(f.Ativo ? "Ativo" : "Inativo")
                            </span>
                        </td>
                        <td>
                            <a href="/fornecedores/editar/@f.Id" class="btn btn-sm btn-outline-primary">Editar</a>
                            <button class="btn btn-sm btn-outline-danger" @onclick="() => Remover(f.Id)">Remover</button>
                        </td>
                    </tr>
                }
            </tbody>
        </table>
    }
</div>

@code {
    private List<FornecedorDto> _fornecedores = [];
    private bool _carregando = true;

    protected override async Task OnInitializedAsync()
    {
        _fornecedores = await FornecedorService.ObterTodosAsync();
        _carregando = false;
    }

    private async Task Remover(Guid id)
    {
        await FornecedorService.RemoverAsync(id);
        _fornecedores = await FornecedorService.ObterTodosAsync();
    }
}
```

**Arquivo 2:** `Form.razor` — Criação/Edição

```cshtml
@page "/fornecedores/novo"
@page "/fornecedores/editar/{Id:guid}"
@using BlazorAssemblyExample.Client.Services.Interfaces
@using BlazorAssemblyExample.Shared.DTOs
@inject IFornecedorClientService FornecedorService
@inject NavigationManager Nav

<PageTitle>@(_isEdicao ? "Editar Fornecedor" : "Novo Fornecedor")</PageTitle>

<h2>@(_isEdicao ? "Editar Fornecedor" : "Novo Fornecedor")</h2>

<EditForm Model="_model" OnValidSubmit="Salvar">
    <DataAnnotationsValidator />
    <ValidationSummary />

    <div class="mb-3">
        <label>Razão Social</label>
        <InputText class="form-control" @bind-Value="_model.RazaoSocial" />
    </div>
    <div class="mb-3">
        <label>CNPJ</label>
        <InputText class="form-control" @bind-Value="_model.CNPJ" />
    </div>
    <div class="mb-3">
        <label>E-mail</label>
        <InputText class="form-control" @bind-Value="_model.Email" />
    </div>

    <button type="submit" class="btn btn-success">Salvar</button>
    <a href="/fornecedores" class="btn btn-secondary ms-2">Cancelar</a>
</EditForm>

@code {
    [Parameter] public Guid? Id { get; set; }

    private CreateFornecedorDto _model = new();
    private bool _isEdicao => Id.HasValue;

    protected override async Task OnInitializedAsync()
    {
        if (_isEdicao)
        {
            var fornecedor = await FornecedorService.ObterPorIdAsync(Id!.Value);
            if (fornecedor is not null)
            {
                _model.RazaoSocial = fornecedor.RazaoSocial;
                _model.CNPJ = fornecedor.CNPJ;
                _model.Email = fornecedor.Email;
            }
        }
    }

    private async Task Salvar()
    {
        if (_isEdicao)
        {
            var updateDto = new UpdateFornecedorDto
            {
                RazaoSocial = _model.RazaoSocial,
                CNPJ = _model.CNPJ,
                Email = _model.Email
            };
            await FornecedorService.AtualizarAsync(Id!.Value, updateDto);
        }
        else
        {
            await FornecedorService.CriarAsync(_model);
        }

        Nav.NavigateTo("/fornecedores");
    }
}
```

---

### Etapa 14 — Client: Registrar o Serviço

**Arquivo:** `BlazorAssemblyExample.Client/Program.cs`

```csharp
builder.Services.AddScoped<ICategoriaClientService, CategoriaClientService>();
builder.Services.AddScoped<IProdutoClientService, ProdutoClientService>();
builder.Services.AddScoped<IFornecedorClientService, FornecedorClientService>();  // ← ADICIONAR
```

---

### Etapa 15 — Adicionar ao Menu de Navegação

**Arquivo:** `BlazorAssemblyExample.Client/Layout/NavMenu.razor`

Adicione o item de menu:

```cshtml
<div class="nav-item px-3">
    <NavLink class="nav-link" href="fornecedores">
        <span class="bi bi-building" aria-hidden="true"></span> Fornecedores
    </NavLink>
</div>
```

---

### Checklist Final

Antes de testar, confirme que você criou/modificou todos estes arquivos:

- [ ] `Domain/Entities/Fornecedor.cs` — novo
- [ ] `Domain/Interfaces/IFornecedorRepository.cs` — novo
- [ ] `Domain/Interfaces/IUnitOfWork.cs` — modificado
- [ ] `Shared/DTOs/FornecedorDto.cs` — novo
- [ ] `Infrastructure/Data/Configurations/FornecedorConfiguration.cs` — novo
- [ ] `Infrastructure/Repositories/FornecedorRepository.cs` — novo
- [ ] `Infrastructure/UnitOfWork/UnitOfWork.cs` — modificado
- [ ] `Infrastructure/Data/AppDbContext.cs` — modificado
- [ ] `Application/Interfaces/IFornecedorService.cs` — novo
- [ ] `Application/Services/FornecedorService.cs` — novo
- [ ] `Application/Mappings/ApplicationMappingProfile.cs` — modificado
- [ ] `Application/DependencyInjection/ApplicationServiceExtensions.cs` — modificado
- [ ] `API/Controllers/FornecedoresController.cs` — novo
- [ ] `Client/Services/Interfaces/IFornecedorClientService.cs` — novo
- [ ] `Client/Services/FornecedorClientService.cs` — novo
- [ ] `Client/Pages/Fornecedores/Index.razor` — novo
- [ ] `Client/Pages/Fornecedores/Form.razor` — novo
- [ ] `Client/Program.cs` — modificado
- [ ] `Client/Layout/NavMenu.razor` — modificado

---

## 8. Migrando de InMemory para SQL Server

Atualmente o projeto usa banco de dados em memória, o que significa que **os dados somem quando você reinicia a API**. Para usar SQL Server, siga os passos abaixo.

### Por que migrar?

| InMemory                          | SQL Server                        |
| --------------------------------- | --------------------------------- |
| Dados perdidos ao reiniciar       | Dados persistidos permanentemente |
| Sem necessidade de instalar nada  | Requer SQL Server instalado       |
| Ótimo para desenvolvimento rápido | Necessário para ambientes reais   |
| Não suporta todas as queries SQL  | Suporte completo a SQL            |

### Passo 1 — Instalar pacotes necessários

Abra o terminal na **raiz do projeto** e execute:

```bash
# Provedor SQL Server para EF Core
dotnet add BlazorAssemblyExample.Infrastructure/BlazorAssemblyExample.Infrastructure.csproj package Microsoft.EntityFrameworkCore.SqlServer

# Ferramentas de migration (necessárias para gerar os scripts)
dotnet add BlazorAssemblyExample.Infrastructure/BlazorAssemblyExample.Infrastructure.csproj package Microsoft.EntityFrameworkCore.Tools

# Design necessário no projeto de startup para os comandos dotnet ef funcionarem
dotnet add BlazorAssemblyExample.API/BlazorAssemblyExample.API.csproj package Microsoft.EntityFrameworkCore.Design
```

### Passo 2 — Configurar a Connection String

Abra `BlazorAssemblyExample.API/appsettings.Development.json` e adicione:

```json
{
    "ConnectionStrings": {
        "Default": "Server=localhost;Database=BlazorAssemblyExampleDb;Trusted_Connection=True;TrustServerCertificate=True;"
    },
    "Logging": {
        "LogLevel": {
            "Default": "Information"
        }
    }
}
```

Se precisar de login/senha (SQL Authentication):

```json
"Default": "Server=localhost;Database=BlazorAssemblyExampleDb;User Id=sa;Password=SuaSenha@123;TrustServerCertificate=True;"
```

### Passo 3 — Alterar o DbContext para usar SQL Server

Abra `BlazorAssemblyExample.Infrastructure/DependencyInjection/InfrastructureServiceExtensions.cs` e substitua `UseInMemoryDatabase` por `UseSqlServer`:

**Antes:**

```csharp
services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("BlazorExampleDb"));
```

**Depois:**

```csharp
services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        connectionString,
        sqlOptions => sqlOptions.MigrationsAssembly("BlazorAssemblyExample.Infrastructure")
    ));
```

### Passo 4 — Criar a Migration Inicial

Execute no terminal (na raiz da solution):

```bash
dotnet ef migrations add InitialCreate `
  --project BlazorAssemblyExample.Infrastructure `
  --startup-project BlazorAssemblyExample.API `
  --output-dir Data/Migrations
```

> **No PowerShell**, use o acento grave `` ` `` para quebrar linha. No bash/terminal Linux/Mac, use `\`.

Você verá uma nova pasta `Data/Migrations/` criada no projeto Infrastructure com os arquivos da migration.

### Passo 5 — Aplicar a Migration (criar o banco)

```bash
dotnet ef database update `
  --project BlazorAssemblyExample.Infrastructure `
  --startup-project BlazorAssemblyExample.API
```

O EF Core vai:

1. Conectar no SQL Server usando sua connection string
2. Criar o banco `BlazorAssemblyExampleDb` se não existir
3. Criar as tabelas `Categorias` e `Produtos`
4. Registrar na tabela `__EFMigrationsHistory` que a migration foi aplicada

### Passo 6 — Rodar o projeto

Agora você pode rodar normalmente. Os dados serão salvos no SQL Server e persistidos entre reinicializações.

### Criando migrations para novas entidades

Sempre que adicionar uma nova entidade (como o `Fornecedor` do exemplo), você precisa criar uma nova migration:

```bash
# 1. Criar a migration
dotnet ef migrations add AddFornecedor `
  --project BlazorAssemblyExample.Infrastructure `
  --startup-project BlazorAssemblyExample.API

# 2. Aplicar ao banco
dotnet ef database update `
  --project BlazorAssemblyExample.Infrastructure `
  --startup-project BlazorAssemblyExample.API
```

### Desfazendo ou removendo uma migration

```bash
# Remove a última migration (somente se ainda NÃO foi aplicada ao banco)
dotnet ef migrations remove `
  --project BlazorAssemblyExample.Infrastructure `
  --startup-project BlazorAssemblyExample.API

# Reverte o banco para um estado anterior (nome da migration anterior)
dotnet ef database update NomeDaMigracaoAnterior `
  --project BlazorAssemblyExample.Infrastructure `
  --startup-project BlazorAssemblyExample.API
```

---

## 9. Perguntas Frequentes (FAQ)

**Q: Onde coloco lógica de negócio — no Service ou no Controller?**

> Sempre no `Service` (Application Layer) ou na própria `Entidade` (Domain Layer). O Controller só recebe a requisição, chama o service e retorna a resposta HTTP.

**Q: Quando usar `DomainException`?**

> Quando uma regra de negócio for violada (ex: nome duplicado, preço negativo). O Controller captura essa exceção e retorna `400 Bad Request`.

**Q: Por que usamos `private set` nas propriedades das entidades?**

> Para garantir que ninguém mude os dados de uma entidade diretamente de fora dela. Toda alteração deve passar pelos métodos da entidade (ex: `Atualizar`, `Ativar`), que aplicam as validações.

**Q: Por que temos `IUnitOfWork` em vez de injetar os repositórios diretamente no Service?**

> O `UnitOfWork` garante que múltiplas operações de banco de dados sejam salvas juntas (atomicidade). Com ele, chamamos `CommitAsync()` uma única vez no final.

**Q: O que é `AsNoTracking()` e por que usamos?**

> É uma instrução do EF Core para não rastrear as entidades retornadas em queries de leitura. Isso melhora a performance porque o EF não precisa ficar monitorando mudanças em objetos que não serão salvos.

**Q: Posso adicionar um campo novo em uma entidade existente?**

> Sim. Adicione a propriedade na entidade, atualize a `Configuration`, os DTOs, o Service e o Controller. Se estiver usando SQL Server, crie uma nova migration com `dotnet ef migrations add NomeMigracao`.

**Q: Por que o `Id` é um `Guid` e não um `int`?**

> `Guid` é gerado pelo próprio código C# sem depender do banco. Isso facilita a criação de objetos antes de salvar e evita conflitos em sistemas distribuídos.

**Q: O que acontece com os dados do InMemory ao reiniciar a API?**

> Os dados são perdidos. O `SeedDatabaseAsync` recria os dados de exemplo automaticamente. Para dados persistentes, migre para SQL Server.

---

_Guia elaborado em 03/03/2026. Em caso de dúvidas, consulte a [Documentação Técnica](DOCUMENTACAO_TECNICA.md)._
