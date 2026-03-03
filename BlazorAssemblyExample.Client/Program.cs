using BlazorAssemblyExample.Client;
using BlazorAssemblyExample.Client.Services;
using BlazorAssemblyExample.Client.Services.Interfaces;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// API base address – em produção, altere para a URL real da API
var apiBaseAddress = builder.Configuration["ApiBaseAddress"] ?? "https://localhost:7070/";

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(apiBaseAddress) });

// Serviços do cliente
builder.Services.AddScoped<ICategoriaClientService, CategoriaClientService>();
builder.Services.AddScoped<IProdutoClientService, ProdutoClientService>();

await builder.Build().RunAsync();
