using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiBodegas.Data;
using ApiBodegas.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ApiBodegas.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BodegasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BodegasController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Bodegas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Bodega>>> GetBodegas()
        {
            return await _context.Bodegas.ToListAsync();
        }

        // GET: api/Bodegas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Bodega>> GetBodega(int id)
        {
            var bodega = await _context.Bodegas.FindAsync(id);

            if (bodega == null)
                return NotFound();

            return bodega;
        }

        // POST: api/Bodegas
        [HttpPost]
        public async Task<ActionResult<Bodega>> PostBodega(Bodega bodega)
        {
            _context.Bodegas.Add(bodega);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetBodega), new { id = bodega.IdBodega }, bodega);
        }

        // PUT: api/Bodegas/5
       [HttpPut("{id}")]
public async Task<IActionResult> PutBodega(int id, Bodega bodega)
{
    // Validar que el id del parámetro coincida con el id del cuerpo
    if (id != bodega.IdBodega)
    {
        return BadRequest(new { message = "El ID de la URL no coincide con el ID del cuerpo." });
    }

    var bodegaExistente = await _context.Bodegas.FindAsync(id);
    if (bodegaExistente == null)
    {
        return NotFound(new { message = "No se encontró la bodega con ese ID." });
    }

    // Actualizar campos
    bodegaExistente.Nombre = bodega.Nombre;
    bodegaExistente.Direccion = bodega.Direccion;
    bodegaExistente.Telefono = bodega.Telefono;
    bodegaExistente.Estado = bodega.Estado;
    bodegaExistente.FechaCreacion = bodega.FechaCreacion;

    await _context.SaveChangesAsync();

    return NoContent(); // 204
}

    }
}
