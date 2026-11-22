using SistemaAcademicoN2.Models;
using System.Data.SqlClient;
using System.Data;

namespace SistemaAcademicoN2.DAO
{
    public class TarefaDAO : PadraoDAO<TarefaViewModel>
    {
        protected override void SetTabela()
        {
            Tabela = "Tarefas";
        }

        protected override void SetNomeSpListagem()
        {
            NomeSpListagem = "spListagemTarefas";
        }

        protected override TarefaViewModel MontaModel(DataRow registro)
        {
            TarefaViewModel tarefa = new TarefaViewModel();
            tarefa.Id = Convert.ToInt32(registro["Id"]);
            tarefa.Titulo = Convert.ToString(registro["Titulo"]);
            tarefa.Descricao = Convert.ToString(registro["Descricao"]);
            tarefa.DataEntrega = Convert.ToDateTime(registro["DataEntrega"]);
            tarefa.PontuacaoMaxima = Convert.ToDecimal(registro["PontuacaoMaxima"]);
            tarefa.ProfessorID = Convert.ToInt32(registro["ProfessorID"]);
            tarefa.CursoID = Convert.ToInt32(registro["CursoID"]);

            if (registro.Table.Columns.Contains("NomeCurso") && registro["NomeCurso"] != DBNull.Value)
            {
                tarefa.NomeDisciplina = registro["NomeCurso"].ToString();
            }

            if (registro.Table.Columns.Contains("NomeProfessor") && registro["NomeProfessor"] != DBNull.Value)
            {
                tarefa.NomeProfessor = registro["NomeProfessor"].ToString();
            }

            return tarefa;
        }

        protected override SqlParameter[] CriaParametros(TarefaViewModel model, bool incluirId = false)
        {
            var p = new SqlParameter[]
            {
                new SqlParameter("titulo", model.Titulo),
                new SqlParameter("descricao", model.Descricao),
                new SqlParameter("dataEntrega", model.DataEntrega),
                new SqlParameter("pontuacaoMaxima", model.PontuacaoMaxima),
                new SqlParameter("professorID", model.ProfessorID),
                new SqlParameter("cursoID", model.CursoID)
            };
            if (incluirId)
            {
                p[0] = new SqlParameter("id", model.Id);
            }
            return p;
        }
        public List<TarefaViewModel> ConsultaAvancadaTarefas(int id,string titulo,string descricao,DateTime dataEntrega,
            decimal? pontuacaoMaxima,int cursoID,int professorID)
        {
            SqlParameter[] p = {
        new SqlParameter("id", id),
        new SqlParameter("titulo", titulo),
        new SqlParameter("descricao", descricao),
        new SqlParameter("dataEntrega", dataEntrega),
        new SqlParameter("pontuacaoMaxima", (object)pontuacaoMaxima ?? DBNull.Value),
        new SqlParameter("cursoID", cursoID),
        new SqlParameter("professorID", professorID)
    };

            var tabela = HelperDAO.ExecutaProcSelect("spConsultaAvancadaTarefas", p);
            var lista = new List<TarefaViewModel>();
            foreach (DataRow dr in tabela.Rows)
                lista.Add(MontaModel(dr));

            return lista;
        }

    }
}
