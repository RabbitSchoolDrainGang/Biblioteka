using Biblioteka.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteka.Controllers
{
    public class CzytelnikController : Controller
    {
        private readonly ICzytelnikService _czytelnikService;
        //dodacz next servie
        public CzytelnikController(ICzytelnikService czytelnikService)
        {
            _czytelnikService = czytelnikService;
        }
        public async Task<IActionResult> Index() 
        {
            var wypozyczenia = await _czytelnikService.ListaWypozyczonych(1);
            return View(wypozyczenia);
        }
    }
}
