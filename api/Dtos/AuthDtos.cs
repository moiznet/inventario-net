using System.ComponentModel.DataAnnotations;
namespace Inventario.Api.Dtos;

public record RegistroRequest(
    [Required, EmailAddress, MaxLength(100)] string Email,
    [Required, MinLength(8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres"), MaxLength(100)] string Password);

public record LoginRequest(
    [Required] string Email,
    [Required] string Password);


public record UsuarioResponse(int Id, string Email, string Rol);

public record LoginResponse(string Token, string Email, string Rol);