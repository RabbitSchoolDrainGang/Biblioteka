using Biblioteka.Models;
using Biblioteka.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Biblioteka.Services
{
    public class BibliotekaService : IBibliotekaService
    {
        private readonly BibliotekaDbContext _db;
        public BibliotekaService(BibliotekaDbContext db)
        {
            _db = db;
        }
        public async Task PrzypiszKsiazkeDoBiblioteki(int idKsiazki, int idBiblioteka)
        {
            var bibloKsiazka = await _db.BibliotekaKsiazki.FirstOrDefaultAsync(x => x.KsiazkaId == idKsiazki);
            if (bibloKsiazka == null)
            {
                BibliotekaKsiazki bibliotekaKsiazki = new BibliotekaKsiazki
                {
                    KsiazkaId = idKsiazki,
                    BibliotekaId = idBiblioteka
                };

                await _db.BibliotekaKsiazki.AddAsync(bibliotekaKsiazki);
                await _db.SaveChangesAsync();
            }
        }
    }
}
