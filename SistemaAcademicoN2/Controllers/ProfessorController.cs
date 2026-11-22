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

            if (string.IsNullOrEmpty(professor.Nome))
                ModelState.AddModelError("Nome", "Preencha o nome.");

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
