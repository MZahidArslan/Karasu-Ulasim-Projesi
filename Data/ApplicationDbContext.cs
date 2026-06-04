using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using uluşaım_sitesi.Models;

namespace uluşaım_sitesi.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Haber> Haberler { get; set; }
        public DbSet<Hat> Hatlar { get; set; }
        public DbSet<Ucret> Ucretler { get; set; }
        public DbSet<Durak> Duraklar { get; set; }
        public DbSet<Slider> Sliders { get; set; }
        public DbSet<Duyuru> Duyurular { get; set; }
        public DbSet<HatDurak> HatDuraklar { get; set; }
        public DbSet<HatSeferSaatleri> HatSeferSaatleri { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<HatDurak>()
                .HasKey(hd => new { hd.HatId, hd.DurakId, hd.DonusMu });

            modelBuilder.Entity<HatDurak>()
                .HasOne(hd => hd.Hat)
                .WithMany(h => h.HatDuraklar)
                .HasForeignKey(hd => hd.HatId);

            modelBuilder.Entity<HatDurak>()
                .HasOne(hd => hd.Durak)
                .WithMany(d => d.HatDuraklar)
                .HasForeignKey(hd => hd.DurakId);
        }
    }
}
