using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemaAcademicoN2.DAO;
using SistemaAcademicoN2.Models;
using System.Text.RegularExpressions;

namespace SistemaAcademicoN2.Controllers
{
    public class AlunoController : CrudController<AlunoViewModel>
    {
        public AlunoController()
        {
            DAO = new AlunoDAO();
            GeraProximoId = true;
        }
        protected override void PreencheDadosParaView(string Operacao, AlunoViewModel model)
        {
            base.PreencheDadosParaView(Operacao, model);
            PreparaListaCursosParaCombo();
        }

        protected override void ValidaDados(AlunoViewModel aluno, string operacao)
        {
            base.ValidaDados(aluno, operacao);
            if (string.IsNullOrWhiteSpace(aluno.Nome) || aluno.Nome.Trim().Length < 3)
                ModelState.AddModelError("Nome", "O nome deve ter no mínimo 3 caracteres.");
            // Verifica se o RA foi preenchido e se possui apenas dígitos numéricos (0-9) com tamanho mínimo de 4
            if (string.IsNullOrWhiteSpace(aluno.RA) || !Regex.IsMatch(aluno.RA, @"^\d{4,}$"))
            {
                ModelState.AddModelError("RA", "O RA deve conter apenas números e ter no mínimo 4 dígitos.");
            }
            if (string.IsNullOrWhiteSpace(aluno.Email) || aluno.Email.Trim().Length < 3)
                ModelState.AddModelError("Email", "O email deve ter no mínimo 3 caracteres.");
            if (string.IsNullOrWhiteSpace(aluno.Senha) || aluno.Senha.Trim().Length < 4)
                ModelState.AddModelError("Senha", "Preencha a senha. A senha deve ter pelo menos 4 caracteres.");
            if (aluno.CursoID <= 0)
                ModelState.AddModelError("CursoID", "Informe o curso.");

            //Imagem será obrigatio apenas na inclusão.
            //Na alteração iremos considerar a que já estava salva.
            if (aluno.Foto == null && operacao == "I")
                ModelState.AddModelError("Foto", "Escolha uma imagem.");
            if (aluno.Foto != null && aluno.Foto.Length / 1024 / 1024 >= 2)
                ModelState.AddModelError("Foto", "Imagem limitada a 2 mb.");
            if (ModelState.IsValid)
            {
                //na alteração, se não foi informada a imagem, iremos manter a que já estava salva.
                if (operacao == "A" && aluno.Foto == null)
                {
                    AlunoViewModel al = DAO.Consulta(aluno.Id);
                    aluno.FotoEmByte = al.FotoEmByte;
                }
                else
                {
                    aluno.FotoEmByte = ConvertImageToByte(aluno.Foto);
                }
            }
        }

        private void PreparaListaCursosParaCombo()
        {
            CursoDAO cursoDao = new CursoDAO();
            var cursos = cursoDao.Listagem();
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
