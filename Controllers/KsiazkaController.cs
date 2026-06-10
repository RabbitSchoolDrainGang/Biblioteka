using Biblioteka.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteka.Controllers
{
    public class KsiazkaController : Controller
    {
        private readonly IKsiazkaService _ksiazkaService;
        public KsiazkaController(IKsiazkaService ksiazkaService)
        {
            _ksiazkaService = ksiazkaService;
        }
        public async Task<IActionResult> Index() 
        {
            var ksiazki = await _ksiazkaService.PobierzWszystkieKsiazki();
            return View(ksiazki);
        }
        public async Task<IActionResult> Wypozycz(int ksiazkaId)
        {
            await _ksiazkaService.WypozyczKsiazke(ksiazkaId, 1);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> ListaWypozyczonych()
        {
            var wypozyczenia = await _ksiazkaService.PobierzWszystkieWypozyczenia();
            return View(wypozyczenia);
        }
        public async Task<IActionResult> Przedloz(int idWypozyczenia)
        {
            await _ksiazkaService.WydluzTerminWypozyczenia(idWypozyczenia);
            return RedirectToAction("ListaWypozyczonych");
        }
        public async Task<IActionResult> Zwroc(int idWypozyczenia)
        {
            await _ksiazkaService.ZwrocKsiazke(idWypozyczenia);
            return RedirectToAction("ListaWypozyczonych");
        }
    }
}
