using System.ComponentModel.DataAnnotations;

namespace uluşaım_sitesi.Models
{
    public class Ucret
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Hat / Güzergah Adı")]
        public string HatAdi { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Sivil Fiyat")]
        public decimal SivilFiyat { get; set; }

        [Required]
        [Display(Name = "Öğrenci Fiyat")]
        public decimal OgrenciFiyat { get; set; }
    }
}
