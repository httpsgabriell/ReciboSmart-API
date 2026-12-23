using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReciboSmart.API.Data;
using ReciboSmart.API.Models;

namespace ReciboSmart.API.Controllers
{
    // Este Route define que o link da API será http://localhost:xxxx/api/recibos
    [Route("api/[controller]")]
    [ApiController]
    public class RecibosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RecibosController(AppDbContext context)
        {
            _context = context;
        }

        // 1. LER RECIBOS (Equivalente ao GET do pdf do professor)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Recibo>>> GetRecibos()
        {
            return await _context.Recibos.ToListAsync();
        }

        // 2. GUARDAR NOVO RECIBO (Equivalente ao POST do pdf do professor)
        [HttpPost]
        public async Task<ActionResult<Recibo>> PostRecibo(Recibo recibo)
        {
            // Guarda o recibo na base de dados SQLite
            _context.Recibos.Add(recibo);
            await _context.SaveChangesAsync();

            // Devolve uma resposta de sucesso ao telemóvel
            return CreatedAtAction(nameof(GetRecibos), new { id = recibo.Id }, recibo);
        }
    }
}