using ToyStore.Data;
using ToyStore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ToyStore.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BrinquedosController : ControllerBase
    {
        private readonly AppDbContext _db;

        public BrinquedosController(AppDbContext db) => _db = db;

        // GET http://localhost:5262/brinquedos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Brinquedo>>> GetAll()
        {
            var itens = await _db.Brinquedos.AsNoTracking().ToListAsync();
            return Ok(itens);
        }

        // GET http://localhost:5262/brinquedos{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Brinquedo>> GetById(int id)
        {
            var item = await _db.Brinquedos.AsNoTracking()
                                           .SingleOrDefaultAsync(b => b.Id_brinquedo == id);
            if (item is null) return NotFound();
            return Ok(item);
        }

        // POST http://localhost:5262/brinquedos
        [HttpPost]
        public async Task<ActionResult<Brinquedo>> Create([FromBody] Brinquedo dto)
        {
            // Ignorar Id vindo no body (se vier)
            dto.Id_brinquedo = 0;

            _db.Brinquedos.Add(dto);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = dto.Id_brinquedo }, dto);
        }

        // PUT http://localhost:5262/brinquedos/{id}
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Brinquedo dto)
        {
            if (id <= 0) return BadRequest("Id inválido.");

            var existente = await _db.Brinquedos.SingleOrDefaultAsync(b => b.Id_brinquedo == id);
            if (existente is null) return NotFound();

            // Atualiza campos
            existente.Nome_brinquedo = dto.Nome_brinquedo;
            existente.Tipo_brinquedo = dto.Tipo_brinquedo;
            existente.Classificacao = dto.Classificacao;
            existente.Tamanho = dto.Tamanho;
            existente.Preco = dto.Preco;

            await _db.SaveChangesAsync();
            return NoContent();
        }

        // DELETE http://localhost:5262/brinquedos/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existente = await _db.Brinquedos.SingleOrDefaultAsync(b => b.Id_brinquedo == id);
            if (existente is null) return NotFound();

            _db.Brinquedos.Remove(existente);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
