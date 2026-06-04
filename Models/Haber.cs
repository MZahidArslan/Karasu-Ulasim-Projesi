using System.ComponentModel.DataAnnotations;

namespace uluşaım_sitesi.Models
{
    public class Haber
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Başlık")]
        public string Baslik { get; set; } = string.Empty;

        [Required]
        [Display(Name = "İçerik")]
        public string Icerik { get; set; } = string.Empty;

        [Display(Name = "Resim Yolu")]
        public string? ResimYolu { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Tarih")]
        public DateTime Tarih { get; set; } = DateTime.Now;
    }
}
