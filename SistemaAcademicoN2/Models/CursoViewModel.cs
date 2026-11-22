namespace SistemaAcademicoN2.Models
{
    public class CursoViewModel : PadraoViewModel
    {
        public string Nome { get; set; }
        public string Periodo { get; set; }
        public int CargaHoraria { get; set; }
        public int ProfessorID { get; set; } // Foreign Key
        public string NomeProfessor { get; set; } // Para o JOIN
    }
}
