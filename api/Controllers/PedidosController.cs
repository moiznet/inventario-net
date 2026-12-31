using Inventario.Api.Dtos;
using Inventario.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Inventario.Api.Controllers;


[Authorize(Policy = "CreaPedidos")] 
[ApiController]
[Route("api/pedidos")]
public class PedidosController(IPedidoService pedidoService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<PedidoResponse>> Crear(CrearPedidoRequest request, CancellationToken ct)
    {   
        var vendedorId = int.Parse(User.FindFirst("sub")!.Value);
        var pedido = await pedidoService.CrearAsync(vendedorId, request.ClienteId, request.Lineas, ct);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = pedido.Id }, PedidoResponse.Desde(pedido));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PedidoResponse>> ObtenerPorId(int id, CancellationToken ct)
    {
        var pedido = await pedidoService.ObtenerPorIdAsync(id, ct);
        if (pedido is null)
            return NotFound();

        var usuarioId = int.Parse(User.FindFirst("sub")!.Value);
        if (!User.IsInRole("Admin") && pedido.VendedorId != usuarioId)
            return Forbid();                                        // 👈 403: no es su pedido

    
        return PedidoResponse.Desde(pedido);
    }
}