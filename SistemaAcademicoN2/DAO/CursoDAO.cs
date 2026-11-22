using SistemaAcademicoN2.Models;
using System.Data.SqlClient;
using System.Data;

namespace SistemaAcademicoN2.DAO
{
    public class CursoDAO : PadraoDAO<CursoViewModel>
    {
        protected override void SetTabela()
        {
            Tabela = "Curso";
        }
        protected override void SetNomeSpListagem()
        {
            NomeSpListagem = "spListagemCurso";
        }
        protected override SqlParameter[] CriaParametros(CursoViewModel model, bool incluirId = false)
        {
            var parametros = new List<SqlParameter>();
            if (incluirId)
                parametros.Add(new SqlParameter("id", model.Id));
            parametros.Add(new SqlParameter("nome", model.Nome));
            parametros.Add(new SqlParameter("periodo", model.Periodo));
            parametros.Add(new SqlParameter("cargaHoraria", model.CargaHoraria));
            parametros.Add(new SqlParameter("professorID", model.ProfessorID));
            return parametros.ToArray();
        }
        protected override CursoViewModel MontaModel(DataRow registro)
        {
            var model = new CursoViewModel();
            model.Id = Convert.ToInt32(registro["Id"]);
            model.Nome = registro["Nome"].ToString();
            model.Periodo = registro["Periodo"].ToString();
            model.CargaHoraria = Convert.ToInt32(registro["CargaHoraria"]);
            model.ProfessorID = Convert.ToInt32(registro["ProfessorID"]);
            model.NomeProfessor = registro["NomeProfessor"].ToString();
            return model;
        }

    }
}
