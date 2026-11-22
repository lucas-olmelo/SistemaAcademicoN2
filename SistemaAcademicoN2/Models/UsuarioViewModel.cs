namespace SistemaAcademicoN2.Models
{
    public class UsuarioViewModel : PadraoViewModel
    {
        public virtual string Nome { get; set; }
        public virtual string Email { get; set; }
        public virtual string Senha { get; set; }
        public string TipoUsuario { get; set; }

        /// <summary>
        /// Imagem recebida do form pelo controller
        /// </summary>
        public IFormFile Foto { get; set; }
        /// <summary>
        /// Imagem em bytes pronta para ser salva
        /// </summary>
        public byte[] FotoEmByte { get; set; }
        /// <summary>
        /// Imagem usada para ser enviada ao form no formato para ser exibida
        /// </summary>
        public string FotoEmBase64
        {
            get
            {
                if (FotoEmByte != null)
                    return Convert.ToBase64String(FotoEmByte);
                else
                    return string.Empty;
            }
        }

    }
}
