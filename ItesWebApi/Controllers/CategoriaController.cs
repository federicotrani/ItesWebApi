using ItesWebApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ItesWebApi.Controllers;

// https://localhost:7268/api/Categoria
[Route("api/[controller]")]
[ApiController]
public class CategoriaController : ControllerBase
{
    private static readonly List<Categoria> categorias = new List<Categoria>
    {
        new Categoria { Id = 1, Nombre = "Alimentos", Activo = true },
        new Categoria { Id = 2, Nombre = "Electrónica", Activo = true },
        new Categoria { Id = 3, Nombre = "Ropa", Activo = false },
        new Categoria { Id = 4, Nombre = "Generica", Activo = false }
    };

    [HttpGet]
    public IActionResult GetAll()
    {
        try
        {
            return Ok(categorias.Where(c => c.Activo == true ));
        }
        catch (Exception ex)
        {
            // Log the exception (ex) here if needed
            return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while retrieving categories.");

            // return BadRequest("error: " + ex.Message);
        }        
    }

    [HttpGet("{id:int}")]
    public ActionResult<Categoria> GetByID(int id)
    {

        var categoria = categorias.FirstOrDefault(c => c.Id == id);

        if (categoria == null)
        {
            return NotFound();
        }

        return Ok(categoria);
    }

    [HttpPost]
    public IActionResult Create([FromBody] Categoria categoria)
    {
        try
        {
            categorias.Add(categoria);
            return CreatedAtAction(nameof(GetByID), new { id = categoria.Id }, categoria);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, "Ocurrio un error al crear la categoría.");
        }
    }

    [HttpPut("{id:int}")]
    public IActionResult EditarPorId(int id, [FromBody] Categoria categoria)
    {
        if(id==0) { 
            return BadRequest("El ID no puede ser cero.");
        }

        try
        {
            var existingCategoria = categorias.FirstOrDefault(c => c.Id == id);
            
            if (existingCategoria == null)
            {
                return NotFound();
            }

            categorias.Remove(existingCategoria);
            categorias.Add(categoria);

            return Ok(categoria);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, "Ocurrio un error al actualizar la categoría.");
        }
    }

    [HttpDelete("{id:int}")]
    public IActionResult EliminarPorId(int id)
    {
        try
        {
            var existingCategoria = categorias.FirstOrDefault(c => c.Id == id);

            if (existingCategoria == null)
            {
                return NotFound();
            }

            categorias.Remove(existingCategoria);
            return Ok(existingCategoria);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, "Ocurrio un error al eliminar la categoría.");
        }
    }
}
