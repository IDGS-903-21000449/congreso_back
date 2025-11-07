using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongresoTicsBackend.Data;
using CongresoTicsBackend.Models;

namespace CongresoTicsBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ParticipantesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ParticipantesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [HttpGet("/api/listado")]
        public async Task<ActionResult<IEnumerable<Participante>>> GetParticipantes(
            [FromQuery(Name = "search")] string? search, 
            [FromQuery(Name = "q")] string? q            
        )
        {
            var termino = !string.IsNullOrWhiteSpace(search) ? search : q;

            var query = _context.Participantes.AsQueryable();

            if (!string.IsNullOrWhiteSpace(termino))
            {
                var filtro = termino.ToLower();

                query = query.Where(p =>
                    (p.Nombre + " " + p.Apellidos).ToLower().Contains(filtro)
                );
            }

            var result = await query.ToListAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        [HttpGet("/api/participante/{id}")]
        public async Task<ActionResult<Participante>> GetParticipante(int id)
        {
            var participante = await _context.Participantes.FindAsync(id);

            if (participante == null)
            {
                return NotFound();
            }

            return participante;
        }

        [HttpPost]
        [HttpPost("/api/registro")]
        public async Task<ActionResult<Participante>> PostParticipante(Participante participante)
        {
            _context.Participantes.Add(participante);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetParticipante), new { id = participante.Id }, participante);
        }
    }
}
