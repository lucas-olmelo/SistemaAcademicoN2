using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
namespace SistemaAcademicoN2.Controllers
{
    public class PadraoController : Controller
    {
        protected bool ExigeAutenticacao { get; set; } = true;
        protected bool ApenasProfessor { get; set; } = true;
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            string controller = context.RouteData.Values["controller"]?.ToString();
            string action = context.RouteData.Values["action"]?.ToString();

            // Libera apenas a Index e o Sobre especificamente da HomeController
            if (controller == "Home" && (action == "Index" || action == "Sobre"))
            {
                ExigeAutenticacao = false;
                ApenasProfessor = false;
            }

            if (controller == "Home" && (action == "Aluno" || action == "ConcluirTarefa"))
            {
                ApenasProfessor = false;
            }

            bool estaLogado = VerificaUserLogado(HttpContext.Session);
            string tipoUsuario = HttpContext.Session.GetString("TipoUsuario");

            if (estaLogado)
            {
                ViewBag.Logado = true;
                ViewBag.TipoUsuario = HttpContext.Session.GetString("TipoUsuario");
                ViewBag.NomeUsuario = HttpContext.Session.GetString("Nome");
            }
            else
            {
                ViewBag.Logado = false;
            }

            // Se a rota exige login e o usuário não está logado, redireciona
            if (ExigeAutenticacao && !estaLogado)
            {
                context.Result = RedirectToAction("Index", "Login");
                return;
            }

            // Caso o aluno tente acessar uma área restrita, redireciona de volta para a própria Home dele
            if (ExigeAutenticacao && ApenasProfessor && tipoUsuario != "Professor")
            {
                context.Result = RedirectToAction("Aluno", "Home");
                return;
            }

            base.OnActionExecuting(context);
        }
        public static Boolean VerificaUserLogado(ISession session)
        {
            string logado = session.GetString("Logado");
            if (logado == null)
                return false;
            else
                return true;
        }
    }
}
