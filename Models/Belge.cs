using System.ComponentModel.DataAnnotations;

namespace BelgeKasa.Models;

public class Belge
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Başlık gerekli")]
    [Display(Name = "Başlık")]
    public string Baslik { get; set; } = "";

    [Display(Name = "Tür")]
    public string Tur { get; set; } = "";

    [Display(Name = "İlgili konu")]
    public string? IlgiliKonu { get; set; }

    [Display(Name = "Bitiş tarihi")]
    [DataType(DataType.Date)]
    public DateTime? BitisTarihi { get; set; }

    [Display(Name = "Notlar")]
    public string? Notlar { get; set; }

    public string? DosyaAdi { get; set; }
    public string? DosyaYolu { get; set; }

    // KVKK Uyumluluk Alanları
    public bool KvkkHassasVeriIceriyor { get; set; }
    public string? TespitEdilenVeriTurleri { get; set; }

    // Kurumsal Onay Akışı Alanları
    [Display(Name = "Onaylayacak Kişi / Birim")]
    public string? OnaylayanKisi { get; set; }
    public string OnayDurumu { get; set; } = "Beklemede"; // Beklemede, Onaylandi, Reddedildi

    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
}