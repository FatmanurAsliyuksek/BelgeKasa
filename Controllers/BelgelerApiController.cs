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
        private readonly IWebHostEnvironment _env;

        public BelgelerApiController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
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

        // POST: https://belgekasa.onrender.com/api/belgeler
        [HttpPost]
        public async Task<IActionResult> BelgeEkle([FromBody] Belge yeniBelge)
        {
            if (string.IsNullOrWhiteSpace(yeniBelge.Baslik))
                return BadRequest("Başlık gerekli");

            yeniBelge.OnayDurumu = string.IsNullOrWhiteSpace(yeniBelge.OnayDurumu)
                ? "Beklemede"
                : yeniBelge.OnayDurumu;
            yeniBelge.OlusturmaTarihi = DateTime.Now;

            _context.Belgeler.Add(yeniBelge);
            await _context.SaveChangesAsync();
            return Ok(yeniBelge);
        }

        // POST (Dosyalı): https://belgekasa.onrender.com/api/belgeler/upload
        [HttpPost("upload")]
        public async Task<IActionResult> BelgeEkleDosyali(
            [FromForm] string baslik,
            [FromForm] string? tur,
            [FromForm] string? ilgiliKonu,
            [FromForm] string? notlar,
            [FromForm] DateTime? bitisTarihi,
            [FromForm] IFormFile? dosya)
        {
            if (string.IsNullOrWhiteSpace(baslik))
                return BadRequest("Başlık gerekli");

            var yeniBelge = new Belge
            {
                Baslik = baslik.Trim(),
                Tur = string.IsNullOrWhiteSpace(tur) ? "Genel" : tur.Trim(),
                IlgiliKonu = string.IsNullOrWhiteSpace(ilgiliKonu) ? null : ilgiliKonu.Trim(),
                Notlar = string.IsNullOrWhiteSpace(notlar) ? null : notlar.Trim(),
                BitisTarihi = bitisTarihi,
                OnayDurumu = "Beklemede",
                OlusturmaTarihi = DateTime.Now,
                KvkkHassasVeriIceriyor = false
            };

            if (dosya != null && dosya.Length > 0)
            {
                var webRoot = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
                var uploadsDir = Path.Combine(webRoot, "uploads");
                Directory.CreateDirectory(uploadsDir);

                var uzanti = Path.GetExtension(dosya.FileName);
                if (string.IsNullOrWhiteSpace(uzanti)) uzanti = ".jpg";
                var benzersizAd = $"{Guid.NewGuid()}{uzanti}";
                var tamYol = Path.Combine(uploadsDir, benzersizAd);

                using (var stream = new FileStream(tamYol, FileMode.Create))
                {
                    await dosya.CopyToAsync(stream);
                }

                yeniBelge.DosyaAdi = dosya.FileName;
                yeniBelge.DosyaYolu = $"/uploads/{benzersizAd}";
            }

            _context.Belgeler.Add(yeniBelge);
            await _context.SaveChangesAsync();
            return Ok(yeniBelge);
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

        // DELETE: https://belgekasa.onrender.com/api/belgeler/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> BelgeSil(int id)
        {
            var belge = await _context.Belgeler.FindAsync(id);
            if (belge == null) return NotFound();

            _context.Belgeler.Remove(belge);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}