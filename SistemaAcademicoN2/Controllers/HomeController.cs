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
            ViewBag.Logado = VerificaUserLogado(HttpContext.Session);
            return View();
        }

        public IActionResult Sobre()
        {
            ViewBag.Logado = VerificaUserLogado(HttpContext.Session);
            return View();
        }

        public IActionResult Professor()
        {
            ViewBag.Logado = VerificaUserLogado(HttpContext.Session);
            return View();
        }

        public IActionResult Aluno()
        {
            ViewBag.Logado = VerificaUserLogado(HttpContext.Session);
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
