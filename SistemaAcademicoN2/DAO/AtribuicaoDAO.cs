using SistemaAcademicoN2.Models;
using System.Data;
using System.Data.SqlClient;

namespace SistemaAcademicoN2.DAO
{
    public class AtribuicaoDAO : PadraoDAO<AtribuicaoMestreViewModel>
    {
        protected override void SetTabela()
        {
            Tabela = "Atribuicao_Tarefa";
        }
        protected override SqlParameter[] CriaParametros(AtribuicaoMestreViewModel model, bool incluirId = false)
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

        protected override AtribuicaoMestreViewModel MontaModel(DataRow registro)
        {
            throw new NotImplementedException();
        }

        public void InserirEmLote(AtribuicaoMestreViewModel model)
        {
            foreach (var item in model.Itens)
            {
                SqlParameter[] parametros = CriaParametros(model, item);
                HelperDAO.ExecutaProc("spInclui_AtribuicaoTarefa", parametros);
            }
        }
    }
}
