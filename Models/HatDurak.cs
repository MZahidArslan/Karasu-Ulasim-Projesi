namespace uluşaım_sitesi.Models
{
    public class HatDurak
    {
        public int HatId { get; set; }
        // "Hat" her zaman dolu gelecek diyoruz
        public Hat Hat { get; set; } = null!; 

        public int DurakId { get; set; }
        // "Durak" her zaman dolu gelecek diyoruz
        public Durak Durak { get; set; } = null!;
        
        public bool DonusMu { get; set; }

        public int SiraNo { get; set; }
    }
}