namespace Inventario.Api.Models;

public class Usuario
{

   public int Id { get; private set; }
   public string Email { get; private set; } = string.Empty; 
   public string PasswordHash { get; private set; } = string.Empty;
    public RolUsuario Rol { get; private set; }

    public Usuario(string email, RolUsuario rol)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("El email es obligatorio", nameof(email));

        Email = email;
        Rol = rol;
    }

    public void CambiarPasswordHash(string Hash) => PasswordHash = Hash;
        
        
}

