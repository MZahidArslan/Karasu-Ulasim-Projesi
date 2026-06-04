using System.ComponentModel.DataAnnotations;

namespace uluşaım_sitesi.Models
{
    public class HatSeferSaatleri
    {
        public int Id { get; set; }
        
        // Hangi Hatta ait?
        public int HatId { get; set; }
        public Hat? Hat { get; set; }

        [Display(Name = "Kalkış Noktasi / Başlık")]
        [Required(ErrorMessage = "Lütfen bir başlık giriniz (Örn: Terminal Kalkış)")]
        // Buraya '= string.Empty;' ekleyerek başlangıç değerini boş metin yapıyoruz
        public string KalkisNoktasi { get; set; } = string.Empty; 

        [Display(Name = "Hafta İçi")]
        public string? HaftaIci { get; set; }

        [Display(Name = "Cumartesi")]
        public string? Cumartesi { get; set; }

        [Display(Name = "Pazar")]
        public string? Pazar { get; set; }
        
        [Display(Name = "Sıra No")]
        public int SiraNo { get; set; }
    }
}