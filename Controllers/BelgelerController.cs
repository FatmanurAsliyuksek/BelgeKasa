using System.Text.RegularExpressions;
using BelgeKasa.Data;
using BelgeKasa.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BelgeKasa.Controllers;

public class BelgelerController : Controller
{
    private readonly AppDbContext _db;
    private readonly IWebHostEnvironment _env;

    public BelgelerController(AppDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    public async Task<IActionResult> Index(string? arama, string? tur, string? durumFiltre)
    {
        var tumBelgeler = await _db.Belgeler.ToListAsync();
        var bugun = DateTime.Today;

        ViewBag.ToplamSayi = tumBelgeler.Count;
        ViewBag.YaklasanSayi = tumBelgeler.Count(b => b.BitisTarihi.HasValue && (b.BitisTarihi.Value.Date - bugun).Days >= 0 && (b.BitisTarihi.Value.Date - bugun).Days <= 30);
        ViewBag.OnayBekleyenSayi = tumBelgeler.Count(b => b.OnayDurumu == "Beklemede");
        ViewBag.KvkkSayi = tumBelgeler.Count(b => b.KvkkHassasVeriIceriyor);

        var sorgu = tumBelgeler.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(arama))
        {
            sorgu = sorgu.Where(b =>
                b.Baslik.Contains(arama, StringComparison.OrdinalIgnoreCase) ||
                (b.IlgiliKonu != null && b.IlgiliKonu.Contains(arama, StringComparison.OrdinalIgnoreCase)) ||
                (b.OnaylayanKisi != null && b.OnaylayanKisi.Contains(arama, StringComparison.OrdinalIgnoreCase)) ||
                (b.Notlar != null && b.Notlar.Contains(arama, StringComparison.OrdinalIgnoreCase)));
        }

        if (!string.IsNullOrWhiteSpace(tur))
        {
            sorgu = sorgu.Where(b => b.Tur == tur);
        }

        if (durumFiltre == "yaklasan")
        {
            sorgu = sorgu.Where(b => b.BitisTarihi.HasValue && (b.BitisTarihi.Value.Date - bugun).Days >= 0 && (b.BitisTarihi.Value.Date - bugun).Days <= 30);
        }
        else if (durumFiltre == "onay")
        {
            sorgu = sorgu.Where(b => b.OnayDurumu == "Beklemede");
        }
        else if (durumFiltre == "kvkk")
        {
            sorgu = sorgu.Where(b => b.KvkkHassasVeriIceriyor);
        }

        var filtrelenmisBelgeler = sorgu
            .OrderBy(b => b.BitisTarihi == null)
            .ThenBy(b => b.BitisTarihi)
            .ToList();

        ViewBag.Arama = arama;
        ViewBag.SeciliTur = tur;
        ViewBag.DurumFiltre = durumFiltre;
        return View(filtrelenmisBelgeler);
    }

    [HttpGet]
    public IActionResult Olustur()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Olustur(Belge belge, IFormFile? yuklenenDosya)
    {
        if (ModelState.IsValid)
        {
            if (yuklenenDosya != null && yuklenenDosya.Length > 0)
            {
                var uploadsKlasoru = Path.Combine(_env.WebRootPath, "uploads");
                Directory.CreateDirectory(uploadsKlasoru);

                var benzersizAd = Guid.NewGuid().ToString("N")[..8] + "_" + Path.GetFileName(yuklenenDosya.FileName);
                var tamYol = Path.Combine(uploadsKlasoru, benzersizAd);

                using (var stream = new FileStream(tamYol, FileMode.Create))
                {
                    await yuklenenDosya.CopyToAsync(stream);
                }

                belge.DosyaAdi = yuklenenDosya.FileName;
                belge.DosyaYolu = "/uploads/" + benzersizAd;
            }

            KvkkAnalizEt(belge);
            belge.OnayDurumu = "Beklemede";
            belge.OlusturmaTarihi = DateTime.Now;

            _db.Belgeler.Add(belge);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(belge);
    }

    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        var belge = await _db.Belgeler.FindAsync(id);
        if (belge == null) return NotFound();
        return View(belge);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, Belge guncelBelge, IFormFile? yuklenenDosya)
    {
        var belge = await _db.Belgeler.FindAsync(id);
        if (belge == null) return NotFound();

        if (ModelState.IsValid)
        {
            belge.Baslik = guncelBelge.Baslik;
            belge.Tur = guncelBelge.Tur;
            belge.IlgiliKonu = guncelBelge.IlgiliKonu;
            belge.OnaylayanKisi = guncelBelge.OnaylayanKisi;
            belge.BitisTarihi = guncelBelge.BitisTarihi;
            belge.Notlar = guncelBelge.Notlar;

            if (yuklenenDosya != null && yuklenenDosya.Length > 0)
            {
                var uploadsKlasoru = Path.Combine(_env.WebRootPath, "uploads");
                Directory.CreateDirectory(uploadsKlasoru);

                var benzersizAd = Guid.NewGuid().ToString("N")[..8] + "_" + Path.GetFileName(yuklenenDosya.FileName);
                var tamYol = Path.Combine(uploadsKlasoru, benzersizAd);

                using (var stream = new FileStream(tamYol, FileMode.Create))
                {
                    await yuklenenDosya.CopyToAsync(stream);
                }

                belge.DosyaAdi = yuklenenDosya.FileName;
                belge.DosyaYolu = "/uploads/" + benzersizAd;
            }

            KvkkAnalizEt(belge);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(guncelBelge);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> OnayGuncelle(int id, string yeniDurum)
    {
        var belge = await _db.Belgeler.FindAsync(id);
        if (belge != null && (yeniDurum == "Onaylandi" || yeniDurum == "Reddedildi" || yeniDurum == "Beklemede"))
        {
            belge.OnayDurumu = yeniDurum;
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil(int id)
    {
        var belge = await _db.Belgeler.FindAsync(id);
        if (belge != null)
        {
            if (!string.IsNullOrEmpty(belge.DosyaYolu))
            {
                var fizikselYol = Path.Combine(_env.WebRootPath, belge.DosyaYolu.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                if (System.IO.File.Exists(fizikselYol))
                {
                    System.IO.File.Delete(fizikselYol);
                }
            }

            _db.Belgeler.Remove(belge);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private static void KvkkAnalizEt(Belge belge)
    {
        var metin = $"{belge.Baslik} {belge.IlgiliKonu} {belge.Notlar}";
        var tespitler = new List<string>();

        if (!string.IsNullOrWhiteSpace(metin))
        {
            if (Regex.IsMatch(metin, @"\b[1-9][0-9]{10}\b"))
                tespitler.Add("T.C. Kimlik No");

            if (Regex.IsMatch(metin, @"\bTR\d{2}\s?(\d{4}\s?){5}\d{2}\b", RegexOptions.IgnoreCase))
                tespitler.Add("IBAN");

            if (Regex.IsMatch(metin, @"(\+90|0)?\s?5\d{2}\s?\d{3}\s?\d{2}\s?\d{2}\b"))
                tespitler.Add("Telefon No");

            if (Regex.IsMatch(metin, @"[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}"))
                tespitler.Add("E-posta");
        }

        belge.KvkkHassasVeriIceriyor = tespitler.Count > 0;
        belge.TespitEdilenVeriTurleri = tespitler.Count > 0 ? string.Join(", ", tespitler) : null;
    }

    // Görünümde hassas verileri maskelemek için yardımcı metot
    public static string MaskeleKvkk(string? metin)
    {
        if (string.IsNullOrWhiteSpace(metin)) return "Not eklenmemiş.";

        // T.C. Kimlik No maskeleme: 123*******2
        metin = Regex.Replace(metin, @"\b([1-9][0-9]{2})[0-9]{6}([0-9]{2})\b", "$1******$2");
        // IBAN maskeleme: TR33 **** **** **** 1326
        metin = Regex.Replace(metin, @"\b(TR\d{2})\s?(\d{4}\s?){5}(\d{2})\b", "$1 **** **** **** **$3", RegexOptions.IgnoreCase);
        // Telefon maskeleme: 05XX *** ** XX
        metin = Regex.Replace(metin, @"(\+90|0)?\s?(5\d{2})\s?\d{3}\s?\d{2}\s?(\d{2})\b", "$1$2 *** ** $3");

        return metin;
    }
}