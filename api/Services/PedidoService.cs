using Inventario.Api.Data;
using Inventario.Api.Dtos;
using Inventario.Api.Models;
using Microsoft.EntityFrameworkCore;
namespace Inventario.Api.Services;

public class PedidoService(AppDbContext db, ILogger<PedidoService> logger) : IPedidoService
{
    public async Task<Pedido> CrearAsync(int vendedorId, int clienteId, List<LineaPedidoRequest> lineas, CancellationToken ct = default)
    {
        // 1. El cliente debe existir
        var cliente = await db.Clientes.FindAsync([clienteId], ct)
            ?? throw new ArgumentException($"El cliente {clienteId} no existe");

        // 2. Traer TODOS los productos del pedido en UNA sola consulta (nada de N+1)
        var ids = lineas.Select(l => l.ProductoId).Distinct().ToList();
        var productos = await db.Productos
            .Where(p => ids.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, ct);

        // 3. Armar el pedido: cada línea descuenta stock y congela el precio
        var pedido = new Pedido(clienteId, vendedorId);
        foreach (var linea in lineas)
        {
            if (!productos.TryGetValue(linea.ProductoId, out var producto))
                throw new ArgumentException($"El producto {linea.ProductoId} no existe");

            pedido.AgregarLinea(producto, linea.Cantidad);   // si no hay stock → StockInsuficienteException
        }

        // 4. UN solo SaveChangesAsync = UNA transacción
        db.Pedidos.Add(pedido);
        await db.SaveChangesAsync(ct);

        logger.LogInformation("Pedido {Id} creado para el cliente {ClienteId}: {Lineas} líneas, total {Total}",
            pedido.Id, clienteId, pedido.Detalles.Count, pedido.Total);
        return pedido;
    }

    public Task<Pedido?> ObtenerPorIdAsync(int id, CancellationToken ct = default) =>
        db.Pedidos
            .AsNoTracking()
            .Include(p => p.Cliente)
            .Include(p => p.Detalles)
                .ThenInclude(d => d.Producto)
            .FirstOrDefaultAsync(p => p.Id == id, ct);
}