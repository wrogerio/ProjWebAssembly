# Documentação Técnica — BlazorAssemblyExample

> **Versão:** 1.0 · **Data:** Março/2026 · **Stack:** .NET 10 · Blazor WebAssembly · EF Core 10

---

## Sumário

1. [Visão Geral da Arquitetura](#1-visão-geral-da-arquitetura)
2. [Estrutura de Projetos (Solution)](#2-estrutura-de-projetos-solution)
3. [Camadas e Responsabilidades](#3-camadas-e-responsabilidades)
4. [Stack Tecnológica](#4-stack-tecnológica)
5. [Design Patterns Aplicados](#5-design-patterns-aplicados)
6. [Domínio — Entidades e Regras de Negócio](#6-domínio--entidades-e-regras-de-negócio)
7. [Infraestrutura — EF Core e Repositórios](#7-infraestrutura--ef-core-e-repositórios)
8. [Aplicação — Services e AutoMapper](#8-aplicação--services-e-automapper)
9. [API — Controllers e Endpoints](#9-api--controllers-e-endpoints)
10. [Shared — DTOs e Contratos](#10-shared--dtos-e-contratos)
11. [Client — Blazor WebAssembly](#11-client--blazor-webassembly)
12. [Fluxo de Dados End-to-End](#12-fluxo-de-dados-end-to-end)
13. [Injeção de Dependência](#13-injeção-de-dependência)
14. [Configuração do Banco de Dados](#14-configuração-do-banco-de-dados)
15. [Migrações com SQL Server](#15-migrações-com-sql-server)
16. [Referências de Pacotes NuGet](#16-referências-de-pacotes-nuget)

---

## 1. Visão Geral da Arquitetura

O projeto segue os princípios de **Clean Architecture** (Arquitetura Limpa), garantindo separação de preocupações, baixo acoplamento e alta coesão entre as camadas. A regra central é que as camadas internas **nunca dependem** das camadas externas.

```
┌─────────────────────────────────────────────────────────┐
│                        CLIENT                           │
│           Blazor WebAssembly (.NET 10)                  │
│     Razor Components · HttpClient · Client Services     │
└───────────────────────┬─────────────────────────────────┘
                        │ HTTP / REST (JSON)
┌───────────────────────▼─────────────────────────────────┐
│                         API                             │
│         ASP.NET Core Web API (.NET 10)                  │
│         Controllers · OpenAPI/Swagger · CORS            │
└───────────────────────┬─────────────────────────────────┘
                        │ DI / Interface
┌───────────────────────▼─────────────────────────────────┐
│                    APPLICATION                          │
│         Services · AutoMapper · Interfaces              │
└───────────────────────┬─────────────────────────────────┘
                        │ DI / Interface
┌──────────┬────────────▼──────────────────┬──────────────┐
│  DOMAIN  │       INFRASTRUCTURE          │   SHARED     │
│ Entities │  EF Core · Repositories       │ DTOs         │
│ Rules    │  Unit of Work · DbContext      │ Validators   │
│ Excepts  │  Configurations               │ ApiResult    │
└──────────┴───────────────────────────────┴──────────────┘
```

### Princípio de Dependência

| Projeto          | Depende de                                |
| ---------------- | ----------------------------------------- |
| `Domain`         | Nenhum projeto interno                    |
| `Shared`         | Nenhum projeto interno                    |
| `Application`    | `Domain`, `Shared`                        |
| `Infrastructure` | `Domain`, `Application`                   |
| `API`            | `Application`, `Infrastructure`, `Shared` |
| `Client`         | `Shared`                                  |

---

## 2. Estrutura de Projetos (Solution)

```
BlazorAssemblyExample.slnx
├── BlazorAssemblyExample.Domain/           ← Núcleo de negócio (sem dependências externas)
│   ├── Entities/
│   │   ├── BaseEntity.cs
│   │   ├── Categoria.cs
│   │   └── Produto.cs
│   ├── Interfaces/
│   │   ├── IRepository.cs
│   │   ├── ICategoriaRepository.cs
│   │   ├── IProdutoRepository.cs
│   │   └── IUnitOfWork.cs
│   └── Exceptions/
│       └── DomainException.cs
│
├── BlazorAssemblyExample.Application/     ← Orquestração de casos de uso
│   ├── DependencyInjection/
│   │   └── ApplicationServiceExtensions.cs
│   ├── Interfaces/
│   │   ├── ICategoriaService.cs
│   │   └── IProdutoService.cs
│   ├── Mappings/
│   │   └── ApplicationMappingProfile.cs
│   └── Services/
│       ├── CategoriaService.cs
│       └── ProdutoService.cs
│
├── BlazorAssemblyExample.Infrastructure/  ← Implementações técnicas (EF Core, DB)
│   ├── Data/
│   │   ├── AppDbContext.cs
│   │   └── Configurations/              ← IEntityTypeConfiguration<T>
│   ├── DependencyInjection/
│   │   └── InfrastructureServiceExtensions.cs
│   ├── Repositories/
│   │   ├── BaseRepository.cs
│   │   ├── CategoriaRepository.cs
│   │   └── ProdutoRepository.cs
│   └── UnitOfWork/
│       └── UnitOfWork.cs
│
├── BlazorAssemblyExample.API/             ← ASP.NET Core Web API
│   ├── Controllers/
│   │   ├── CategoriasController.cs
│   │   └── ProdutosController.cs
│   ├── Program.cs
│   ├── appsettings.json
│   └── appsettings.Development.json
│
├── BlazorAssemblyExample.Shared/          ← Contratos compartilhados (API ↔ Client)
│   ├── DTOs/
│   │   ├── CategoriaDto.cs
│   │   └── ProdutoDto.cs
│   └── Common/
│       └── ApiResult.cs
│
└── BlazorAssemblyExample.Client/          ← Blazor WebAssembly SPA
    ├── Pages/
    │   ├── Categorias/
    │   │   ├── Index.razor
    │   │   └── Form.razor
    │   └── Produtos/
    │       ├── Index.razor
    │       └── Form.razor
    ├── Services/
    │   ├── Interfaces/
    │   ├── CategoriaClientService.cs
    │   └── ProdutoClientService.cs
    ├── Layout/
    ├── App.razor
    └── Program.cs
```

---

## 3. Camadas e Responsabilidades

### 3.1 Domain

- **Responsabilidade:** Contém as regras de negócio puras, independentes de framework.
- **Entidades:** Herdam de `BaseEntity` (possuem `Id: Guid`, `CriadoEm`, `AtualizadoEm`).
- **Factory Methods:** Cada entidade expõe `static Create(...)` que valida e instancia o objeto.
- **Encapsulamento:** Propriedades com `private set`, impedindo mutação direta fora do domínio.
- **DomainException:** Exceção tipada para erros de regra de negócio.
- **Interfaces de Repositório:** Contratos definidos aqui — as implementações ficam na Infraestrutura.

### 3.2 Application

- **Responsabilidade:** Orquestra casos de uso coordenando o domínio e a infraestrutura.
- **Services:** Implementam interfaces de serviço, recebem `IUnitOfWork` e `IMapper` via DI.
- **AutoMapper:** Realiza a conversão entre entidades de domínio e DTOs.
- **Regras de duplicidade:** Verificações de negócio como nomes duplicados vivem no Application Service.

### 3.3 Infrastructure

- **Responsabilidade:** Implementações técnicas — EF Core, repositórios, configurações de mapeamento ORM.
- **AppDbContext:** Único contexto EF Core usando `ApplyConfigurationsFromAssembly` para carregar todas as `IEntityTypeConfiguration<T>` automaticamente.
- **BaseRepository:** Implementação genérica com operações CRUD usando `DbSet<T>`.
- **UnitOfWork:** Agrega repositórios e expõe `CommitAsync()` — única chamada a `SaveChangesAsync`.
- **Seed:** `SeedDatabaseAsync` popula o banco na inicialização (só quando vazio).

### 3.4 API

- **Responsabilidade:** Exposição HTTP da aplicação.
- **Controllers:** `ControllerBase` com rotas RESTful, recebem Application Services via DI.
- **OpenAPI/Swagger:** Configurado via `Microsoft.AspNetCore.OpenApi` + Swashbuckle.
- **CORS:** Política `"BlazorClient"` permitindo qualquer origem (ajustar em produção).
- **Tratamento de Erros:** `DomainException` capturada nos controllers e convertida em `400 Bad Request`.

### 3.5 Shared

- **Responsabilidade:** Contratos de transporte de dados compartilhados entre API e Client.
- **DTOs:** `record` imutáveis para leitura; classes com `DataAnnotations` para criação/atualização.
- **ApiResult:** Wrapper genérico para padronização de respostas.

### 3.6 Client

- **Responsabilidade:** SPA Blazor WebAssembly consumindo a API via HTTP.
- **Client Services:** Encapsulam `HttpClient` usando `System.Net.Http.Json`.
- **Páginas Razor:** Formulários e listagens usando Bootstrap 5 + Bootstrap Icons.

---

## 4. Stack Tecnológica

| Componente        | Tecnologia / Versão                                     |
| ----------------- | ------------------------------------------------------- |
| Runtime           | .NET 10                                                 |
| Backend API       | ASP.NET Core 10 Web API                                 |
| Frontend SPA      | Blazor WebAssembly 10                                   |
| ORM               | Entity Framework Core 10                                |
| Banco (dev)       | EF Core InMemory                                        |
| Banco (produção)  | SQL Server (configurável)                               |
| Mapeamento        | AutoMapper 16                                           |
| Documentação API  | OpenAPI (Microsoft.AspNetCore.OpenApi) + Swashbuckle 10 |
| Validações        | System.ComponentModel.DataAnnotations                   |
| Serialização JSON | System.Text.Json (embutido no .NET)                     |

---

## 5. Design Patterns Aplicados

### 5.1 Repository Pattern

Interface genérica `IRepository<TEntity>` com operações de CRUD assíncronas. Cada entidade tem sua interface específica (`ICategoriaRepository`, `IProdutoRepository`) que estende a genérica adicionando queries específicas.

```csharp
public interface IRepository<TEntity> where TEntity : BaseEntity
{
    Task<TEntity?> ObterPorIdAsync(Guid id, CancellationToken ct = default);
    Task<IEnumerable<TEntity>> ObterTodosAsync(CancellationToken ct = default);
    Task<IEnumerable<TEntity>> BuscarAsync(Expression<Func<TEntity, bool>> predicado, CancellationToken ct = default);
    Task AdicionarAsync(TEntity entity, CancellationToken ct = default);
    void Atualizar(TEntity entity);
    void Remover(TEntity entity);
}
```

### 5.2 Unit of Work Pattern

`IUnitOfWork` agrega todos os repositórios e centraliza o `CommitAsync()`, garantindo que uma operação que envolve múltiplos repositórios seja salva atomicamente em uma única transação.

```csharp
public interface IUnitOfWork : IDisposable
{
    ICategoriaRepository Categorias { get; }
    IProdutoRepository Produtos { get; }
    Task<int> CommitAsync(CancellationToken ct = default);
}
```

### 5.3 Factory Method (Domain)

Entidades são criadas exclusivamente via métodos estáticos que aplicam validações antes da instanciação, impedindo objetos em estado inválido.

```csharp
public static Categoria Criar(string nome, string? descricao = null) => new(nome, descricao);
```

### 5.4 Fluent Configuration (EF Core)

Configurações de mapeamento ORM separadas em classes `IEntityTypeConfiguration<T>` evitando poluição do `DbContext` com `OnModelCreating` extenso.

### 5.5 Extension Methods para DI

Cada camada registra suas dependências em métodos de extensão (`AddApplicationServices`, `AddInfrastructureServices`), mantendo o `Program.cs` limpo e coeso.

### 5.6 DTO Pattern

Objetos de transferência separados por intenção:

- `XxxDto` — Leitura (imutável, `record`)
- `CreateXxxDto` — Criação
- `UpdateXxxDto` — Atualização

---

## 6. Domínio — Entidades e Regras de Negócio

### 6.1 BaseEntity

```csharp
public abstract class BaseEntity
{
    public Guid Id { get; protected set; } = Guid.NewGuid();
    public DateTime CriadoEm { get; protected set; } = DateTime.UtcNow;
    public DateTime? AtualizadoEm { get; protected set; }

    protected void MarcarComoAtualizado() => AtualizadoEm = DateTime.UtcNow;
}
```

**Características:**

- `Id` gerado automaticamente como `Guid` UUID v4.
- `CriadoEm` registrado em UTC no momento da instanciação.
- `AtualizadoEm` atualizado pelo próprio domínio via `MarcarComoAtualizado()`.

### 6.2 Categoria

| Propriedade | Tipo                           | Regras                            |
| ----------- | ------------------------------ | --------------------------------- |
| `Nome`      | `string`                       | Obrigatório, máx 100 chars        |
| `Descricao` | `string?`                      | Opcional                          |
| `Ativo`     | `bool`                         | Default: `true`                   |
| `Produtos`  | `IReadOnlyCollection<Produto>` | Coleção protegida (lista privada) |

**Métodos de domínio:** `Criar`, `Atualizar`, `Ativar`, `Desativar`

### 6.3 Produto

| Propriedade           | Tipo         | Regras                     |
| --------------------- | ------------ | -------------------------- |
| `Nome`                | `string`     | Obrigatório, máx 150 chars |
| `Descricao`           | `string?`    | Opcional                   |
| `Preco`               | `decimal`    | Não pode ser negativo      |
| `QuantidadeEmEstoque` | `int`        | Não pode ser negativo      |
| `Ativo`               | `bool`       | Default: `true`            |
| `CategoriaId`         | `Guid`       | FK para Categoria          |
| `Categoria`           | `Categoria?` | Navigation property        |

**Métodos de domínio:** `Criar`, `Atualizar`, `AdicionarEstoque`, `RemoverEstoque`, `Ativar`, `Desativar`

### 6.4 Relacionamento

```
Categoria (1) ──────────── (N) Produto
```

`Categoria` mantém uma coleção `private readonly List<Produto> _produtos` exposta como `IReadOnlyCollection<Produto>`.

---

## 7. Infraestrutura — EF Core e Repositórios

### 7.1 AppDbContext

```csharp
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Produto> Produtos => Set<Produto>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
```

`ApplyConfigurationsFromAssembly` carrega automaticamente todas as classes no assembly que implementam `IEntityTypeConfiguration<T>`, localizadas em `Data/Configurations/`.

### 7.2 BaseRepository

Implementação genérica com suporte a:

- `AsNoTracking()` em queries de leitura (otimização de performance)
- Operações assíncronas com `CancellationToken`
- Busca por expressão lambda via `BuscarAsync`

### 7.3 UnitOfWork

Instancia repositórios de forma lazy (apenas quando acessados pela primeira vez), reduzindo overhead. A chamada a `CommitAsync()` persiste todas as mudanças rastreadas pelo EF Core em uma única write transaction.

---

## 8. Aplicação — Services e AutoMapper

### 8.1 Application Services

Seguem o padrão de serviço de aplicação onde:

1. Recebem `IUnitOfWork` e `IMapper` via construtor (DI).
2. Delegam a criação/mutação às entidades de domínio.
3. Verificam regras de negócio transversais (ex: unicidade de nome).
4. Chamam `_uow.CommitAsync()` para persistência.
5. Retornam DTOs mapeados.

### 8.2 AutoMapper Profile

```csharp
public class ApplicationMappingProfile : Profile
{
    public ApplicationMappingProfile()
    {
        CreateMap<Categoria, CategoriaDto>().ReverseMap();
        CreateMap<Produto, ProdutoDto>()
            .ForMember(dest => dest.CategoriaNome,
                       opt => opt.MapFrom(src => src.Categoria != null ? src.Categoria.Nome : null));
    }
}
```

`ReverseMap()` habilita mapeamento bidirecional. O campo `CategoriaNome` é projetado via `MapFrom` a partir da navigation property.

---

## 9. API — Controllers e Endpoints

### Base URL

```
https://localhost:7070/api
```

### Categorias — `GET /api/categorias`

| Método | Rota                                  | Descrição                 | Status de Retorno |
| ------ | ------------------------------------- | ------------------------- | ----------------- |
| GET    | `/api/categorias`                     | Lista todas as categorias | 200               |
| GET    | `/api/categorias/{id:guid}`           | Busca categoria por ID    | 200 / 404         |
| POST   | `/api/categorias`                     | Cria nova categoria       | 201 / 400         |
| PUT    | `/api/categorias/{id:guid}`           | Atualiza categoria        | 200 / 400 / 404   |
| DELETE | `/api/categorias/{id:guid}`           | Remove categoria          | 204 / 404         |
| PATCH  | `/api/categorias/{id:guid}/ativar`    | Ativa categoria           | 204 / 404         |
| PATCH  | `/api/categorias/{id:guid}/desativar` | Desativa categoria        | 204 / 404         |

### Produtos — `GET /api/produtos`

| Método | Rota                                | Descrição               | Status de Retorno |
| ------ | ----------------------------------- | ----------------------- | ----------------- |
| GET    | `/api/produtos`                     | Lista todos os produtos | 200               |
| GET    | `/api/produtos/{id:guid}`           | Busca produto por ID    | 200 / 404         |
| POST   | `/api/produtos`                     | Cria novo produto       | 201 / 400         |
| PUT    | `/api/produtos/{id:guid}`           | Atualiza produto        | 200 / 400 / 404   |
| DELETE | `/api/produtos/{id:guid}`           | Remove produto          | 204 / 404         |
| PATCH  | `/api/produtos/{id:guid}/ativar`    | Ativa produto           | 204 / 404         |
| PATCH  | `/api/produtos/{id:guid}/desativar` | Desativa produto        | 204 / 404         |

### Documentação Interativa

Em desenvolvimento, o Swagger UI é acessível em:

```
https://localhost:7070/swagger
```

---

## 10. Shared — DTOs e Contratos

DTOs são separados por operação para aplicar validações específicas:

```csharp
// Leitura — record imutável
public record CategoriaDto(Guid Id, string Nome, string? Descricao, bool Ativo, DateTime CriadoEm, DateTime? AtualizadoEm);

// Criação — classe com DataAnnotations
public class CreateCategoriaDto
{
    [Required] [MaxLength(100)] public string Nome { get; set; } = string.Empty;
    [MaxLength(500)] public string? Descricao { get; set; }
}

// Atualização — classe com DataAnnotations
public class UpdateCategoriaDto { /* idem */ }
```

O projeto `Shared` é referenciado tanto pela `API` quanto pelo `Client`, garantindo que ambos utilizem os mesmos contratos.

---

## 11. Client — Blazor WebAssembly

### Configuração de HttpClient

```csharp
var apiBaseAddress = builder.Configuration["ApiBaseAddress"] ?? "https://localhost:7070/";
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(apiBaseAddress) });
```

A URL base é configurável via `wwwroot/appsettings.json`.

### Client Services

Cada entidade possui um serviço de cliente que encapsula as chamadas HTTP:

```csharp
public class CategoriaClientService : ICategoriaClientService
{
    private readonly HttpClient _http;
    private const string BaseUrl = "api/categorias";

    public async Task<List<CategoriaDto>> ObterTodasAsync() =>
        await _http.GetFromJsonAsync<List<CategoriaDto>>(BaseUrl) ?? [];

    public async Task<CategoriaDto?> CriarAsync(CreateCategoriaDto dto)
    {
        var response = await _http.PostAsJsonAsync(BaseUrl, dto);
        return response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<CategoriaDto>()
            : null;
    }
    // ... demais métodos
}
```

### Páginas Razor

As páginas seguem o padrão:

- `Pages/{Entidade}/Index.razor` — Listagem com ações (editar, remover, ativar/desativar)
- `Pages/{Entidade}/Form.razor` — Formulário compartilhado de criação/edição

---

## 12. Fluxo de Dados End-to-End

### Exemplo: Criar uma Categoria

```
[Client - Form.razor]
   │  Usuário preenche formulário e clica "Salvar"
   │  CategoriaClientService.CriarAsync(CreateCategoriaDto)
   ▼
[HTTP POST /api/categorias]
   │  Request: { "nome": "Nova Categoria", "descricao": "..." }
   ▼
[API - CategoriasController.Create(dto)]
   │  Chama: ICategoriaService.CriarAsync(dto)
   ▼
[Application - CategoriaService.CriarAsync(dto)]
   │  1. Verifica unicidade: _uow.Categorias.ExisteNomeAsync(dto.Nome)
   │  2. Cria entidade: Categoria.Criar(dto.Nome, dto.Descricao)
   │  3. Persiste: _uow.Categorias.AdicionarAsync(categoria)
   │  4. Commita: _uow.CommitAsync()
   │  5. Mapeia: _mapper.Map<CategoriaDto>(categoria)
   ▼
[Infrastructure - AppDbContext.SaveChangesAsync()]
   │  EF Core persiste no banco
   ▼
[API - CategoriasController]
   │  Retorna: 201 Created + CategoriaDto
   ▼
[Client - Form.razor]
   │  Navega para /categorias (listagem atualizada)
```

---

## 13. Injeção de Dependência

### Registros na API (`Program.cs`)

```csharp
builder.Services.AddApplicationServices();       // Application layer
builder.Services.AddInfrastructureServices(...); // Infrastructure layer
```

### Application Layer (`ApplicationServiceExtensions.cs`)

```csharp
services.AddAutoMapper(cfg => cfg.AddProfile<ApplicationMappingProfile>());
services.AddScoped<ICategoriaService, CategoriaService>();
services.AddScoped<IProdutoService, ProdutoService>();
```

### Infrastructure Layer (`InfrastructureServiceExtensions.cs`)

```csharp
services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase("BlazorExampleDb"));
// OU em produção:
// services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));

services.AddScoped<IUnitOfWork, UnitOfWork>();
```

### Tempo de Vida dos Serviços

| Serviço             | Lifetime                 | Motivo                                  |
| ------------------- | ------------------------ | --------------------------------------- |
| `AppDbContext`      | `Scoped`                 | Um contexto por request HTTP            |
| `IUnitOfWork`       | `Scoped`                 | Vinculado ao ciclo de vida do DbContext |
| `ICategoriaService` | `Scoped`                 | Depende de IUnitOfWork                  |
| `IProdutoService`   | `Scoped`                 | Depende de IUnitOfWork                  |
| `IMapper`           | `Singleton` (AutoMapper) | Perfis são imutáveis após configuração  |

---

## 14. Configuração do Banco de Dados

### Configuração Atual (InMemory — Desenvolvimento)

O projeto utiliza `Microsoft.EntityFrameworkCore.InMemory` para desenvolvimento local. Os dados **não são persistidos** entre reinicializações.

```csharp
// InfrastructureServiceExtensions.cs
services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("BlazorExampleDb"));
```

O método `SeedDatabaseAsync` popula automaticamente o banco com dados iniciais quando está vazio.

### Configuração para SQL Server (Produção)

Veja a [Seção 15](#15-migrações-com-sql-server) para o guia completo de migração.

---

## 15. Migrações com SQL Server

### Pré-requisitos

1. SQL Server instalado (Express, Developer ou Azure SQL)
2. Connection String configurada

### Passo 1 — Instalar pacote do SQL Server

```bash
dotnet add BlazorAssemblyExample.Infrastructure/BlazorAssemblyExample.Infrastructure.csproj package Microsoft.EntityFrameworkCore.SqlServer
dotnet add BlazorAssemblyExample.Infrastructure/BlazorAssemblyExample.Infrastructure.csproj package Microsoft.EntityFrameworkCore.Tools
dotnet add BlazorAssemblyExample.API/BlazorAssemblyExample.API.csproj package Microsoft.EntityFrameworkCore.Design
```

### Passo 2 — Atualizar `appsettings.json`

```json
// BlazorAssemblyExample.API/appsettings.json
{
    "ConnectionStrings": {
        "Default": "Server=localhost;Database=BlazorAssemblyExampleDb;Trusted_Connection=True;TrustServerCertificate=True;"
    }
}
```

Para autenticação por usuário/senha:

```json
"Default": "Server=localhost;Database=BlazorAssemblyExampleDb;User Id=sa;Password=SuaSenha@123;TrustServerCertificate=True;"
```

### Passo 3 — Atualizar `InfrastructureServiceExtensions.cs`

```csharp
public static IServiceCollection AddInfrastructureServices(
    this IServiceCollection services, string? connectionString = null)
{
    // REMOVER InMemory:
    // services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase("..."));

    // ADICIONAR SqlServer:
    services.AddDbContext<AppDbContext>(options =>
        options.UseSqlServer(
            connectionString,
            sqlOptions => sqlOptions.MigrationsAssembly("BlazorAssemblyExample.Infrastructure")
        ));

    services.AddScoped<IUnitOfWork, UnitOfWork.UnitOfWork>();
    return services;
}
```

### Passo 4 — Criar a Migration Inicial

Execute no terminal, na raiz da solution:

```bash
dotnet ef migrations add InitialCreate \
  --project BlazorAssemblyExample.Infrastructure \
  --startup-project BlazorAssemblyExample.API \
  --output-dir Data/Migrations
```

Isso gerará automaticamente arquivos como:

```
BlazorAssemblyExample.Infrastructure/
└── Data/
    └── Migrations/
        ├── 20260303000000_InitialCreate.cs
        ├── 20260303000000_InitialCreate.Designer.cs
        └── AppDbContextModelSnapshot.cs
```

Exemplo do arquivo de migration gerado:

```csharp
public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Categorias",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Nome = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Descricao = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                Ativo = table.Column<bool>(type: "bit", nullable: false),
                CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                AtualizadoEm = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table => table.PrimaryKey("PK_Categorias", x => x.Id)
        );

        migrationBuilder.CreateTable(
            name: "Produtos",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Nome = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                Descricao = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                Preco = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                QuantidadeEmEstoque = table.Column<int>(type: "int", nullable: false),
                Ativo = table.Column<bool>(type: "bit", nullable: false),
                CategoriaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                AtualizadoEm = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Produtos", x => x.Id);
                table.ForeignKey(
                    name: "FK_Produtos_Categorias_CategoriaId",
                    column: x => x.CategoriaId,
                    principalTable: "Categorias",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
            }
        );
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Produtos");
        migrationBuilder.DropTable(name: "Categorias");
    }
}
```

### Passo 5 — Aplicar o Migration ao Banco

```bash
dotnet ef database update \
  --project BlazorAssemblyExample.Infrastructure \
  --startup-project BlazorAssemblyExample.API
```

### Passo 6 — Remover pacote InMemory (opcional)

```bash
dotnet remove BlazorAssemblyExample.Infrastructure/BlazorAssemblyExample.Infrastructure.csproj package Microsoft.EntityFrameworkCore.InMemory
```

### Comandos EF Core Úteis

```bash
# Criar nova migration após mudança de entidade
dotnet ef migrations add NomeDaMigracao \
  --project BlazorAssemblyExample.Infrastructure \
  --startup-project BlazorAssemblyExample.API

# Aplicar migrations pendentes
dotnet ef database update \
  --project BlazorAssemblyExample.Infrastructure \
  --startup-project BlazorAssemblyExample.API

# Reverter para migration específica
dotnet ef database update NomeDaMigracao \
  --project BlazorAssemblyExample.Infrastructure \
  --startup-project BlazorAssemblyExample.API

# Remover última migration (se não foi aplicada)
dotnet ef migrations remove \
  --project BlazorAssemblyExample.Infrastructure \
  --startup-project BlazorAssemblyExample.API

# Listar migrations
dotnet ef migrations list \
  --project BlazorAssemblyExample.Infrastructure \
  --startup-project BlazorAssemblyExample.API
```

---

## 16. Referências de Pacotes NuGet

| Pacote                                        | Projeto             | Versão | Finalidade                      |
| --------------------------------------------- | ------------------- | ------ | ------------------------------- |
| `Microsoft.EntityFrameworkCore`               | Infrastructure, API | 10.0.3 | ORM principal                   |
| `Microsoft.EntityFrameworkCore.InMemory`      | Infrastructure      | 10.0.3 | DB em memória (desenvolvimento) |
| `Microsoft.EntityFrameworkCore.Relational`    | Infrastructure      | 10.0.3 | Suporte relacional base         |
| `Microsoft.EntityFrameworkCore.SqlServer`     | Infrastructure      | 10.x   | Provedor SQL Server (produção)  |
| `Microsoft.EntityFrameworkCore.Design`        | API                 | 10.x   | Ferramentas de migrations       |
| `AutoMapper`                                  | API, Application    | 16.0.0 | Mapeamento objeto-objeto        |
| `Microsoft.AspNetCore.OpenApi`                | API                 | 10.0.2 | Geração OpenAPI                 |
| `Swashbuckle.AspNetCore`                      | API                 | 10.1.4 | Swagger UI                      |
| `Microsoft.AspNetCore.Components.WebAssembly` | Client              | 10.0.2 | Runtime Blazor WASM             |

---

_Documentação técnica gerada em 03/03/2026._
