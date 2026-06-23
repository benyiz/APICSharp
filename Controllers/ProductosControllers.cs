using Microsoft.AspNetCore.Mvc;

namespace MiPrimeraAPI.Controllers;

public class Producto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public decimal Precio { get; set; }
}

public class CrearProductoDto
{
    public string Nombre { get; set; } = string.Empty;
    public decimal Precio { get; set; }
}

[ApiController]
[Route("api/[controller]")]
public class ProductosController : ControllerBase
{
    private static List<Producto> _productos = new()
    {
        new Producto { Id = 1, Nombre = "Laptop", Precio = 1500 },
        new Producto { Id = 2, Nombre = "Mouse", Precio = 25 },
        new Producto { Id = 3, Nombre = "Teclado", Precio = 75 },
    };

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_productos);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var producto = _productos.FirstOrDefault(p => p.Id == id);
        if (producto == null)
            return NotFound();

        return Ok(producto);
    }

    [HttpPost]
    public IActionResult Create(CrearProductoDto dto)
    {
        var producto = new Producto
        {
            Id = _productos.Max(p => p.Id) + 1,
            Nombre = dto.Nombre,
            Precio = dto.Precio
        };
        _productos.Add(producto);
        return CreatedAtAction(nameof(GetById), new { id = producto.Id }, producto);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, Producto producto)
    {
        var existente = _productos.FirstOrDefault(p => p.Id == id);
        if (existente == null)
            return NotFound();

        existente.Nombre = producto.Nombre;
        existente.Precio = producto.Precio;
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var producto = _productos.FirstOrDefault(p => p.Id == id);
        if (producto == null)
            return NotFound();

        _productos.Remove(producto);
        return NoContent();
    }
}