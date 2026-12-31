using Inventario.Api.Dtos;
using Inventario.Api.Models;
namespace Inventario.Api.Services;

public interface IPedidoService
{
    Task<Pedido> CrearAsync(int vendedorId, int clienteId, List<LineaPedidoRequest> lineas, CancellationToken ct = default);
    Task<Pedido?> ObtenerPorIdAsync(int id, CancellationToken ct = default);
}