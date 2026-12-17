namespace Inventario.Api.Dtos;

public class ReporteCategoria
{
    public int CategoriaId { get; init; }
    public string Categoria { get; init; } = string.Empty;
    public int Productos { get; init; }
    public decimal ValorInventario { get; init; }
}