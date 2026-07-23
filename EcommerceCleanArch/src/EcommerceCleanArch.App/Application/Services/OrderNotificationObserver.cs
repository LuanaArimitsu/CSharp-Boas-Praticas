using EcommerceCleanArch.Domain.Interfaces;

namespace EcommerceCleanArch.Application.Services;

public class ObservadorNotificacaoPedido(EstrategiaNotificacao estrategiaNotificacao, IRepositorioCliente repositorioCliente) : IObservadorPedido
{
    private readonly EstrategiaNotificacao _estrategiaNotificacao = estrategiaNotificacao ?? 
        throw new ArgumentNullException(nameof(estrategiaNotificacao));
    private readonly IRepositorioCliente _repositorioCliente = repositorioCliente ?? 
        throw new ArgumentNullException(nameof(repositorioCliente));

    public async Task AoPedidoCriado(Guid pedidoId, Guid clienteId)
    {
        var cliente = await _repositorioCliente.ObterPorIdAsync(clienteId);
        if (cliente is not null)
        {
            await _estrategiaNotificacao.EnviarNotificacao(
                "email", 
                $"Seu pedido {pedidoId} foi criado com sucesso!", 
                cliente.Email.Valor
            );
        }
    }

    public Task AoPedidoConfirmado(Guid pedidoId)
    {
        Console.WriteLine($"Observer: Pedido {pedidoId} foi confirmado");
        return Task.CompletedTask;
    }

    public Task AoPedidoConcluido(Guid pedidoId)
    {
        Console.WriteLine($"Observer: Pedido {pedidoId} foi concluído");
        return Task.CompletedTask;
    }

    public Task AoPedidoCancelado(Guid pedidoId)
    {
        Console.WriteLine($"Observer: Pedido {pedidoId} foi cancelado");
        return Task.CompletedTask;
    }
}