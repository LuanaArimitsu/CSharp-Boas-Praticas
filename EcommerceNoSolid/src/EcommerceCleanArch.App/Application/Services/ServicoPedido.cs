using EcommerceCleanArch.Application.Interfaces;
using EcommerceCleanArch.Domain.Entities;
using EcommerceCleanArch.Domain.Interfaces;

namespace EcommerceCleanArch.Application.Services;

// ✅ Observer Pattern - Subject (Observable) que gerencia observers
public class ServicoPedido : IServicoPedido
{
    private readonly IRepositorioPedido _repositorioPedido;
    private readonly List<IObservadorPedido> _observadores = new();
    
    public ServicoPedido(IRepositorioPedido repositorioPedido)
    {
        _repositorioPedido = repositorioPedido;
    }
    
    public void AdicionarObservador(IObservadorPedido observador)
    {
        _observadores.Add(observador);
        Console.WriteLine($"Observer adicionado: {observador.GetType().Name}");
    }
    
    public void RemoverObservador(IObservadorPedido observador)
    {
        _observadores.Remove(observador);
        Console.WriteLine($"Observer removido: {observador.GetType().Name}");
    }
    
    private async Task NotificarObservadoresAsync(Func<IObservadorPedido, Task> acao)
    {
        var tarefas = _observadores.Select(acao);
        await Task.WhenAll(tarefas);
    }
    
    public async Task<Pedido> CriarPedidoAsync(Guid clienteId)
    {
        var pedido = new Pedido(clienteId);
        await _repositorioPedido.AdicionarAsync(pedido);
        
        Console.WriteLine($"✅ Pedido {pedido.Id} criado - Notificando {_observadores.Count} observadores");
        
        // Notificar observadores
        await NotificarObservadoresAsync(obs => obs.NotificarPedidoCriadoAsync(pedido));
        
        return pedido;
    }
    
    public async Task ConfirmarPedidoAsync(Guid pedidoId)
    {
        var pedido = await ObterPedidoObrigatorioAsync(pedidoId);
        pedido.ConfirmarPedido();
        await _repositorioPedido.AtualizarAsync(pedido);
        
        Console.WriteLine($"✅ Pedido {pedidoId} confirmado - Notificando {_observadores.Count} observadores");
        
        // Notificar observadores
        await NotificarObservadoresAsync(obs => obs.NotificarPedidoConfirmadoAsync(pedido));
    }
    
    public async Task ConcluirPedidoAsync(Guid pedidoId)
    {
        var pedido = await ObterPedidoObrigatorioAsync(pedidoId);
        pedido.ConcluirPedido();
        await _repositorioPedido.AtualizarAsync(pedido);
        
        Console.WriteLine($"✅ Pedido {pedidoId} concluído - Notificando {_observadores.Count} observadores");
        
        // Notificar observadores
        await NotificarObservadoresAsync(obs => obs.NotificarPedidoConcluidoAsync(pedido));
    }
    
    public async Task CancelarPedidoAsync(Guid pedidoId)
    {
        var pedido = await ObterPedidoObrigatorioAsync(pedidoId);
        pedido.CancelarPedido();
        await _repositorioPedido.AtualizarAsync(pedido);
        
        Console.WriteLine($"✅ Pedido {pedidoId} cancelado - Notificando {_observadores.Count} observadores");
        
        // Notificar observadores
        await NotificarObservadoresAsync(obs => obs.NotificarPedidoCanceladoAsync(pedido));
    }
    
    private async Task<Pedido> ObterPedidoObrigatorioAsync(Guid pedidoId)
    {
        var pedido = await _repositorioPedido.ObterPorIdAsync(pedidoId);
        return pedido ?? throw new InvalidOperationException($"Pedido {pedidoId} não encontrado");
    }
}