using LabPedidos.Api.Dados;
using LabPedidos.Api.Repositories;
using LabPedidos.Domain.Entidades;
using LabPedidos.Domain.Enums;
using LabPedidos.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using static LabPedidos.Domain.Exceptions.GlobalException;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<LabPedidosDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("LabPedidos")));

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

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/pedidos", async (IPedidoRepositorio repositorio) =>
{
    var pedidos = await repositorio.ListarAsync();

    return pedidos.Select(pedido => new
    {
        pedido.Id,
        pedido.DentistaId,
        Status = pedido.Status.ToString(),
        pedido.DataEntrada,
        pedido.PrazoEntrega,
        pedido.ValorTotal
    });
});

app.MapGet("/pedidos/{id:guid}", async (Guid id, IPedidoRepositorio repositorio) =>
{
    var pedido = await repositorio.BuscarPorIdAsync(id);

    return pedido is null ? Results.NotFound(new { erro = "Pedido não encontrado." }) : Results.Ok(new
    {
        pedido.Id,
        pedido.DentistaId,
        Status = pedido.Status.ToString(),
        pedido.DataEntrada,
        pedido.PrazoEntrega,
        pedido.ValorTotal
    });
});

app.MapPost("/pedidos", async (CriarPedidoRequest request, IPedidoRepositorio repositorio) =>
{
    try
    {
        var pedido = new Pedido(
            request.DentistaId,
            DateTime.Today,
            request.PrazoEntrega,
            request.Observacoes);

        foreach (var item in request.Itens)
        {
            if (!Enum.TryParse<TipoTrabalho>(item.TipoTrabalho, ignoreCase: true, out var tipoTrabalho))
                return Results.BadRequest(new { erro = $"Tipo de trabalho inválido: {item.TipoTrabalho}" });

            pedido.AdicionarItem(new ItemPedido(tipoTrabalho, item.Quantidade));
        }

        await repositorio.AdicionarAsync(pedido);

        return Results.Created($"/pedidos/{pedido.Id}", new
        {
            pedido.Id,
            pedido.DentistaId,
            Status = pedido.Status.ToString(),
            pedido.DataEntrada,
            pedido.PrazoEntrega,
            pedido.ValorTotal
        });
    }
    catch (DomainException ex)
    {
        return Results.BadRequest(new { erro = ex.Message });
    }
});

app.Run();

public record CriarPedidoRequest(
    Guid DentistaId,
    DateTime PrazoEntrega,
    string? Observacoes,
    List<ItemPedidoRequest> Itens);

public record ItemPedidoRequest(string TipoTrabalho, int Quantidade);