namespace Inventario.Api.Services;

public interface ITokenService
{
    string Generar(int usuarioId, string email, string rol);
}