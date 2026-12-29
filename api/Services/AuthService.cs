using Inventario.Api.Data;
using Inventario.Api.Dtos;
using Inventario.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
namespace Inventario.Api.Services;

public class AuthService(AppDbContext db, IPasswordHasher<Usuario> hasher, ITokenService tokenService) : IAuthService
{
    public async Task<Usuario?> RegistrarAsync(string email, string password, RolUsuario rol, CancellationToken ct = default)
    {
        email = Normalizar(email);
        if (await db.Usuarios.AnyAsync(u => u.Email == email, ct))
            return null;                                              // el email ya existe

        var usuario = new Usuario(email, rol);
        usuario.CambiarPasswordHash(hasher.HashPassword(usuario, password));

        db.Usuarios.Add(usuario);
        await db.SaveChangesAsync(ct);
        return usuario;
    }

    public async Task<LoginResponse?> LoginAsync(string email, string password, CancellationToken ct = default)
    {
        email = Normalizar(email);
        var usuario = await db.Usuarios.FirstOrDefaultAsync(u => u.Email == email, ct);   // rastreado: quizá lo actualicemos
        if (usuario is null)
            return null;

        var resultado = hasher.VerifyHashedPassword(usuario, usuario.PasswordHash, password);
        if (resultado == PasswordVerificationResult.Failed)
            return null;

        if (resultado == PasswordVerificationResult.SuccessRehashNeeded)
        {
            usuario.CambiarPasswordHash(hasher.HashPassword(usuario, password));   // hash con el algoritmo actual
            await db.SaveChangesAsync(ct);
        }

        var rol = usuario.Rol.ToString();
        return new LoginResponse(tokenService.Generar(usuario.Id, usuario.Email, rol), usuario.Email, rol);
    }

    private static string Normalizar(string email) => email.Trim().ToLowerInvariant();
}