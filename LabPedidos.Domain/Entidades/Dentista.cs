namespace LabPedidos.Domain.Entidades;

public class Dentista
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Nome { get; private set; }
    public string? Cro { get; private set; }
    public string Telefone { get; private set; }
    public string Email { get; private set; }

    public Dentista(string nome, string telefone, string email, string? cro = null)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Nome do dentista é obrigatório.", nameof(nome));

        Nome = nome;
        Telefone = telefone;
        Email = email;
        Cro = cro;
    }
}
