using Microsoft.AspNetCore.Mvc;
using SistemaAcademicoN2.DAO;

namespace SistemaAcademicoN2.Controllers
{
    public class LoginController : Controller
    {
        public IActionResult Index()
        {
            HttpContext.Session.SetString("Logado", "true");
            HttpContext.Session.SetString("Id", "1");
            HttpContext.Session.SetString("Nome", "Eduardo R. Marcelino");
            HttpContext.Session.SetString("TipoUsuario", "Professor");

            return RedirectToAction("Professor", "Home");
            //HttpContext.Session.SetString("Logado", "true");
            //return RedirectToAction("Professor", "Home");
            //return View();
        }
        public IActionResult FazLogin(string email, string senha)
        {
            LoginDAO DAO = new LoginDAO();
            var usuario = DAO.Login(email, senha);
            if (usuario != null)
            {
                HttpContext.Session.SetString("Logado", "true");
                HttpContext.Session.SetString("Id", usuario.Id.ToString());
                HttpContext.Session.SetString("Nome", usuario.Nome);
                HttpContext.Session.SetString("TipoUsuario", usuario.TipoUsuario);

                if (usuario.TipoUsuario == "Professor")
                    return RedirectToAction("Professor", "Home");
                else
                    return RedirectToAction("Aluno", "Home");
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
