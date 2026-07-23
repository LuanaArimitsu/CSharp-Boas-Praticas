using EcommerceCleanArch.Application.Services;
using EcommerceCleanArch.Infrastructure.Repositories;

// programa principal - configurado para usar APENAS classe concreta (❌ VIOLA SOLID EXTREMAMENTE)
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// ❌ VIOLAÇÃO DIP: Registrando classes concretas ao invés de interfaces
builder.Services.AddSingleton<RepositorioProduto>();
builder.Services.AddSingleton<RepositorioCliente>();
builder.Services.AddSingleton<RepositorioPedido>();
builder.Services.AddSingleton<SimpleNotificationService>();

// ❌ VIOLAÇÃO SRP + ACOPLAMENTO EXTREMO: MegaService com dependências hardcoded
// NOTA: Esta configuração irá QUEBRAR quando o constructor do EcommerceMegaService for alterado no tutorial
// Instantiação direta com tipos específicos que devem coincidir EXATAMENTE com o constructor
builder.Services.AddScoped<EcommerceMegaService>(provider =>
    new EcommerceMegaService(
        new RepositorioProduto(),
        new RepositorioPedido(), 
        new RepositorioCliente(),
        new SimpleNotificationService()
    ));
var app=builder.Build();

if(!app.Environment.IsDevelopment()){app.UseExceptionHandler("/Error");app.UseHsts();}
app.UseHttpsRedirection();app.UseStaticFiles();app.UseRouting();app.MapBlazorHub();app.MapFallbackToPage("/_Host");app.Run();
