using SistemaAcademicoN2.Models;
using System.Data.SqlClient;
using System.Data;

namespace SistemaAcademicoN2.DAO
{
    public class AlunoDAO : PadraoDAO<AlunoViewModel>
    {
        protected override void SetTabela()
        {
            Tabela = "Aluno";
        }
        protected override void SetNomeSpListagem()
        {
            NomeSpListagem = "spListagemAluno";
        }
        protected override SqlParameter[] CriaParametros(AlunoViewModel model, bool incluirId = false)
        {
            var parametros = new List<SqlParameter>();
            if (incluirId)
                parametros.Add(new SqlParameter("Id", model.Id));
            parametros.Add(new SqlParameter("RA", model.RA));
            parametros.Add(new SqlParameter("nome", model.Nome));
            parametros.Add(new SqlParameter("cursoId", model.CursoID));
            parametros.Add(new SqlParameter("email", model.Email));
            parametros.Add(new SqlParameter("senha", model.Senha));
            parametros.Add(new SqlParameter("foto", model.Foto != null ? model.Foto.FileName : DBNull.Value));
            return parametros.ToArray();
        }

        protected override AlunoViewModel MontaModel(DataRow registro)
        {
            var model = new AlunoViewModel();
            model.Id = Convert.ToInt32(registro["Id"]);
            model.RA = registro["RA"].ToString();
            model.Nome = registro["Nome"].ToString();
            model.Email = registro["Email"].ToString();
            model.Senha = registro["Senha"].ToString();
            model.Foto = registro["Foto"] != DBNull.Value ? new FormFile(null, 0, 0, null, registro["Foto"].ToString()) : null;
            return model;
        }
    }
}
