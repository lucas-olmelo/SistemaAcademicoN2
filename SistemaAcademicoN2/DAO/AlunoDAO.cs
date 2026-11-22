using SistemaAcademicoN2.Models;
using System.Data;
using System.Data.SqlClient;
using System.Data;

namespace SistemaAcademicoN2.DAO
{
    public class AlunoDAO : PadraoDAO<AlunoViewModel>
    {
        protected override void SetTabela()
        {
            Tabela = "Alunos";
        }

        protected override void SetNomeSpListagem()
        {
            NomeSpListagem = "spListagemAlunos";
        }
        /// <summary>
        /// Recebe uma registro e e preenche um objeto AlunoViewModel
        /// </summary>
        /// <param name="registro">1 registro (linha) do DataTable</param>
        /// <returns>Objeto com os atributos preenchidos</returns>
        protected override AlunoViewModel MontaModel(DataRow registro)
        {
            AlunoViewModel aluno = new AlunoViewModel();
            aluno.Id = Convert.ToInt32(registro["id"]);
            aluno.Nome = registro["Nome"].ToString();
            aluno.RA = registro["RA"].ToString();
            aluno.Email = registro["Email"].ToString();
            aluno.Senha = registro["Senha"].ToString();
            aluno.CursoID = Convert.ToInt32(registro["CursoId"]);
            aluno.FotoEmByte = registro["Foto"] == DBNull.Value ? null : registro["Foto"] as byte[];

            if (registro.Table.Columns.Contains("NomeCurso") && registro["NomeCurso"] != DBNull.Value)
            {
                aluno.NomeCurso = registro["NomeCurso"].ToString();
            }

            return aluno;
        }

        protected override SqlParameter[] CriaParametros(AlunoViewModel aluno, bool incluirId = false)
        {
            object imgByte = aluno.FotoEmByte;
            if (imgByte == null)
                imgByte = DBNull.Value;

            var parametros = new List<SqlParameter>();

            if (incluirId)
                parametros.Add(new SqlParameter("Id", aluno.Id));

            parametros.Add(new SqlParameter("Nome", aluno.Nome));
            parametros.Add(new SqlParameter("RA", aluno.RA));
            parametros.Add(new SqlParameter("Email", aluno.Email));
            parametros.Add(new SqlParameter("Senha", aluno.Senha));
            parametros.Add(new SqlParameter("Foto", imgByte));
            parametros.Add(new SqlParameter("CursoId", aluno.CursoID));

            return parametros.ToArray();
        }
    }
}
