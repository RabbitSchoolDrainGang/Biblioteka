using Microsoft.EntityFrameworkCore;

namespace Biblioteka.Models
{
    public class BibliotekaDbContext : DbContext
    {
        public BibliotekaDbContext(DbContextOptions<BibliotekaDbContext> options) : base(options) { }

        public DbSet<Czytelnik> Czytelnik { get; set; }
        public DbSet<Ksiazka> Ksiazki { get; set; }
        public DbSet<Wypozyczenie> Wypozyczenia { get; set; }
        public DbSet<Bibliotekaa> Biblioteki { get; set; }
        public DbSet<BibliotekaKsiazki> BibliotekaKsiazki { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Czytelnik>().HasData(
                new Czytelnik() { Id = 1, Imie = "Skibidi", Nazwisko = "Toilet" },
                new Czytelnik() { Id = 2, Imie = "Gracjan", Nazwisko = "Dreher" }
                );
            modelBuilder.Entity<Ksiazka>().HasData(
                new Ksiazka() { Id = 1, Autor = "Adam Michniewić", Tytul = "Pan Jadeusz", IloscDost = 5, IloscMag = 5 },
                new Ksiazka() { Id = 2, Autor = "Heral Z Ligi", Tytul = "Łogniem i Hextechem", IloscDost = 3, IloscMag = 3 }
                );
            modelBuilder.Entity<Bibliotekaa>().HasData(
                new Bibliotekaa() { Id = 1, Nazwa = "U Gracjana Ksiazka jak Śmietana", Adres = "ul. Monopolowa 13 Warmara" }
                );
        }
    }
}
