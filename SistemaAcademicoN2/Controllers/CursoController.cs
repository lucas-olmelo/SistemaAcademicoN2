using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemaAcademicoN2.DAO;
using SistemaAcademicoN2.Models;

namespace SistemaAcademicoN2.Controllers
{
    public class CursoController : CrudController<CursoViewModel>
    {
        public CursoController()
        {
            DAO = new CursoDAO();
            GeraProximoId = true;
        }
        protected override void PreencheDadosParaView(string Operacao, CursoViewModel model)
        {
            base.PreencheDadosParaView(Operacao, model);
            PreparaListaProfessoresParaCombo();
        }

        protected override void ValidaDados(CursoViewModel curso, string operacao)
        {
            base.ValidaDados(curso, operacao);

            if (string.IsNullOrEmpty(curso.Nome))
                ModelState.AddModelError("Nome", "Preencha o nome.");
        }

        private void PreparaListaProfessoresParaCombo()
        {
            ProfessorDAO professorDao = new ProfessorDAO();
            var professores = professorDao.Listagem();
            List<SelectListItem> listaProfessores = new List<SelectListItem>();

            listaProfessores.Add(new SelectListItem("Selecione um professor...", "0"));

            foreach (var professor in professores)
            {
                SelectListItem item = new SelectListItem(professor.Nome, professor.Id.ToString());
                listaProfessores.Add(item);
            }
            ViewBag.Professores = listaProfessores;
        }
    }
}
