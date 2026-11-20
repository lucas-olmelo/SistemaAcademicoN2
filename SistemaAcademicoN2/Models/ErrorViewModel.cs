namespace SistemaAcademicoN2.Models
{
    public class ErrorViewModel
    {
        public ErrorViewModel(string erro)
        {
            this.Erro = erro;
        }
        public ErrorViewModel(string erro, string mensagem)
        {
            this.Erro = erro;
            this.Mensagem = mensagem;
        }
        public ErrorViewModel()
        {
        }
        public string Erro { get; set; }
        public string Mensagem { get; set; }
        public string RequestId { get; set; }
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
