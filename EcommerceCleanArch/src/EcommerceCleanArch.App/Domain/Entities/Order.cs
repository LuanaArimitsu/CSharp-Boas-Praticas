using EcommerceCleanArch.Domain.ValueObjects;

namespace EcommerceCleanArch.Domain.Entities;

public class Pedido
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid ClienteId { get; private set; }
    public List<ItemPedido> Itens { get; private set; }
    public StatusPedido Status { get; private set; }
    public Dinheiro ValorTotal { get; private set; }
    public DateTime CriadoEm { get; private set; } = DateTime.UtcNow;
    public DateTime? ConcluidoEm { get; private set; }

    public Pedido(Guid clienteId)
    {
        ClienteId = clienteId;
        Itens = new List<ItemPedido>();
        Status = StatusPedido.Pendente;
        ValorTotal = new Dinheiro(0);
    }

    public void AdicionarItem(Produto produto, int quantidade)
    {
        ArgumentNullException.ThrowIfNull(produto, nameof(produto));
        
        if (quantidade <= 0)
            throw new ArgumentException("Quantidade deve ser maior que zero", nameof(quantidade));

        if (!produto.EstaDisponivel(quantidade))
            throw new InvalidOperationException($"Produto {produto.Nome} não está disponível na quantidade solicitada");

        var itemExistente = Itens.FirstOrDefault(i => i.ProdutoId == produto.Id);
        
        if (itemExistente is not null)
            itemExistente.AtualizarQuantidade(itemExistente.Quantidade + quantidade);
        else
            Itens.Add(new ItemPedido(produto.Id, produto.Nome, produto.Preco, quantidade));

        CalcularTotal();
    }

    public void RemoverItem(Guid produtoId)
    {
        var item = Itens.FirstOrDefault(i => i.ProdutoId == produtoId);
        if (item is not null)
        {
            Itens.Remove(item);
            CalcularTotal();
        }
    }

    public void ConfirmarPedido()
    {
        if (Itens.Count == 0)
            throw new InvalidOperationException("Não é possível confirmar pedido sem itens");

        Status = StatusPedido.Confirmado;
    }

    public void ConcluirPedido()
    {
        if (Status != StatusPedido.Confirmado)
            throw new InvalidOperationException("Pedido deve estar confirmado antes da conclusão");

        Status = StatusPedido.Concluido;
        ConcluidoEm = DateTime.UtcNow;
    }

    public void CancelarPedido()
    {
        if (Status == StatusPedido.Concluido)
            throw new InvalidOperationException("Não é possível cancelar pedido concluído");

        Status = StatusPedido.Cancelado;
    }

    private void CalcularTotal()
    {
        var total = Itens.Sum(item => item.PrecoUnitario.Quantia * item.Quantidade);
        ValorTotal = new Dinheiro(total, ValorTotal.Moeda);
    }
}

public class ItemPedido
{
    public Guid ProdutoId { get; private set; }
    public string NomeProduto { get; private set; }
    public Dinheiro PrecoUnitario { get; private set; }
    public int Quantidade { get; private set; }
    public Dinheiro PrecoTotal { get; private set; }

    public ItemPedido(Guid produtoId, string nomeProduto, Dinheiro precoUnitario, int quantidade)
    {
        ProdutoId = produtoId;
        NomeProduto = nomeProduto ?? throw new ArgumentNullException(nameof(nomeProduto));
        PrecoUnitario = precoUnitario ?? throw new ArgumentNullException(nameof(precoUnitario));
        Quantidade = quantidade;
        PrecoTotal = precoUnitario * quantidade;
    }

    public void AtualizarQuantidade(int novaQuantidade)
    {
        if (novaQuantidade <= 0)
            throw new ArgumentException("Quantidade deve ser maior que zero", nameof(novaQuantidade));

        Quantidade = novaQuantidade;
        PrecoTotal = PrecoUnitario * novaQuantidade;
    }
}

public enum StatusPedido
{
    Pendente,
    Confirmado,
    Concluido,
    Cancelado
}