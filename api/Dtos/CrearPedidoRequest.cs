using System.ComponentModel.DataAnnotations;
namespace Inventario.Api.Dtos;

public record LineaPedidoRequest(
    [Range(1, int.MaxValue)] 
    int ProductoId,

    [Range(1, 1000, ErrorMessage = "La cantidad debe estar entre 1 y 1.000")] 
    int Cantidad
    );

public record CrearPedidoRequest(
    [Range(1, int.MaxValue)] 
    int ClienteId,

    [Required, MinLength(1, ErrorMessage = "El pedido debe tener al menos una línea")] 
    List<LineaPedidoRequest> Lineas
    );