using System.ComponentModel.DataAnnotations;

namespace uluşaım_sitesi.Models
{
    public class Durak
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Durak Adı")]
        public string Ad { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Enlem (Latitude)")]
        public double Enlem { get; set; }

        [Required]
        [Display(Name = "Boylam (Longitude)")]
        public double Boylam { get; set; }

        [Display(Name = "Sıra No")]
        public int SiraNo { get; set; }

        public ICollection<HatDurak>? HatDuraklar { get; set; }
    }
}
