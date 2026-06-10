using Biblioteka.Models;
using Biblioteka.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Biblioteka.Services
{
    public class CzytelnikService : ICzytelnikService
    {
        private readonly BibliotekaDbContext _db;
        public CzytelnikService(BibliotekaDbContext db)
        {
            _db = db;
        }
        public async Task<List<Wypozyczenie>> ListaWypozyczonych(int idCzytelnika)
        {
            var wypozyczenia = await _db.Wypozyczenia
                .Where(x => x.CzytelnikId == idCzytelnika)
                .Include(x => x.Ksiazka)
                .ToListAsync();
            return wypozyczenia;
        }

        public async Task<List<Ksiazka>> ListaWypozyczonychKsiazek(int idCzytelnika)
        {
            var kasizki = await _db.Wypozyczenia
                .Where(x => x.CzytelnikId == idCzytelnika)
                .Include(x => x.Ksiazka)
                .Select(x => x.Ksiazka)
                .ToListAsync();

            return kasizki;
        }
    }
}
