using LAB8_DIEGO_API_C06225.Data;
using LAB8_DIEGO_API_C06225.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LAB8_DIEGO_API_C06225.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PersonaController : ControllerBase
{
    private readonly ContactosDbContext _context;

    public PersonaController(ContactosDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Persona>>> ObtenerPersonas()
    {
        var personas = await _context.Persona
            .OrderBy(persona => persona.Id)
            .ToListAsync();

        return Ok(personas);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Persona>> ObtenerPersonaPorId(int id)
    {
        var persona = await _context.Persona.FindAsync(id);

        if (persona is null)
        {
            return NotFound();
        }

        return Ok(persona);
    }

    [HttpPost]
    public async Task<ActionResult<Persona>> CrearPersona(Persona persona)
    {
        _context.Persona.Add(persona);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(ObtenerPersonaPorId), new { id = persona.Id }, persona);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> ActualizarPersona(int id, Persona persona)
    {
        if (id != persona.Id)
        {
            return BadRequest();
        }

        _context.Entry(persona).State = EntityState.Modified;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> EliminarPersona(int id)
    {
        var persona = await _context.Persona.FindAsync(id);

        if (persona is null)
        {
            return NotFound();
        }

        _context.Persona.Remove(persona);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
