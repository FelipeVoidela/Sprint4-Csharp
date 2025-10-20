using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sprint4_c_.Data;
using sprint4_c_.Models;

namespace sprint4_c_.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
    private readonly AppDbContext _db;

    public ClientesController(AppDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Lista clientes com filtros opcionais por nome, email e instituicao, com LINQ.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Cliente>>> Get(
        [FromQuery] string? nome,
        [FromQuery] string? email,
        [FromQuery] int? instituicaoId,
        [FromQuery] string? orderBy = "nome")
    {
        var query = _db.Clientes.AsNoTracking().Include(c => c.Instituicao).AsQueryable();

        if (!string.IsNullOrWhiteSpace(nome))
            query = query.Where(c => EF.Functions.Like(c.Nome, $"%{nome}%"));

        if (!string.IsNullOrWhiteSpace(email))
            query = query.Where(c => c.Email != null && c.Email.Contains(email));

        if (instituicaoId.HasValue)
            query = query.Where(c => c.InstituicaoId == instituicaoId);

        query = orderBy?.ToLower() switch
        {
            "email" => query.OrderBy(c => c.Email),
            "data" or "criadoem" => query.OrderByDescending(c => c.CriadoEm),
            _ => query.OrderBy(c => c.Nome)
        };

        return Ok(await query.ToListAsync());
    }

    /// <summary>
    /// Obtem cliente por id.
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Cliente>> GetById(int id)
    {
        var cliente = await _db.Clientes.Include(c => c.Instituicao).FirstOrDefaultAsync(c => c.Id == id);
        return cliente is null ? NotFound() : Ok(cliente);
    }

    /// <summary>
    /// Cria um cliente.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Cliente>> Post(Cliente cliente)
    {
        var instituicaoExiste = await _db.Instituicoes.AnyAsync(i => i.Id == cliente.InstituicaoId);
        if (!instituicaoExiste)
            return BadRequest("InstituicaoId invalido");

        _db.Clientes.Add(cliente);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = cliente.Id }, cliente);
    }

    /// <summary>
    /// Atualiza um cliente.
    /// </summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, Cliente cliente)
    {
        if (id != cliente.Id) return BadRequest();

        var existe = await _db.Clientes.AnyAsync(c => c.Id == id);
        if (!existe) return NotFound();

        _db.Entry(cliente).State = EntityState.Modified;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>
    /// Remove um cliente.
    /// </summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var cliente = await _db.Clientes.FindAsync(id);
        if (cliente is null) return NotFound();

        _db.Clientes.Remove(cliente);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
