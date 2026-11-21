using SistemaAcademicoN2.Models;
using System.Data;
using System.Data.SqlClient;
using System.Reflection.Emit;

namespace SistemaAcademicoN2.DAO
{
    public class CursoDAO : PadraoDAO<CursoViewModel>
    {
        protected override SqlParameter[] CriaParametros(CursoViewModel curso, bool incluirId = false)
        {
            var parametros = new List<SqlParameter>();

            if (incluirId)
                parametros.Add(new SqlParameter("Id", curso.Id));

            parametros.Add(new SqlParameter("Nome", curso.Nome));
            parametros.Add(new SqlParameter("Periodo", curso.Periodo));
            parametros.Add(new SqlParameter("CargaHoraria", curso.CargaHoraria));
            parametros.Add(new SqlParameter("ProfessorId", curso.ProfessorId));

            return parametros.ToArray();
        }

        protected override CursoViewModel MontaModel(DataRow registro)
        {
            CursoViewModel curso = new CursoViewModel()
            {
                Id = Convert.ToInt32(registro["Id"]),
                Nome = registro["Nome"].ToString(),
                Periodo = registro["Periodo"].ToString(),
                CargaHoraria = Convert.ToInt32(registro["CargaHoraria"]),
                ProfessorId = Convert.ToInt32(registro["ProfessorId"])
            };

            if (registro.Table.Columns.Contains("NomeProfessor") && registro["NomeProfessor"] != DBNull.Value)
            {
                curso.NomeProfessor = registro["NomeProfessor"].ToString();
            }

            return curso;
        }

        protected override void SetNomeSpListagem()
        {
            NomeSpListagem = "spListagemCursos";
        }

        protected override void SetTabela()
        {
            Tabela = "Cursos";
        }

    }
}
