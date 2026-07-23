using EcommerceCleanArch.Domain.Entities;

namespace EcommerceCleanArch.Domain.Interfaces;

public interface IServicoNotificacao
{
    Task EnviarNotificacao(string mensagem, string destinatario);
}

// ✅ Observer Pattern - Interface para observadores de pedido
public interface IObservadorPedido
{
    Task NotificarPedidoCriadoAsync(Pedido pedido);
    Task NotificarPedidoConfirmadoAsync(Pedido pedido);
    Task NotificarPedidoConcluidoAsync(Pedido pedido);
    Task NotificarPedidoCanceladoAsync(Pedido pedido);
}