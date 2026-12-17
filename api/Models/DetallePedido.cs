namespace Inventario.Api.Models;

public class DetallePedido
{
    public int Id { get; private set; }
    public int PedidoId { get; private set; }
    public int ProductoId { get; private set; }
    public int Cantidad { get; private set; }
    public decimal PrecioUnitario { get; private set; }   // el precio AL MOMENTO de la compra

    public Producto? Producto { get; private set; }

    public decimal Subtotal => Cantidad * PrecioUnitario;   // calculado: no es una columna

    public DetallePedido(int productoId, int cantidad, decimal precioUnitario)
    {
        if (cantidad <= 0)
            throw new ArgumentException("La cantidad debe ser mayor que cero", nameof(cantidad));

        ProductoId = productoId;
        Cantidad = cantidad;
        PrecioUnitario = precioUnitario;
    }
}