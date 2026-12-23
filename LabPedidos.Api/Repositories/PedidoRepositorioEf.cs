using LabPedidos.Api.Dados;
using LabPedidos.Domain.Entidades;
using LabPedidos.Domain.Enums;
using LabPedidos.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace LabPedidos.Api.Repositories;

public class PedidoRepositorioEf(LabPedidosDbContext context) : IPedidoRepositorio
{
    private readonly LabPedidosDbContext _context = context;

    public async Task AdicionarAsync(Pedido pedido)
    {
        _context.Pedidos.Add(pedido);
        await _context.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<Pedido>> ListarAsync()
    {
        return await _context.Pedidos
            .Include(pedido => pedido.Itens)
            .OrderBy(pedido => pedido.PrazoEntrega)
            .ToListAsync();
    }

    public async Task<Pedido?> BuscarPorIdAsync(Guid id)
    {
        return await _context.Pedidos
            .Include(pedido => pedido.Itens)
            .FirstOrDefaultAsync(pedido => pedido.Id == id);
    }

    public async Task AtualizarAsync(Pedido pedido)
    {
        await _context.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<Pedido>> ListarPorStatusAsync(StatusPedido status)
    {
        return await _context.Pedidos
            .AsNoTracking()
            .Include(pedido => pedido.Itens)
            .Where(pedido => pedido.Status == status)
            .OrderBy(pedido => pedido.PrazoEntrega)
            .ToListAsync();
    }
}
