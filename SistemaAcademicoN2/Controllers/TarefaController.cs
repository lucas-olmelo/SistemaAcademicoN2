using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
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
            NomeViewForm = "TarefaAdd_Upd";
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
            if (model.Nota < 0 || model.Nota > 10)
                ModelState.AddModelError("Nota", "A nota da tarefa deve estar entre 0 e 10!");
        }

        protected override 

        protected override void PreencheDadosParaView(string operacao, TarefaViewModel model)
        {
            ProfessorViewModel prof  = new ProfessorDAO().Consulta(model.ProfessorID);
            ViewBag.Professor = prof;
            CursoViewModel curso = new CursoDAO().Consulta(model.CursoID);
            ViewBag.Curso = curso;
        }
    }
}