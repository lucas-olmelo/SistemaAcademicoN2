using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemaAcademicoN2.DAO;
using SistemaAcademicoN2.Models;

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
    }
}