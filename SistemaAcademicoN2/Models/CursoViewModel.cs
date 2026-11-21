using SistemaAcademicoN2.Controllers;

namespace SistemaAcademicoN2.Models
{
    public class CursoViewModel : PadraoViewModel
    {
        public string Nome { get; set; }
        public string Periodo { get; set; }
        public int CargaHoraria { get; set; }
        public int ProfessorId { get; set; }

        //Para o JOIN
        public string NomeProfessor { get; set; }
    }
}
