using SistemaAcademicoN2.Models;
using System.Data;
using System.Data.SqlClient;

namespace SistemaAcademicoN2.DAO
{
    public class AtribuicaoDAO : PadraoDAO<AtribuicaoItemViewModel>
    {
        protected override void SetTabela()
        {
            Tabela = "Atribuicao_Tarefa";
        }

        protected override void SetNomeSpListagem()
        {
            NomeSpListagem = "spListagem_AtribuicoesPorAluno";
        }

        public List<AtribuicaoItemViewModel> Listagem(int id)
        {
            var p = new SqlParameter[]
            {
                new SqlParameter("alunoId", id),
                new SqlParameter("Ordem", "1") // 1 é o primeiro campo da tabela
            };
            var tabela = HelperDAO.ExecutaProcSelect(NomeSpListagem, p);
            List<AtribuicaoItemViewModel> lista = new List<AtribuicaoItemViewModel>();
            foreach (DataRow registro in tabela.Rows)
                lista.Add(MontaModel(registro));
            return lista;
        }

        protected override SqlParameter[] CriaParametros(AtribuicaoItemViewModel model, bool incluirId = false)
        {
            SqlParameter[] parametros = new SqlParameter[3];
            parametros[0] = new SqlParameter("Id", model.Id);
            parametros[1] = new SqlParameter("TarefaId", model.TarefaId);
            parametros[2] = new SqlParameter("DataAtribuicao", model.DataAtribuicao);
            return parametros;
        }

        protected SqlParameter[] CriaParametros(AtribuicaoMestreViewModel mestre, AtribuicaoItemViewModel item)
        {
            SqlParameter[] parametros = new SqlParameter[4];
            parametros[0] = new SqlParameter("TarefaId", mestre.TarefaId);
            parametros[1] = new SqlParameter("AlunoId", item.AlunoId);
            parametros[2] = new SqlParameter("DataAtribuicao", mestre.DataAtribuicao == DateTime.MinValue ? DateTime.Now : mestre.DataAtribuicao);
            parametros[3] = new SqlParameter("Status", string.IsNullOrEmpty(item.Status) ? "Pendente" : item.Status);
            return parametros;
        }

        protected override AtribuicaoItemViewModel MontaModel(DataRow registro)
        {
            AtribuicaoItemViewModel item = new AtribuicaoItemViewModel()
            {
                Id = Convert.ToInt32(registro["Id"]),
                AlunoId = Convert.ToInt32(registro["AlunoId"]),
                DataAtribuicao = Convert.ToDateTime(registro["DataAtribuicao"]),
                Status = registro["Status"].ToString(),
                DataConclusao = registro["DataConclusao"] != DBNull.Value ? Convert.ToDateTime(registro["DataConclusao"]) : (DateTime?)null,
                NotaObtida = registro["NotaObtida"] != DBNull.Value ? Convert.ToDecimal(registro["NotaObtida"]) : (decimal?)null,
                TituloTarefa = registro["Titulo"].ToString(),
                DescricaoTarefa = registro["Descricao"].ToString(),
                DataEntrega = registro["DataEntrega"] != DBNull.Value ? Convert.ToDateTime(registro["DataEntrega"]) : (DateTime?)null,
                PontuacaoMaxima = registro["PontuacaoMaxima"] != DBNull.Value ? Convert.ToDecimal(registro["PontuacaoMaxima"]) : 0,
                NomeProfessor = registro["NomeProfessor"] != DBNull.Value ? registro["NomeProfessor"].ToString() : string.Empty
            };

            return item;
        }

        public void InserirEmLote(AtribuicaoMestreViewModel model)
        {
            foreach (var item in model.Itens)
            {
                SqlParameter[] parametros = CriaParametros(model, item);
                HelperDAO.ExecutaProc("spInclui_AtribuicaoTarefa", parametros);
            }
        }

        public void RegistrarEntregaAluno(int atribuicaoId)
        {
            SqlParameter[] parametros = new SqlParameter[]
            {
                new SqlParameter("Id", atribuicaoId),
                new SqlParameter("DataConclusao", DateTime.Now),
                new SqlParameter("Status", "Entregue"),
                new SqlParameter("ObservacaoProfessor", "Aguardando correção")
            };

            HelperDAO.ExecutaProc("spEntrega_AtribuicaoTarefa", parametros);
        }
    }
}
