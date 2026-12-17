namespace Inventario.Api.Models;

using Api.Models;

public class Cliente
{
    public int Id { get; private set; }
    public string Nombre { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;

    public List<Pedido> Pedidos { get; private set; } = [];

    public Cliente(string nombre, string email)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre del cliente es obligatorio", nameof(nombre));
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("El email del cliente es obligatorio", nameof(email));

        Nombre = nombre;
        Email = email;
    }
}