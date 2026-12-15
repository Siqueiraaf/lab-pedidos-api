namespace LabPedidos.Domain.Entidades;

public class ItemPedido
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string TipoTrabalho { get; private set; }
    public int Quantidade { get; private set; }
    public decimal ValorUnitario { get; private set; }

    public decimal ValorTotal => Quantidade * ValorUnitario;

    public ItemPedido(string tipoTrabalho, int quantidade, decimal valorUnitario)
    {
        if (quantidade <= 0)
            throw new ArgumentException("Quantidade deve ser maior que zero.", nameof(quantidade));

        if (valorUnitario < 0)
            throw new ArgumentException("Valor não pode ser negativo.", nameof(valorUnitario));

        TipoTrabalho = tipoTrabalho;
        Quantidade = quantidade;
        ValorUnitario = valorUnitario;
    }
}
