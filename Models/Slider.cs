using System.ComponentModel.DataAnnotations;

namespace uluşaım_sitesi.Models
{
    public class Slider
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Resim Yolu")]
        public string ResimYolu { get; set; } = string.Empty;

        [Display(Name = "Başlık")]
        public string? Baslik { get; set; }

        [Display(Name = "Sıra No")]
        public int SiraNo { get; set; }
    }
}
