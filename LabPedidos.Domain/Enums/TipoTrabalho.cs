namespace LabPedidos.Domain.Enums;

public enum TipoTrabalho
{
    CoroaZirconia,
    ProteseTotal,
    ProvaCera,
    Implante,
    Faceta
}

public static class TipoTrabalhoExtensions
{
    public static decimal PrecoBase(this TipoTrabalho tipo) => tipo switch
    {
        TipoTrabalho.CoroaZirconia => 450m,
        TipoTrabalho.ProteseTotal => 900m,
        TipoTrabalho.ProvaCera => 80m,
        TipoTrabalho.Implante => 600m,
        TipoTrabalho.Faceta => 350m,
        _ => throw new ArgumentOutOfRangeException(nameof(tipo), tipo, "Tipo de trabalho sem preço definido.")
    };

    public static string Descricao(this TipoTrabalho tipo) => tipo switch
    {
        TipoTrabalho.CoroaZirconia => "Coroa de zircônia",
        TipoTrabalho.ProteseTotal => "Prótese total",
        TipoTrabalho.ProvaCera => "Prova de cera",
        TipoTrabalho.Implante => "Implante",
        TipoTrabalho.Faceta => "Faceta",
        _ => tipo.ToString()
    };
}
