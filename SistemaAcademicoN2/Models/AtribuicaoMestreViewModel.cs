namespace SistemaAcademicoN2.Models
{
    public class AtribuicaoMestreViewModel : PadraoViewModel
    {
        public int CursoId { get; set; }
        public int TarefaId { get; set; }
        public DateTime DataAtribuicao { get; set; }
        public List<AtribuicaoItemViewModel> Itens { get; set; } = new List<AtribuicaoItemViewModel>();
    }
}
