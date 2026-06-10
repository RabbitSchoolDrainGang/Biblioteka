using Biblioteka.Models;
using Biblioteka.Models.ViewModel;
using Biblioteka.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Biblioteka.Services
{
    public class KsiazkaService : IKsiazkaService
    {
        private readonly BibliotekaDbContext _db;
        public KsiazkaService(BibliotekaDbContext db)
        {
            _db = db;
        }

        public async Task<List<Ksiazka>> PobierzWszystkieKsiazki()
        {
            return await _db.Ksiazki.ToListAsync();
        }
        public async Task<Ksiazka> PobierzKsiazke(int id)
        {
            return await _db.Ksiazki.FirstOrDefaultAsync(x => x.Id == id);
        }
        public async Task DodajKsiazke(Ksiazka k)
        {
            await _db.Ksiazki.AddAsync(k);
            await _db.SaveChangesAsync();
        }

        public async Task WypozyczKsiazke(int idKsiazki, int idCzytelnika)
        {
            var ksiazka = await PobierzKsiazke(idKsiazki);
            if (ksiazka.IloscDost > 0)
            {
                ksiazka.IloscDost--;

                Wypozyczenie wypozyczenie = new Wypozyczenie
                {
                    KsiazkaId = idKsiazki,
                    CzytelnikId = idCzytelnika,
                    DataWypozyczenia = DateTime.Now,
                    DataZwrotu = DateTime.Now.AddDays(14)

                };
                await _db.Wypozyczenia.AddAsync(wypozyczenie);
                await _db.SaveChangesAsync();
            }

        }
        public async Task WydluzTerminWypozyczenia(int idWypozyczenia)
        {
            var wypozyczenie = await PobierzWypozyczenie(idWypozyczenia);
            wypozyczenie.DataZwrotu = wypozyczenie.DataZwrotu.AddDays(7);
            await _db.SaveChangesAsync();

        }

        public async Task ZwrocKsiazke(int idWypozyczenia)
        {
            var wypozyczenie = await PobierzWypozyczenie(idWypozyczenia);
            var ksiazka = await PobierzKsiazke(wypozyczenie.KsiazkaId);
            ksiazka.IloscDost++;
            _db.Wypozyczenia.Remove(wypozyczenie);
            await _db.SaveChangesAsync();
        }

        public async Task<List<WypozyczeniaViewModel>> PobierzWszystkieWypozyczenia()
        {
            var wypozyczenia = await _db.Wypozyczenia
                               .Include(x => x.Ksiazka)
                               .Include(x => x.Czytelnik)
                               .ToListAsync();
            var wypozyczeniaViewModel = wypozyczenia.Select(w => new WypozyczeniaViewModel
            {
                Id = w.Id,
                Imie = w.Czytelnik.Imie,
                Nazwisko = w.Czytelnik.Nazwisko,
                Tytul = w.Ksiazka.Tytul,
                Autor = w.Ksiazka.Autor,
                DataWypozyczenia = w.DataWypozyczenia,
                DataZwrotu = w.DataZwrotu
            }).ToList();
            //zrobic mapper do mapowania obiektow

            return wypozyczeniaViewModel;
        }




        private async Task<Wypozyczenie> PobierzWypozyczenie(int id)
        {
            return await _db.Wypozyczenia.FirstOrDefaultAsync(x => x.Id == id);
        }




    }
}
