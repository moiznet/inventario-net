using Inventario.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Inventario.Api.Data.Configurations;

public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        builder.ToTable("Clientes");

        builder.Property(c => c.Nombre).IsRequired().HasMaxLength(100);
        builder.Property(c => c.Email).IsRequired().HasMaxLength(100);
        builder.HasIndex(c => c.Email).IsUnique();

        builder.HasData(
            new { Id = 1, Nombre = "Ana Gómez", Email = "ana@correo.com" },
            new { Id = 2, Nombre = "Carlos Ruiz", Email = "carlos@correo.com" }
        );
    }
}