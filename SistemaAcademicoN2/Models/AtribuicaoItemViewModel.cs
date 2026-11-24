using System.Reflection.Emit;

namespace SistemaAcademicoN2.Models
{
    public class AtribuicaoItemViewModel : PadraoViewModel
    {
        public int AlunoId { get; set; }
        public string NomeAluno { get; set; }
        public string RA { get; set; }
        public int TarefaId { get; set; }

        public string TituloTarefa { get; set; }

        public string DescricaoTarefa { get; set; }
        public string ComentarioEntrega { get; set; }

        public DateTime DataAtribuicao { get; set; }

        public DateTime? DataEntrega { get; set; }
        public DateTime? DataConclusao { get; set; }
        public string Status { get; set; }
        public decimal? NotaObtida { get; set; }
        public decimal PontuacaoMaxima { get; set; }
        public string NomeProfessor { get; set; }
    }
}
