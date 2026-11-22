namespace SistemaAcademicoN2.Models
{
    public class AtribuicaoItemViewModel : PadraoViewModel
    {
        public int AlunoId { get; set; }
        public string NomeAluno { get; set; }
        public string RA { get; set; }
        public string Status { get; set; }
        public decimal? NotaObtida { get; set; }
    }
}
