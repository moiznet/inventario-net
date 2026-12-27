using Inventario.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace Inventario.Api.Controllers;

[ApiController]
[Route("api/pruebas-auth")]
public class PruebasAuthController(ITokenService tokenService) : ControllerBase
{
    [HttpPost("token")]
    public IActionResult Token(string rol = "Vendedor") =>
        Ok(new { token = tokenService.Generar(7, "ana@correo.com", rol) });

    [Authorize]
    [HttpGet("yo")]
    public IActionResult Yo() => Ok(new
    {
        id = User.FindFirst("sub")?.Value,
        email = User.Identity?.Name,
        esAdmin = User.IsInRole("Admin"),
        claims = User.Claims.Select(c => new { c.Type, c.Value }),
    });

    [Authorize(Roles = "Admin")]
    [HttpGet("solo-admin")]
    public IActionResult SoloAdmin() => Ok("Hola, Admin");

    [Authorize(Policy = "CreaPedidos")]
    [HttpGet("crea-pedidos")]
    public IActionResult CreaPedidos() => Ok($"Hola, {User.FindFirst("role")?.Value}: puedes crear pedidos");
}