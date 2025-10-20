using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sprint4_c_.Data;
using sprint4_c_.Models;

namespace sprint4_c_.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InstituicoesController : ControllerBase
{
    private readonly AppDbContext _db;

    public InstituicoesController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Instituicao>>> Get([FromQuery] string? nome)
    {
        var query = _db.Instituicoes.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(nome))
            query = query.Where(i => EF.Functions.Like(i.Nome, $"%{nome}%"));
        return Ok(await query.OrderBy(i => i.Nome).ToListAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Instituicao>> GetById(int id)
    {
        var item = await _db.Instituicoes.Include(i => i.Clientes).FirstOrDefaultAsync(i => i.Id == id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<Instituicao>> Post(Instituicao instituicao)
    {
        _db.Instituicoes.Add(instituicao);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = instituicao.Id }, instituicao);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, Instituicao instituicao)
    {
        if (id != instituicao.Id) return BadRequest();
        var existe = await _db.Instituicoes.AnyAsync(i => i.Id == id);
        if (!existe) return NotFound();
        _db.Entry(instituicao).State = EntityState.Modified;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.Instituicoes.FindAsync(id);
        if (item is null) return NotFound();
        _db.Instituicoes.Remove(item);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
