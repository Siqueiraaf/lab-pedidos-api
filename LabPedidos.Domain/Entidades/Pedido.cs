using LabPedidos.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace LabPedidos.Domain.Entidades;

public class Pedido
{
    private readonly List<ItemPedido> _itens = new();

    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid DentistaId { get; private set; }
    public DateTime DataEntrada { get; private set; }
    public DateTime PrazoEntrega { get; private set; }
    public StatusPedido Status { get; private set; } = StatusPedido.Recebido;
    public string? Observacoes { get; private set; }
    public IReadOnlyCollection<ItemPedido> Itens => _itens.AsReadOnly();
    public decimal ValorTotal => _itens.Sum(itemPedido => itemPedido.ValorTotal);

    public Pedido(Guid dentistaId, DateTime dataEntrada, DateTime prazoEntrega, string? observacoes = null)
    {
        if (prazoEntrega < dataEntrada)
            throw new ArgumentException("Prazo de entrega não pode ser anterior à data de entrada.", nameof(prazoEntrega));

        DentistaId = dentistaId;
        DataEntrada = dataEntrada;
        PrazoEntrega = prazoEntrega;
        Observacoes = observacoes;
    }

    public void AdicionarItem(ItemPedido item)
    {
        if (Status is StatusPedido.Entregue or StatusPedido.Cancelado)
            throw new InvalidOperationException("Não é possível adicionar itens a um pedido entregue ou cancelado.");

        _itens.Add(item);
    }

    public void AlterarStatus(StatusPedido novoStatus)
    {
        if (Status == StatusPedido.Entregue && novoStatus != StatusPedido.Entregue)
            throw new InvalidOperationException("Pedido entregue não volta para produção.");

        Status = novoStatus;
    }
}
