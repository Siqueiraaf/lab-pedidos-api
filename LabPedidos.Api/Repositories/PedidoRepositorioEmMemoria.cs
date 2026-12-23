using LabPedidos.Domain.Entidades;
using LabPedidos.Domain.Enums;
using LabPedidos.Domain.Repositories;

namespace LabPedidos.Api.Repositories;

public class PedidoRepositorioEmMemoria : IPedidoRepositorio
{
    private readonly List<Pedido> _pedidos = new();

    public Task AdicionarAsync(Pedido pedido)
    {
        _pedidos.Add(pedido);
        return Task.CompletedTask;
    }

    public Task AtualizarAsync(Pedido pedido)
    {
        return Task.CompletedTask;
    }

    public Task<Pedido?> BuscarPorIdAsync(Guid id)
    {
        return Task.FromResult(
            _pedidos.FirstOrDefault(pedido => pedido.Id == id)
        );
    }

    public Task<IReadOnlyList<Pedido>> ListarAsync()
    {
        return Task.FromResult<IReadOnlyList<Pedido>>(
            _pedidos.AsReadOnly()
        );
    }
    public Task<IReadOnlyList<Pedido>> ListarPorStatusAsync(StatusPedido status)
    {
        IReadOnlyList<Pedido> filtrados = _pedidos
            .Where(pedido => pedido.Status == status)
            .OrderBy(pedido => pedido.PrazoEntrega)
            .ToList();

        return Task.FromResult(filtrados);
    }
}