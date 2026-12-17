using Inventario.Api.Models;
namespace Inventario.Api.Dtos;

public record LineaPedidoResponse(int ProductoId, string Producto, int Cantidad, decimal PrecioUnitario, decimal Subtotal);

public record PedidoResponse(int Id, int ClienteId, string Cliente, DateTime Fecha, string Estado,
                             decimal Total, List<LineaPedidoResponse> Lineas)
{
    public static PedidoResponse Desde(Pedido p) => new(
        p.Id,
        p.ClienteId,
        p.Cliente?.Nombre ?? string.Empty,
        p.Fecha,
        p.Estado.ToString(),
        p.Total,
        p.Detalles.Select(d => new LineaPedidoResponse(
            d.ProductoId, d.Producto?.Nombre ?? string.Empty, d.Cantidad, d.PrecioUnitario, d.Subtotal)).ToList());
}