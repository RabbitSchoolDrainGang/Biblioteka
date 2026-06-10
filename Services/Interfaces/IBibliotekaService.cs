namespace Biblioteka.Services.Interfaces
{
    public interface IBibliotekaService
    {
        Task PrzypiszKsiazkeDoBiblioteki(int idKsiazki, int idBiblioteka);
    }
}