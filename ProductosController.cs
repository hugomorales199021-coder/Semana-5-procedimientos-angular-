using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ProductosController : ControllerBase
{
    public class Producto
    {
        public int Id { get; set; }
        [Required] public string Nombre { get; set; } = string.Empty;
        [Range(0.01, 100000)] public decimal Precio { get; set; }
        [Range(0, 10000)] public int Stock { get; set; }
    }

    // Simulación de base de datos en memoria (reemplazar por DbContext / Repositorio en capas)
    private static readonly List<Producto> _productos = new()
    {
        new Producto { Id = 1, Nombre = "Laptop Dell XPS", Precio = 1250.00m, Stock = 10 },
        new Producto { Id = 2, Nombre = "Monitor LG 27\"", Precio = 320.50m, Stock = 15 }
    };

    [HttpGet]
    public ActionResult<IEnumerable<Producto>> GetAll()
    {
        return Ok(_productos);
    }

    [HttpPost]
    [ValidateAntiForgeryToken] // Valida la cabecera X-XSRF-TOKEN
    public ActionResult<Producto> Create([FromBody] Producto nuevoProducto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        nuevoProducto.Id = _productos.Any() ? _productos.Max(p => p.Id) + 1 : 1;
        _productos.Add(nuevoProducto);

        return CreatedAtAction(nameof(GetAll), new { id = nuevoProducto.Id }, nuevoProducto);
    }
}
