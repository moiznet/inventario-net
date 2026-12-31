namespace Inventario.Api.Models;

public class Pedido
{
    public int Id { get; private set; }
    public int ClienteId { get; private set; }
    public DateTime Fecha { get; private set; }
    public EstadoPedido Estado { get; private set; }

    public Cliente? Cliente { get; private set; }
    public List<DetallePedido> Detalles { get; private set; } = [];
    public int VendedorId { get; private set; }
    public Usuario? Vendedor { get; private set; }

    public decimal Total => Detalles.Sum(d => d.Subtotal);   // siempre calculado en el servidor

    public Pedido(int clienteId,int vendedorId)
    {
        ClienteId = clienteId;
        VendedorId = vendedorId;
        Fecha = DateTime.UtcNow;
        Estado = EstadoPedido.Pendiente;
        
    }

    public void AgregarLinea(Producto producto, int cantidad)
    {
        producto.DescontarStock(cantidad);   // 1. la regla del stock: si no hay, lanza StockInsuficienteException
        Detalles.Add(new DetallePedido(producto.Id, cantidad, producto.Precio));   // 2. guarda el precio de HOY
    }
}