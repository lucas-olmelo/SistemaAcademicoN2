using Microsoft.AspNetCore.Mvc;
using SistemaAcademicoN2.Models;
using System.Diagnostics;

namespace SistemaAcademicoN2.Controllers
{
    public class HomeController : PadraoController
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Sobre()
        {
            return View();
        }

        public IActionResult Professor()
        {
            return View();
        }

        public IActionResult Aluno()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
