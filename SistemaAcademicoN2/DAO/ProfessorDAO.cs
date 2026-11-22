using SistemaAcademicoN2.Models;
using System.Data;
using System.Data.SqlClient;
using System.Data;

namespace SistemaAcademicoN2.DAO
{
    public class ProfessorDAO : PadraoDAO<ProfessorViewModel>
    {
        protected override void SetTabela()
        {
            Tabela = "Professores";
        }

        /// <summary>
        /// Recebe uma registro e e preenche um objeto AlunoViewModel
        /// </summary>
        /// <param name="registro">1 registro (linha) do DataTable</param>
        /// <returns>Objeto com os atributos preenchidos</returns>
        protected override ProfessorViewModel MontaModel(DataRow registro)
        {
            ProfessorViewModel professor = new ProfessorViewModel();
            professor.Id = Convert.ToInt32(registro["id"]);
            professor.Nome = registro["Nome"].ToString();
            professor.Email = registro["Email"].ToString();
            professor.Senha = registro["Senha"].ToString();
            professor.Titulo = registro["Titulacao"].ToString();
            professor.Departamento = registro["Departamento"].ToString();
            professor.FotoEmByte = registro["Foto"] == DBNull.Value ? null : registro["Foto"] as byte[];

            return professor;
        }

        protected override SqlParameter[] CriaParametros(ProfessorViewModel professor, bool incluirId = false)
        {
            object imgByte = professor.FotoEmByte;
            if (imgByte == null)
                imgByte = DBNull.Value;

            var parametros = new List<SqlParameter>();

            if (incluirId)
                parametros.Add(new SqlParameter("Id", professor.Id));

            parametros.Add(new SqlParameter("Nome", professor.Nome));
            parametros.Add(new SqlParameter("Email", professor.Email));
            parametros.Add(new SqlParameter("Senha", professor.Senha));
            parametros.Add(new SqlParameter("Foto", imgByte));
            parametros.Add(new SqlParameter("Titulacao", professor.Titulo));
            parametros.Add(new SqlParameter("Departamento", professor.Departamento));

            return parametros.ToArray();
        }

    }
}
