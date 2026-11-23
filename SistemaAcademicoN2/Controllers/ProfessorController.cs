using SistemaAcademicoN2.DAO;
using SistemaAcademicoN2.Models;

namespace SistemaAcademicoN2.Controllers
{
    public class ProfessorController : CrudController<ProfessorViewModel>
    {
        public ProfessorController()
        {
            DAO = new ProfessorDAO();
            GeraProximoId = true;
        }
        protected override void PreencheDadosParaView(string Operacao, ProfessorViewModel model)
        {
            base.PreencheDadosParaView(Operacao, model);
        }

        protected override void ValidaDados(ProfessorViewModel professor, string operacao)
        {
            base.ValidaDados(professor, operacao);

            if (string.IsNullOrWhiteSpace(professor.Nome) || professor.Nome.Trim().Length < 3)
                ModelState.AddModelError("Nome", "O nome deve ter no mínimo 3 caracteres.");
            if (string.IsNullOrWhiteSpace(professor.Email) || professor.Email.Trim().Length < 3)
                ModelState.AddModelError("Email", "O email deve ter no mínimo 3 caracteres.");
            if (string.IsNullOrWhiteSpace(professor.Senha) || professor.Senha.Trim().Length < 4)
                ModelState.AddModelError("Senha", "Preencha a senha. A senha deve ter pelo menos 4 caracteres.");
            if (string.IsNullOrWhiteSpace(professor.Titulo))
                ModelState.AddModelError("Titulo", "Preencha o título.");
            if (string.IsNullOrWhiteSpace(professor.Departamento))
                ModelState.AddModelError("Departamento", "Preencha o departamento.");

            //Imagem será obrigatio apenas na inclusão.
            //Na alteração iremos considerar a que já estava salva.
            if (professor.Foto == null && operacao == "I")
                ModelState.AddModelError("Foto", "Escolha uma imagem.");
            if (professor.Foto != null && professor.Foto.Length / 1024 / 1024 >= 2)
                ModelState.AddModelError("Foto", "Imagem limitada a 2 mb.");
            if (ModelState.IsValid)
            {
                //na alteração, se não foi informada a imagem, iremos manter a que já estava salva.
                if (operacao == "A" && professor.Foto == null)
                {
                    ProfessorViewModel prof = DAO.Consulta(professor.Id);
                    professor.FotoEmByte = prof.FotoEmByte;
                }
                else
                {
                    professor.FotoEmByte = ConvertImageToByte(professor.Foto);
                }
            }
        }
    }
}
