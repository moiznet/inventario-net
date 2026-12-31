using Inventario.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Inventario.Api.Data.Configurations;

public class PedidoConfiguration : IEntityTypeConfiguration<Pedido>
{
    public void Configure(EntityTypeBuilder<Pedido> builder)
    {
        builder.ToTable("Pedidos");

        builder.Property(p => p.Estado)
               .HasConversion<string>()      // ← guarda "Pendiente", no un 0
               .HasMaxLength(20);

        builder.HasOne(p => p.Cliente)
               .WithMany(c => c.Pedidos)
               .HasForeignKey(p => p.ClienteId)
               .OnDelete(DeleteBehavior.Restrict);   // no se borra un cliente con pedidos

        builder.HasMany(p => p.Detalles)
               .WithOne()
               .HasForeignKey(d => d.PedidoId)
               .OnDelete(DeleteBehavior.Cascade);    // si se borra el pedido, se borran sus líneas

       builder.HasOne(p => p.Vendedor)
              .WithMany()                          // Usuario no necesita una lista de pedidos
              .HasForeignKey(p => p.VendedorId)
              .OnDelete(DeleteBehavior.Restrict);  // no se borra un usuario con pedidos

        builder.Ignore(p => p.Total);
    }
}