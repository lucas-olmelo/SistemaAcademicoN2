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

            if (string.IsNullOrWhiteSpace(curso.Nome) || curso.Nome.Trim().Length < 3)
                ModelState.AddModelError("Nome", "O nome deve ter no mínimo 3 caracteres.");
            if (string.IsNullOrWhiteSpace(curso.Periodo))
                ModelState.AddModelError("Periodo", "Preencha o período.");
            if (string.IsNullOrWhiteSpace(curso.CargaHoraria.ToString()) || curso.CargaHoraria <= 0)
                ModelState.AddModelError("CargaHoraria", "Preencha a carga horária.");
            if (curso.ProfessorId <= 0)
                ModelState.AddModelError("ProfessorId", "Informe o professor.");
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
