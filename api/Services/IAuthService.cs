using Inventario.Api.Dtos;
using Inventario.Api.Models;
namespace Inventario.Api.Services;

public interface IAuthService
{
    Task<Usuario?> RegistrarAsync(string email, string password, RolUsuario rol, CancellationToken ct = default);
    Task<LoginResponse?> LoginAsync(string email, string password, CancellationToken ct = default);
}