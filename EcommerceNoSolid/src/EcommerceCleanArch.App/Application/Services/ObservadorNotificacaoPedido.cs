using EcommerceCleanArch.Domain.Entities;
using EcommerceCleanArch.Domain.Interfaces;

namespace EcommerceCleanArch.Application.Services;

// ✅ Observer Pattern - Observer concreto para notificações por email
public class ObservadorNotificacaoPedido : IObservadorPedido
{
    private readonly IServicoNotificacao _servicoNotificacao;
    
    public ObservadorNotificacaoPedido(IServicoNotificacao servicoNotificacao)
    {
        _servicoNotificacao = servicoNotificacao;
    }
    
    public async Task NotificarPedidoCriadoAsync(Pedido pedido)
    {
        var mensagem = $"Seu pedido {pedido.Id} foi criado com sucesso!";
        await _servicoNotificacao.EnviarNotificacao(mensagem, "cliente@email.com");
        Console.WriteLine($"Observer: Notificação enviada - Pedido {pedido.Id} criado");
    }
    
    public async Task NotificarPedidoConfirmadoAsync(Pedido pedido)
    {
        var mensagem = $"Seu pedido {pedido.Id} foi confirmado!";
        await _servicoNotificacao.EnviarNotificacao(mensagem, "cliente@email.com");
        Console.WriteLine($"Observer: Notificação enviada - Pedido {pedido.Id} confirmado");
    }
    
    public async Task NotificarPedidoConcluidoAsync(Pedido pedido)
    {
        var mensagem = $"Pedido {pedido.Id} foi concluído!";
        await _servicoNotificacao.EnviarNotificacao(mensagem, "cliente@email.com");
        Console.WriteLine($"Observer: Notificação enviada - Pedido {pedido.Id} concluído");
    }
    
    public async Task NotificarPedidoCanceladoAsync(Pedido pedido)
    {
        var mensagem = $"Pedido {pedido.Id} foi cancelado.";
        await _servicoNotificacao.EnviarNotificacao(mensagem, "cliente@email.com");
        Console.WriteLine($"Observer: Notificação enviada - Pedido {pedido.Id} cancelado");
    }
}