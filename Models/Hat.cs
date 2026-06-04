using System.ComponentModel.DataAnnotations;

namespace uluşaım_sitesi.Models
{
    public class Hat
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Hat Adı")]
        public string Ad { get; set; } = string.Empty;

        [Display(Name = "Güzergah Bilgisi")]
        public string? GuzergahBilgisi { get; set; }

        [Display(Name = "Resim Yolu")]
        public string? ResimYolu { get; set; }

        public ICollection<HatDurak>? HatDuraklar { get; set; }
        public ICollection<HatSeferSaatleri>? HatSeferSaatleri { get; set; }
    }
}
