using EleicaoBrasilApi.Data;
using EleicaoBrasilApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace EleicaoBrasilApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CandidatosController : ControllerBase
    {
        private readonly AppDbContext _context;
        public CandidatosController(AppDbContext context) => _context = context;

        [HttpGet]
        public IActionResult Get() => Ok(_context.Candidatos.ToList());

        [HttpPost]
        public IActionResult Post(Candidato c)
        {
            if (_context.Candidatos.Any(x => x.Numero == c.Numero))
            {
                return BadRequest("Número já cadastrado");
            }
            _context.Candidatos.Add(c);
            _context.SaveChanges();
            return CreatedAtAction(nameof(Get), new { id = c.Id }, c);
        }   

        [HttpPut("{id}")]
        public IActionResult Put(int id, Candidato c)
        {
            var existing = _context.Candidatos.Find(id);
            if (existing == null) return NotFound();
            existing.Nome = c.Nome;
            existing.Nome = c.ViceNome;
            _context.Candidatos.Update(existing);
            _context.SaveChanges();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var c = _context.Candidatos.Find(id);
            if (c == null) return NotFound();
            _context.Candidatos.Remove(c);
            _context.SaveChanges();
            return NoContent();
        }

        [HttpGet("partido/{nomeDoPartido}")]
        public IActionResult BuscarPorPartido(string nomeDoPartido)
        {
            var candidatos = _context.Candidatos
                .Where(c => c.Partido == nomeDoPartido)
                .ToList();

            return Ok(candidatos);
        }
    }
}