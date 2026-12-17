using Inventario.Api.Dtos;
using Inventario.Api.Services;
using Microsoft.AspNetCore.Mvc;
namespace Inventario.Api.Controllers;

[ApiController]
[Route("api/pedidos")]
public class PedidosController(IPedidoService pedidoService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<PedidoResponse>> Crear(CrearPedidoRequest request, CancellationToken ct)
    {
        var pedido = await pedidoService.CrearAsync(request.ClienteId, request.Lineas, ct);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = pedido.Id }, PedidoResponse.Desde(pedido));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PedidoResponse>> ObtenerPorId(int id, CancellationToken ct)
    {
        var pedido = await pedidoService.ObtenerPorIdAsync(id, ct);
        if (pedido is null)
            return NotFound();
        return PedidoResponse.Desde(pedido);
    }
}