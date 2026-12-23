using LabPedidos.Api.Dados;
using LabPedidos.Api.Repositories;
using LabPedidos.Domain.Entidades;
using LabPedidos.Domain.Enums;
using LabPedidos.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using static LabPedidos.Domain.Exceptions.GlobalException;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<LabPedidosDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("LabPedidos"))
    .LogTo(Console.WriteLine, LogLevel.Information));

builder.Services.AddScoped<IPedidoRepositorio, PedidoRepositorioEf>();

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/pedidos", async (string? status, IPedidoRepositorio repositorio) =>
{
    if (string.IsNullOrWhiteSpace(status))
    {
        var todos = await repositorio.ListarAsync();
        return Results.Ok(todos);
    }

    if (!Enum.TryParse<StatusPedido>(status, ignoreCase: true, out var statusPedido))
    {
        return Results.BadRequest(new { erro = $"Status inválido: {status}" });
    }

    var filtrados = await repositorio.ListarPorStatusAsync(statusPedido);
    return Results.Ok(filtrados);
});


app.MapPatch("/pedidos/{id:guid}/status", async (Guid id, AlterarStatusRequest request, IPedidoRepositorio repositorio) =>
{
    var pedido = await repositorio.BuscarPorIdAsync(id);

    if (pedido is null)
        return Results.NotFound(new { erro = "Pedido não encontrado." });

    if (!Enum.TryParse<StatusPedido>(request.Status, ignoreCase: true, out var novoStatus))
        return Results.BadRequest(new { erro = $"Status inválido: {request.Status}" });

    try
    {
        pedido.AlterarStatus(novoStatus);
        await repositorio.AtualizarAsync(pedido);
    }
    catch (DomainException ex)
    {
        return Results.BadRequest(new { erro = ex.Message });
    }

    return Results.Ok(new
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

public record AlterarStatusRequest(string Status);