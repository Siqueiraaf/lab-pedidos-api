using LabPedidos.Domain.Entidades;
using LabPedidos.Domain.Enums;
using static LabPedidos.Domain.Exceptions.GlobalException;

var ana = new Dentista("Dra. Ana", "21999990001", "ana@clinica.com", "RJ-12345");
var bruno = new Dentista("Dr. Bruno", "21999990002", "bruno@clinica.com");

Pedido NovoPedido(Dentista dentista, int prazoEmDias, params ItemPedido[] itens)
{
    var pedido = new Pedido(dentista.Id, DateTime.Today, DateTime.Today.AddDays(prazoEmDias));
    
    foreach (var item in itens)
    {
        pedido.AdicionarItem(item);
    }

    return pedido;
}

var pedidos = new List<Pedido>
{
    NovoPedido(ana, 3, new ItemPedido(TipoTrabalho.CoroaZirconia, 1)),
    NovoPedido(ana, 10, new ItemPedido(TipoTrabalho.ProteseTotal, 1), new ItemPedido(TipoTrabalho.ProvaCera, 2)),
    NovoPedido(bruno, 5, new ItemPedido(TipoTrabalho.Implante, 2)),
    NovoPedido(bruno, 20, new ItemPedido(TipoTrabalho.Faceta, 4)),
};

pedidos[2].AlterarStatus(StatusPedido.EmProducao);
pedidos[3].AlterarStatus(StatusPedido.Finalizado);

// Pedidos por status
var emAberto = pedidos
    .Where(pedido => pedido.Status is StatusPedido.Recebido or StatusPedido.EmProducao)
    .OrderBy(pedido => pedido.PrazoEntrega)
    .ToList();

Console.WriteLine($"Pedidos em aberto: {emAberto.Count}");

// Pedidos vencendo nos próximos 7 dias
var vencendo = pedidos
    .Where(pedido => pedido.PrazoEntrega <= DateTime.Today.AddDays(7) && pedido.Status != StatusPedido.Entregue)
    .OrderBy(pedido => pedido.PrazoEntrega)
    .ToList();

Console.WriteLine($"Vencendo em 7 dias: {vencendo.Count}");

// Total por dentista (agrupamento)
var dentistas = new[] { ana, bruno }.ToDictionary(dentista => dentista.Id, dentista => dentista.Nome);

var totalPorDentista = pedidos
    .GroupBy(pedido => pedido.DentistaId)
    .Select(grupo => new { Dentista = dentistas[grupo.Key], Total = grupo.Sum(pedido => pedido.ValorTotal) })
    .OrderByDescending(x => x.Total);

foreach (var linha in totalPorDentista)
{
    Console.WriteLine($"{linha.Dentista}: {linha.Total:C}");
}

// Regra do domínio protegendo você: prazo antes da entrada
try
{
    var invalido = new Pedido(ana.Id, DateTime.Today, DateTime.Today.AddDays(-1));
}
catch (DomainException ex)
{
    Console.WriteLine($"Pedido recusado como esperado: {ex.Message}");
}