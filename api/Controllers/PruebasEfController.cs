using Inventario.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Inventario.Api.Models;
using Inventario.Api.Dtos;
using Dapper;  

namespace Inventario.Api.Controllers;

[ApiController]
[Route("api/pruebas-ef")]
public class PruebasEfController(AppDbContext db) : ControllerBase
{
    // 1. Productos con stock, del más barato al más caro
    [HttpGet("con-stock")]
    public async Task<IActionResult> ConStock()
    {
        var productos = await db.Productos
            .Where(p => p.Stock > 0)
            .OrderBy(p => p.Precio)
            .ToListAsync();
        return Ok(productos);
    }

    // 2. Buscar por nombre
    [HttpGet("buscar")]
    public async Task<IActionResult> Buscar(string texto)
    {
        var productos = await db.Productos
            .Where(p => p.Nombre.Contains(texto))
            .ToListAsync();
        return Ok(productos);
    }

    // 3. resumen
    [HttpGet("resumen")]
    public async Task<IActionResult> Resumen()
    {
        var resumen = await db.Productos
            .GroupBy(p => 1) // Agrupa todos los registros en un solo bloque (toda la tabla)
            .Select(g => new 
            { 
                total = g.Count(), // Cuenta cuántos registros tiene ese bloque (toda la tabla)
                agotados = g.Count(p => p.Stock == 0),// Cuenta cuántos registros tienen stock = 0 
                preciomaximo = g.Max(p => p.Precio)
            })
            .ToListAsync();   
            return Ok(resumen);
    }

    [HttpGet("estados/{id}")]
    public async Task<IActionResult> EstadosChangeTracker(int id, CancellationToken ct)
    {
        var producto = await db.Productos.FindAsync([id], ct);
        if (producto is null)
            return NotFound();

        var estados = new List<string>();
        estados.Add($"Después de leer: {db.Entry(producto).State}");

        producto.DescontarStock(1);
        estados.Add($"Después de DescontarStock: {db.Entry(producto).State}");

        var nueva = new Categoria("Categoría de prueba");
        db.Categorias.Add(nueva);
        estados.Add($"Categoría nueva después de Add: {db.Entry(nueva).State}");

        db.Productos.Remove(producto);
        estados.Add($"Después de Remove: {db.Entry(producto).State}");

        // Ojo: NO llamamos a SaveChangesAsync → nada de esto llega a la base
        return Ok(estados);
    }

    [HttpPost("transaccion")]
    public async Task<IActionResult> CrearCategoriaConProducto(bool fallar, CancellationToken ct)
    {
        await using var transaccion = await db.Database.BeginTransactionAsync(ct);
        try
        {
            var categoria = new Categoria($"Transacción {DateTime.Now:HHmmss}");
            db.Categorias.Add(categoria);
            await db.SaveChangesAsync(ct);          // 1.er guardado: la categoría ya tiene Id

            var precio = fallar ? 0m : 10_000m;     // precio 0 → viola el CHECK de la base
            db.Productos.Add(new Producto("Producto de la transacción", precio, 5, categoria.Id));
            await db.SaveChangesAsync(ct);          // 2.º guardado

            await transaccion.CommitAsync(ct);      // ✅ los dos quedan
            return Ok(new { categoria.Id, categoria.Nombre });
        }
        catch
        {
            await transaccion.RollbackAsync(CancellationToken.None);    // CancellationToken.None: si el cliente se desconectó, ct ya está cancelado,  y el rollback no debe cancelarse
            throw;                                  // el GlobalExceptionHandler responde
        }
    }

    [HttpPost("concurrencia/{id}")]
    public async Task<IActionResult> SimularConcurrencia(int id, [FromServices] DbContextOptions<AppDbContext> opciones, CancellationToken ct)
    {
        // Vendedor A: el DbContext normal de esta petición
        var productoA = await db.Productos.FindAsync([id], ct);
        if (productoA is null)
            return NotFound();

        // Vendedor B: OTRO DbContext, como si fuera otra petición al mismo tiempo
        await using (var dbB = new AppDbContext(opciones))
        {
            var productoB = await dbB.Productos.FindAsync([id], ct);
            productoB!.DescontarStock(1);
            await dbB.SaveChangesAsync(ct);     // B vende 1 y guarda PRIMERO
        }

        productoA.DescontarStock(1);            // A todavía tiene el stock que leyó antes
        await db.SaveChangesAsync(ct);          // A vende 1 y guarda DESPUÉS
        return Ok(new { stockSegunA = productoA.Stock });
    }

    [HttpGet("reporte/linq")]
    public async Task<IActionResult> ReporteLinq(int minimo, CancellationToken ct)
    {
        var reporte = await db.Categorias
            .Select(c => new ReporteCategoria
            {
                CategoriaId = c.Id,
                Categoria = c.Nombre,
                Productos = c.Productos.Count(),
                ValorInventario = c.Productos.Sum(p => p.Precio * p.Stock)
            })
            .Where(r => r.Productos >= minimo)
            .OrderByDescending(r => r.ValorInventario)
            .ToListAsync(ct);

        return Ok(reporte);
    }

    [HttpGet("reporte/sql")]
    public async Task<IActionResult> ReporteSql(int minimo, CancellationToken ct)
    {
        var reporte = await db.Database.SqlQuery<ReporteCategoria>($"""
            SELECT c.Id AS CategoriaId, c.Nombre AS Categoria,
                COUNT(p.Id) AS Productos,
                ISNULL(SUM(p.Precio * p.Stock), 0) AS ValorInventario
            FROM Categorias c
            LEFT JOIN Productos p ON p.CategoriaId = c.Id
            GROUP BY c.Id, c.Nombre
            HAVING COUNT(p.Id) >= {minimo}
            """)
            .OrderByDescending(r => r.ValorInventario)
            .ToListAsync(ct);

        return Ok(reporte);
    }

    [HttpGet("reporte/dapper")]
    public async Task<IActionResult> ReporteDapper(int minimo, CancellationToken ct)
    {
        const string sql = """
            SELECT c.Id AS CategoriaId, c.Nombre AS Categoria,
                COUNT(p.Id) AS Productos,
                ISNULL(SUM(p.Precio * p.Stock), 0) AS ValorInventario
            FROM Categorias c
            LEFT JOIN Productos p ON p.CategoriaId = c.Id
            GROUP BY c.Id, c.Nombre
            HAVING COUNT(p.Id) >= @Minimo
            ORDER BY ValorInventario DESC
            """;

        var conexion = db.Database.GetDbConnection();   // la misma conexión de EF Core
        var reporte = await conexion.QueryAsync<ReporteCategoria>(
            new CommandDefinition(sql, new { Minimo = minimo }, cancellationToken: ct));

        return Ok(reporte);
    }

    
}
        

 