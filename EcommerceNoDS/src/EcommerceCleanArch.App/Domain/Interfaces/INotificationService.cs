namespace EcommerceCleanArch.Domain.Interfaces;

public interface IServicoNotificacao
{
    Task EnviarNotificacao(string mensagem, string destinatario);
}

public interface IObservadorPedido
{
    Task AoPedidoCriado(Guid pedidoId, Guid clienteId);
    Task AoPedidoConfirmado(Guid pedidoId);
    Task AoPedidoConcluido(Guid pedidoId);
    Task AoPedidoCancelado(Guid pedidoId);
}