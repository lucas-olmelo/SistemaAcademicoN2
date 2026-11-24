using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemaAcademicoN2.DAO;
using SistemaAcademicoN2.Models;
using System.Data.SqlTypes;

namespace SistemaAcademicoN2.Controllers
{
    public class TarefaController : CrudController<TarefaViewModel>
    {
        public TarefaController()
        {
            DAO = new TarefaDAO();
            GeraProximoId = true;
            NomeViewIndex = "Index";
            NomeViewForm = "Form";
        }
        protected override void ValidaDados(TarefaViewModel model, string operacao)
        {
            base.ValidaDados(model, operacao);
            if (string.IsNullOrEmpty(model.Titulo))
                ModelState.AddModelError("Titulo", "O título da tarefa é obrigatório!");
            if (string.IsNullOrEmpty(model.Descricao))
                ModelState.AddModelError("Descricao", "A descrição da tarefa é obrigatória!");
            if (model.DataEntrega == DateTime.MinValue)
                ModelState.AddModelError("DataEntrega", "A data de entrega da tarefa é obrigatória!");
            if (model.PontuacaoMaxima < 0 || model.PontuacaoMaxima > 10)
                ModelState.AddModelError("PontuacaoMaxima", "A pontuação máxima da tarefa deve estar entre 0 e 10!");
        }

        protected override void PreencheDadosParaView(string Operacao, TarefaViewModel model)
        {
            base.PreencheDadosParaView(Operacao, model);
            PreparaListaCursosParaCombo();

            ProfessorViewModel prof = new ProfessorDAO().Consulta(Convert.ToInt32(HttpContext.Session.GetString("Id")));
            model.ProfessorID = prof.Id;
            model.NomeProfessor = prof.Nome;
            //ViewBag.Professor = prof;
            //CursoViewModel curso = new CursoDAO().Consulta(model.CursoID);
            //ViewBag.Curso = curso;
        }

        private void PreparaListaCursosParaCombo()
        {
            CursoDAO cursoDao = new CursoDAO();
            var cursos = cursoDao.ListagemPorFk("ProfessorId", Convert.ToInt32(HttpContext.Session.GetString("Id")));
            List<SelectListItem> listaCurso = new List<SelectListItem>();

            listaCurso.Add(new SelectListItem("Selecione um curso...", "0"));

            foreach (var curso in cursos)
            {
                SelectListItem item = new SelectListItem(curso.Nome, curso.Id.ToString());
                listaCurso.Add(item);
            }
            ViewBag.Cursos = listaCurso;
        }

        public IActionResult ExibeConsultaAvancada()
        {
            try
            {
                PreparaComboCursos();
                PreparaComboProfessores();

                ViewBag.Cursos.Insert(0, new SelectListItem("TODOS", "0"));
                ViewBag.Professores.Insert(0, new SelectListItem("TODOS", "0"));

                return View("ConsultaAvancada");
            }
            catch (Exception erro)
            {
                return View("Error", new ErrorViewModel(erro.Message));
            }
        }

        public IActionResult ObtemDadosConsultaAvancada(int id,string titulo,string descricao,DateTime dataEntrega,
                                                        decimal? pontuacaoMaxima,int cursoID,int professorID)
        {
            try
            {
                AtribuicaoDAO dao = new AtribuicaoDAO();

                if (string.IsNullOrEmpty(titulo))
                    titulo = "";

                if (string.IsNullOrEmpty(descricao))
                    descricao = "";

                if (dataEntrega.Date == Convert.ToDateTime("01/01/0001"))
                    dataEntrega = SqlDateTime.MinValue.Value;

                var lista = dao.ConsultaAvancadaAtribuicoes(id, titulo, descricao, dataEntrega, pontuacaoMaxima, cursoID, professorID);
                return PartialView("pvGridTarefas", lista);
            }
            catch (Exception erro)
            {
                return Json(new { erro = true, msg = erro.Message });
            }
        }

        private void PreparaComboCursos()
        {
            CursoDAO dao = new CursoDAO();
            var lista = dao.Listagem();

            List<SelectListItem> listaRetorno = new List<SelectListItem>();
            foreach (var curso in lista)
                listaRetorno.Add(new SelectListItem(curso.Nome, curso.Id.ToString())); // Ajuste "curso.Nome" caso a propriedade na CursoViewModel se chame Descricao ou Titulo

            ViewBag.Cursos = listaRetorno;
        }

        private void PreparaComboProfessores()
        {
            ProfessorDAO dao = new ProfessorDAO();
            var lista = dao.Listagem();

            List<SelectListItem> listaRetorno = new List<SelectListItem>();
            foreach (var prof in lista)
                listaRetorno.Add(new SelectListItem(prof.Nome, prof.Id.ToString()));

            ViewBag.Professores = listaRetorno;
        }
    }
}