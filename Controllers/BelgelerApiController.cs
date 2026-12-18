using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BelgeKasa.Data;
using BelgeKasa.Models;

namespace BelgeKasa.Controllers
{
    [Route("api/belgeler")]
    [ApiController]
    public class BelgelerApiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BelgelerApiController(AppDbContext context)
        {
            _context = context;
        }

        // GET: https://belgekasa.onrender.com/api/belgeler
        [HttpGet]
        public async Task<IActionResult> GetBelgeler()
        {
            var belgeler = await _context.Belgeler
                .OrderByDescending(b => b.Id)
                .ToListAsync();
            return Ok(belgeler);
        }

        // PUT: https://belgekasa.onrender.com/api/belgeler/5/durum
        [HttpPut("{id}/durum")]
        public async Task<IActionResult> DurumGuncelle(int id, [FromBody] string yeniDurum)
        {
            var belge = await _context.Belgeler.FindAsync(id);
            if (belge == null) return NotFound();

            belge.OnayDurumu = yeniDurum;
            await _context.SaveChangesAsync();
            return Ok(belge);
        }
    }
}