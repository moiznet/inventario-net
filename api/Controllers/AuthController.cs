using Inventario.Api.Dtos;
using Inventario.Api.Models;
using Inventario.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace Inventario.Api.Controllers;

[ApiController]
[Route("api/auth")]
[AllowAnonymous]
public class AuthController(IAuthService authService) : ControllerBase
{
    [HttpPost("registro")]
    public async Task<ActionResult<UsuarioResponse>> Registro(RegistroRequest request, CancellationToken ct)
    {
        var usuario = await authService.RegistrarAsync(request.Email, request.Password, RolUsuario.Vendedor, ct);
        if (usuario is null)
            return Conflict(new ProblemDetails { Title = "El email ya está registrado" });

        return StatusCode(StatusCodes.Status201Created,
            new UsuarioResponse(usuario.Id, usuario.Email, usuario.Rol.ToString()));
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request, CancellationToken ct)
    {
        var respuesta = await authService.LoginAsync(request.Email, request.Password, ct);
        if (respuesta is null)
            return Unauthorized(new ProblemDetails { Title = "Email o contraseña incorrectos" });

        return respuesta;
    }
}