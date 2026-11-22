namespace SistemaAcademicoN2.Models
{
    public class TarefaViewModel : PadraoViewModel
    {
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public DateTime DataEntrega { get; set; }
        public decimal PontuacaoMaxima { get; set; }
        public int ProfessorID { get; set; } // Foreign Key
        public int CursoID { get; set; } // Foreign Key
        public string NomeProfessor { get; set; } // Para o JOIN
        public string NomeDisciplina { get; set; } // Para o JOIN
    }
}
