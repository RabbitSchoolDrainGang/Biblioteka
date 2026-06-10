using Biblioteka.Models;

namespace Biblioteka.Services.Interfaces
{
    public interface ICzytelnikService
    {
        Task<List<Wypozyczenie>> ListaWypozyczonych(int idCzytelnika);
        Task<List<Ksiazka>> ListaWypozyczonychKsiazek(int idCzytelnika);
    }
}