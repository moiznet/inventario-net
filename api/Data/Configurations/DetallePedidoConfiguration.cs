using Inventario.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Inventario.Api.Data.Configurations;

public class DetallePedidoConfiguration : IEntityTypeConfiguration<DetallePedido>
{
    public void Configure(EntityTypeBuilder<DetallePedido> builder)
    {
        builder.ToTable("DetallePedido", t =>
            t.HasCheckConstraint("CK_DetallePedido_Cantidad", "[Cantidad] > 0"));

        builder.Property(d => d.PrecioUnitario).HasPrecision(18, 2);

        builder.HasOne(d => d.Producto)
               .WithMany()                           // Producto no necesita una lista de detalles
               .HasForeignKey(d => d.ProductoId)
               .OnDelete(DeleteBehavior.Restrict);   // no se borra un producto que ya se vendió

        builder.Ignore(d => d.Subtotal);
    }
}