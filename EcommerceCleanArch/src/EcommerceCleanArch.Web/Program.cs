using EcommerceCleanArch.Application.Interfaces;
using EcommerceCleanArch.Application.Services;
using EcommerceCleanArch.Domain.Interfaces;
using EcommerceCleanArch.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// Register domain repositories
builder.Services.AddSingleton<IRepositorioProduto, RepositorioProduto>();
builder.Services.AddSingleton<IRepositorioCliente, RepositorioCliente>();
builder.Services.AddSingleton<IRepositorioPedido, RepositorioPedido>();

// Register application services
builder.Services.AddScoped<IServicoProduto, ServicoProduto>();
builder.Services.AddScoped<IServicoPedido, ServicoPedido>();

// Register notification services if they exist
// builder.Services.AddSingleton<EstrategiaNotificacao>();
// builder.Services.AddScoped<ObservadorNotificacaoPedido>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();
