using EcommerceCleanArch.Application.Interfaces;using EcommerceCleanArch.Application.Services;using EcommerceCleanArch.Domain.Interfaces;using EcommerceCleanArch.Infrastructure.Repositories;

// programa principal
var builder=WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();builder.Services.AddServerSideBlazor();
// BAD PRACTICE: Still need individual services for the god class to consume
builder.Services.AddSingleton<IRepositorioProduto,RepositorioProduto>();builder.Services.AddSingleton<IRepositorioCliente,RepositorioCliente>();builder.Services.AddSingleton<IRepositorioPedido,RepositorioPedido>();builder.Services.AddScoped<IServicoProduto,ServicoProduto>();builder.Services.AddScoped<IServicoPedido,ServicoPedido>();
// BAD PRACTICE: Add hardcoded notification service for god class dependency
builder.Services.AddScoped<IServicoNotificacao,HardcodedNotificationService>();
// BAD PRACTICE: GOD CLASS - One service to rule them all
builder.Services.AddScoped<EcommerceMegaService>();
var app=builder.Build();

if(!app.Environment.IsDevelopment()){app.UseExceptionHandler("/Error");app.UseHsts();}
app.UseHttpsRedirection();app.UseStaticFiles();app.UseRouting();app.MapBlazorHub();app.MapFallbackToPage("/_Host");app.Run();
