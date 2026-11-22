using SistemaAcademicoN2.Models;
using System.Data;
using System.Data.SqlClient;
using System.Reflection.Emit;

namespace SistemaAcademicoN2.DAO
{
    public class LoginDAO
    {
        public virtual UsuarioViewModel Login(string Email, string Senha)
        {
            var p = new SqlParameter[]
            {
                new SqlParameter("email", Email),
                new SqlParameter("senha", Senha)
            };

            var tabela = HelperDAO.ExecutaProcSelect("spLogin", p);

            if (tabela.Rows.Count == 0)
                return null;
            else
                return MontaModel(tabela.Rows[0]);
        }

        protected UsuarioViewModel MontaModel(DataRow registro)
        {
            UsuarioViewModel usuario = new UsuarioViewModel();
            usuario.Id = Convert.ToInt32(registro["id"]);
            usuario.Nome = registro["Nome"].ToString();
            usuario.Email = registro["Email"].ToString();
            usuario.Senha = registro["Senha"].ToString();
            usuario.FotoEmByte = registro["Foto"] == DBNull.Value ? null : registro["Foto"] as byte[];
            usuario.TipoUsuario = registro["TipoUsuario"].ToString();

            return usuario;
        }
    }
}
