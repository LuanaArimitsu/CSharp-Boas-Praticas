using EcommerceCleanArch.Domain.Entities;
using EcommerceCleanArch.Domain.Interfaces;

namespace EcommerceCleanArch.Application.Services;

// ✅ Observer Pattern - Observer concreto para auditoria
public class ObservadorAuditoriaPedido : IObservadorPedido
{
    public async Task NotificarPedidoCriadoAsync(Pedido pedido)
    {
        await LogarEventoAsync($"PEDIDO_CRIADO: {pedido.Id} - Cliente: {pedido.ClienteId}");
    }
    
    public async Task NotificarPedidoConfirmadoAsync(Pedido pedido)
    {
        await LogarEventoAsync($"PEDIDO_CONFIRMADO: {pedido.Id} - Total: {pedido.ValorTotal}");
    }
    
    public async Task NotificarPedidoConcluidoAsync(Pedido pedido)
    {
        await LogarEventoAsync($"PEDIDO_CONCLUIDO: {pedido.Id} - Data: {DateTime.UtcNow}");
    }
    
    public async Task NotificarPedidoCanceladoAsync(Pedido pedido)
    {
        await LogarEventoAsync($"PEDIDO_CANCELADO: {pedido.Id} - Motivo: Solicitação do cliente");
    }
    
    private async Task LogarEventoAsync(string evento)
    {
        Console.WriteLine($"[AUDITORIA] {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} - {evento}");
        await Task.CompletedTask;
    }
}