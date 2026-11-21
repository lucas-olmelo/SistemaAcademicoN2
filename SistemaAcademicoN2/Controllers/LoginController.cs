using Microsoft.AspNetCore.Mvc;

namespace SistemaAcademicoN2.Controllers
{
    public class LoginController : PadraoController
    {
        public IActionResult Index()
        {
            HttpContext.Session.SetString("Logado", "true");
            return RedirectToAction("Professor", "Home");
            //return View();
        }
        public IActionResult FazLogin(string usuario, string senha)
        {
            if (usuario == "admin" && senha == "1234")
            {
                HttpContext.Session.SetString("Logado", "true");
                return RedirectToAction("Professor", "Home");
            }
            else
            {
                ViewBag.Erro = "Usuário ou senha inválidos!";
                return View("Index");
            }
        }
        public IActionResult LogOut()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }

    }
}
