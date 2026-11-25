using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemaAcademicoN2.DAO;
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

            // Ações que o aluno também pode acessar (as demais são só do professor)
            if (controller == "Home" && (action == "Aluno" || action == "ConcluirTarefa"
                || action == "ConsultaNotas" || action == "ObtemDadosConsultaNotas" || action == "DetalheNota"))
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

        // Prepara a tela ConsultaAvancada.cshtml, que é usada por professor (Tarefa) e aluno (Home):
        // combos de Curso e Professor (com a opção "TODOS") e a URL que o AJAX do site.js vai chamar.
        protected void PreparaCombosConsultaAvancada(string urlConsulta)
        {
            List<SelectListItem> cursos = new List<SelectListItem> { new SelectListItem("TODOS", "0") };
            foreach (var curso in new CursoDAO().Listagem())
                cursos.Add(new SelectListItem(curso.Nome, curso.Id.ToString()));

            List<SelectListItem> professores = new List<SelectListItem> { new SelectListItem("TODOS", "0") };
            foreach (var prof in new ProfessorDAO().Listagem())
                professores.Add(new SelectListItem(prof.Nome, prof.Id.ToString()));

            ViewBag.Cursos = cursos;
            ViewBag.Professores = professores;
            ViewBag.UrlConsulta = urlConsulta;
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