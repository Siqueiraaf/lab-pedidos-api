using LabPedidos.Domain.Entidades;
using Microsoft.EntityFrameworkCore;

namespace LabPedidos.Api.Dados;

public class LabPedidosDbContext : DbContext
{
    public LabPedidosDbContext(DbContextOptions<LabPedidosDbContext> options)
        : base(options)
    {
    }

    public DbSet<Dentista> Dentistas => Set<Dentista>();
    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<ItemPedido> ItensPedido => Set<ItemPedido>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Dentista>(entity =>
        {
            entity.HasKey(dentista => dentista.Id);
            entity.Property(dentista => dentista.Nome).IsRequired().HasMaxLength(150);
            entity.Property(dentista => dentista.Cro).HasMaxLength(30);
            entity.Property(dentista => dentista.Telefone).HasMaxLength(30);
            entity.Property(dentista => dentista.Email).HasMaxLength(150);
        });

        modelBuilder.Entity<Pedido>(entity =>
        {
            entity.HasKey(pedido => pedido.Id);
            entity.Property(pedido => pedido.Status).HasConversion<string>().HasMaxLength(30);
            entity.Property(pedido => pedido.Observacoes).HasMaxLength(500);
            entity.Ignore(pedido => pedido.ValorTotal);

            entity.HasMany(pedido => pedido.Itens)
                .WithOne()
                .HasForeignKey("PedidoId")
                .OnDelete(DeleteBehavior.Cascade);

            entity.Metadata
                .FindNavigation(nameof(Pedido.Itens))!
                .SetPropertyAccessMode(PropertyAccessMode.Field);
        });

        modelBuilder.Entity<ItemPedido>(entity =>
        {
            entity.HasKey(itemPedido => itemPedido.Id);
            entity.Property(itemPedido => itemPedido.TipoTrabalho).HasConversion<string>().HasMaxLength(30);
            entity.Property(itemPedido => itemPedido.ValorUnitario).HasColumnType("decimal(18,2)");
            entity.Ignore(itemPedido => itemPedido.ValorTotal);
        });
    }
}