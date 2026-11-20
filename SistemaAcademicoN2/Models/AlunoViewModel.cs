namespace SistemaAcademicoN2.Models
{
    public class AlunoViewModel : UsuarioViewModel
    {
        public string RA { get; set; }
        public int CursoID { get; set; }

        //Para o JOIN
        public string NomeCurso { get; set; }
    }
}
