using Biblioteka.Services;
using Biblioteka.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteka.Controllers
{
    public class BibliotekaController : Controller
    {
        private readonly IBibliotekaService _bibliotekaService;
        public BibliotekaController(IBibliotekaService bibliotekaService)
        {
            _bibliotekaService = bibliotekaService;
        }
        public async Task<IActionResult> Index()
        {
            //var wypozyczenia = await _czytelnikService.ListaWypozyczonych(1);
            return View(/*wypozyczenia*/);
        }
        public async Task<IActionResult> Przypisz(int ksiazkaId/*,int bibliotekaId*/)
        {
            await _bibliotekaService.PrzypiszKsiazkeDoBiblioteki(ksiazkaId, 1);
            return RedirectToAction("Index");
        }

    }
}
