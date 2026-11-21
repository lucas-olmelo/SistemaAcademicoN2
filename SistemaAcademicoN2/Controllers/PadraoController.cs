using Microsoft.AspNetCore.Mvc;
namespace SistemaAcademicoN2.Controllers
{
    public class PadraoController : Controller
    {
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
