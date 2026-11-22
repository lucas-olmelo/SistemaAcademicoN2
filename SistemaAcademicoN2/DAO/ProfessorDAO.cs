using SistemaAcademicoN2.Models;
using System.Data.SqlClient;
using System.Data;

namespace SistemaAcademicoN2.DAO
{
    public class ProfessorDAO : PadraoDAO<ProfessorViewModel>
    {
        protected override void SetTabela()
        {
            Tabela = "Professor";
        }
        protected override void SetNomeSpListagem()
        {
            NomeSpListagem = "spListagemProfessor";
        }
        protected override SqlParameter[] CriaParametros(ProfessorViewModel model, bool incluirId = false)
        {
            var parametros = new List<SqlParameter>();
            if (incluirId)
                parametros.Add(new SqlParameter("id", model.Id));
            parametros.Add(new SqlParameter("nome", model.Nome));
            parametros.Add(new SqlParameter("email", model.Email));
            return parametros.ToArray();
        }
        protected override ProfessorViewModel MontaModel(DataRow registro)
        {
            var model = new ProfessorViewModel();
            model.Id = Convert.ToInt32(registro["Id"]);
            model.Nome = registro["Nome"].ToString();
            model.Email = registro["Email"].ToString();
            return model;
        }

    }
}
