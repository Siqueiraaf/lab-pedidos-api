using LabPedidos.Domain.Enums;
using static LabPedidos.Domain.Exceptions.GlobalException;

namespace LabPedidos.Domain.Entidades;

public class ItemPedido
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public TipoTrabalho TipoTrabalho { get; private set; }
    public int Quantidade { get; private set; }
    public decimal ValorUnitario { get; private set; }

    public decimal ValorTotal => Quantidade * ValorUnitario;

    public ItemPedido(TipoTrabalho tipoTrabalho, int quantidade)
    {
        if (quantidade <= 0)
        { 
            throw new ValidacaoException("Quantidade deve ser maior que zero.");
        }

        TipoTrabalho = tipoTrabalho;
        Quantidade = quantidade;
        ValorUnitario = tipoTrabalho.PrecoBase();
    }
}
