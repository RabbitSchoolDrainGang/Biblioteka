using Biblioteka.Models;
using Biblioteka.Models.ViewModel;

namespace Biblioteka.Services.Interfaces
{
    public interface IKsiazkaService
    {
        Task DodajKsiazke(Ksiazka k);
        Task<Ksiazka> PobierzKsiazke(int id);
        Task<List<Ksiazka>> PobierzWszystkieKsiazki();
        Task WydluzTerminWypozyczenia(int idWypozyczenia);
        Task WypozyczKsiazke(int idKsiazki, int idCzytelnika);
        Task ZwrocKsiazke(int idWypozyczenia);
        Task<List<WypozyczeniaViewModel>> PobierzWszystkieWypozyczenia();
    }
}