using LabPedidos.Domain.Entidades;
using LabPedidos.Domain.Enums;

namespace LabPedidos.Domain.Repositories;

public interface IPedidoRepositorio
{
    Task AdicionarAsync(Pedido pedido);
    Task<IReadOnlyList<Pedido>> ListarAsync();
    Task<Pedido?> BuscarPorIdAsync(Guid id);
    Task AtualizarAsync(Pedido pedido);
    Task<IReadOnlyList<Pedido>> ListarPorStatusAsync(StatusPedido status);
}
