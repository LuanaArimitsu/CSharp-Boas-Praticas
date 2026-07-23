using EcommerceCleanArch.Application.Interfaces;
using EcommerceCleanArch.Application.Services;
using EcommerceCleanArch.Domain.Interfaces;
using EcommerceCleanArch.Infrastructure.Repositories;

// Programa principal configurado com SOLID - versão refatorada
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// ✅ SOLID DIP: Registrando interfaces com suas implementações
builder.Services.AddSingleton<IRepositorioProduto, RepositorioProduto>();
builder.Services.AddSingleton<IRepositorioCliente, RepositorioCliente>();
builder.Services.AddSingleton<IRepositorioPedido, RepositorioPedido>();
builder.Services.AddSingleton<IServicoNotificacao, SimpleNotificationService>();

// ✅ SOLID SRP: Serviços específicos seguindo responsabilidade única
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IOrderService, OrderService>();

// ❌ AINDA DISPONÍVEL: MegaService para comparação educacional
builder.Services.AddScoped<EcommerceMegaService>();
var app=builder.Build();

if(!app.Environment.IsDevelopment()){app.UseExceptionHandler("/Error");app.UseHsts();}
app.UseHttpsRedirection();app.UseStaticFiles();app.UseRouting();app.MapBlazorHub();app.MapFallbackToPage("/_Host");app.Run();
