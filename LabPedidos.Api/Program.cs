using LabPedidos.Domain.Entidades;
using LabPedidos.Domain.Enums;
using LabPedidos.Domain.Repositories;
using LabPedidos.Api;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IPedidoRepositorio>(_ =>
{
    var repositorio = new PedidoRepositorioEmMemoria();

    var ana = new Dentista("Dra. Ana", "12345", null);
    var pedido = new Pedido(ana.Id, DateTime.Today, DateTime.Today.AddDays(5), null);
    pedido.AdicionarItem(new ItemPedido(TipoTrabalho.CoroaZirconia, 2));
    pedido.AdicionarItem(new ItemPedido(TipoTrabalho.ProvaCera, 1));

    repositorio.AdicionarAsync(pedido).GetAwaiter().GetResult();
    return repositorio;
});

var app = builder.Build();

app.MapGet("/pedidos", async (IPedidoRepositorio repositorio) =>
{
    var pedidos = await repositorio.ListarAsync();

    return pedidos.Select(p => new
    {
        p.Id,
        p.DentistaId,
        Status = p.Status.ToString(),
        p.DataEntrada,
        p.PrazoEntrega,
        p.ValorTotal
    });
});

app.Run();