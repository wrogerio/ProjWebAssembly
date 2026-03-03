using BlazorAssemblyExample.Application.DependencyInjection;
using BlazorAssemblyExample.Infrastructure.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// -----------------------------------------------------------------------
// Services
// -----------------------------------------------------------------------
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

// Camada de Aplicação
builder.Services.AddApplicationServices();

// Camada de Infraestrutura (InMemory database – troque a connection string em produção)
builder.Services.AddInfrastructureServices(builder.Configuration.GetConnectionString("Default"));

// CORS – permitir requisições do cliente Blazor
builder.Services.AddCors(options =>
{
    options.AddPolicy("BlazorClient", policy => policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

// -----------------------------------------------------------------------
// Seed
// -----------------------------------------------------------------------
await InfrastructureServiceExtensions.SeedDatabaseAsync(app.Services);

// -----------------------------------------------------------------------
// Middleware pipeline
// -----------------------------------------------------------------------
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/openapi/v1.json", "BlazorAssemblyExample API v1"));
}

app.UseHttpsRedirection();
app.UseCors("BlazorClient");
app.UseAuthorization();
app.MapControllers();

app.Run();
