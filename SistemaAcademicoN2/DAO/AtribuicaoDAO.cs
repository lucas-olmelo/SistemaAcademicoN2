using SistemaAcademicoN2.Models;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;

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
            NomeSpListagem = "spListagem_ATRIBUICAO_TAREFA";
        }

        public List<AtribuicaoItemViewModel> Listagem(int id)
        {
            var p = new SqlParameter[]
            {
                new SqlParameter("alunoId", id),
                new SqlParameter("Ordem", "1") // 1 é o primeiro campo da tabela
            };
            var tabela = HelperDAO.ExecutaProcSelect("spListagem_AtribuicoesPorAluno", p);
            List<AtribuicaoItemViewModel> lista = new List<AtribuicaoItemViewModel>();
            foreach (DataRow registro in tabela.Rows)
                lista.Add(MontaModel(registro));
            return lista;
        }

        // ====================================================================
        // CONSULTA AVANÇADA DE ATRIBUIÇÕES
        // Chama a MESMA procedure da tela do aluno (spListagem_AtribuicoesPorAluno),
        // enviando os filtros opcionais. Os filtros vazios/zerados são ignorados pela procedure.
        //   alunoId = 0 (padrão) -> TODOS os alunos (consulta do professor)
        //   alunoId > 0          -> só as atribuições daquele aluno (consulta de entregas do aluno)
        // ====================================================================
        public List<AtribuicaoItemViewModel> ConsultaAvancadaAtribuicoes(int id, string titulo, string descricao,
            DateTime dataEntrega, decimal? pontuacaoMaxima, int cursoID, int professorID, int alunoId = 0)
        {
            SqlParameter[] p = {
                new SqlParameter("alunoId", alunoId),
                new SqlParameter("ordem", "1"),
                new SqlParameter("id", id),
                new SqlParameter("titulo", titulo),
                new SqlParameter("descricao", descricao),
                new SqlParameter("dataEntrega", dataEntrega),
                new SqlParameter("pontuacaoMaxima", (object)pontuacaoMaxima ?? DBNull.Value),
                new SqlParameter("cursoID", cursoID),
                new SqlParameter("professorID", professorID)
            };

            var tabela = HelperDAO.ExecutaProcSelect("spListagem_AtribuicoesPorAluno", p);
            var lista = new List<AtribuicaoItemViewModel>();
            foreach (DataRow dr in tabela.Rows)
                lista.Add(MontaModel(dr));

            return lista;
        }

        // ====================================================================
        // EDIÇÃO DE UMA ATRIBUIÇÃO
        // ====================================================================

        // O Consulta herdado do PadraoDAO usa a spConsulta (SELECT * da tabela), que NÃO traz
        // título da tarefa, aluno, professor etc. Por isso reaproveitamos a listagem com JOINs,
        // filtrando pelo @id da atribuição (alunoId = 0 significa "qualquer aluno").
        public override AtribuicaoItemViewModel Consulta(int id)
        {
            // Id <= 0 não pode chegar na procedure: 0 significa "sem filtro" e traria a 1ª linha.
            if (id <= 0)
                return null;

            int todosOsAlunos = 0;
            SqlParameter[] p = {
                new SqlParameter("alunoId", todosOsAlunos),
                new SqlParameter("ordem", "1"),
                new SqlParameter("id", id)
            };

            var tabela = HelperDAO.ExecutaProcSelect(NomeSpListagem, p);
            if (tabela.Rows.Count == 0)
                return null;
            return MontaModel(tabela.Rows[0]);
        }

        //====================================================================
        // RESUMO PARA O GRÁFICO DA HOME DO PROFESSOR
        // Reaproveita a consulta avançada (filtrando pelo professor dono das tarefas) e conta:
        //   Não entregue = Status "Pendente"
        //   Entregue     = qualquer outro status (Entregue ou Avaliada)
        // Cada atribuição (aluno x tarefa) conta uma vez.
        // ====================================================================
        public (int Entregues, int NaoEntregues) ResumoEntregasPorProfessor(int professorId)
        {
            var lista = ConsultaAvancadaAtribuicoes(0, "", "", SqlDateTime.MinValue.Value, null, 0, professorId);
            int naoEntregues = lista.Count(a => a.Status == "Pendente");
            return (lista.Count - naoEntregues, naoEntregues);
        }

        // Parâmetros do spUpdate_Atribuicao_Tarefa (chamada pelo Update herdado do PadraoDAO).
        // Só os campos "voláteis" são gravados: conclusão, nota, comentário e status.
        protected override SqlParameter[] CriaParametros(AtribuicaoItemViewModel model, bool incluirId = false)
        {
            SqlParameter[] parametros = new SqlParameter[5];
            parametros[0] = new SqlParameter("Id", model.Id);
            parametros[1] = new SqlParameter("DataConclusao", (object)model.DataConclusao ?? DBNull.Value);
            parametros[2] = new SqlParameter("NotaObtida", (object)model.NotaObtida ?? DBNull.Value);
            parametros[3] = new SqlParameter("ComentarioEntrega", (object)model.ComentarioEntrega ?? DBNull.Value);
            parametros[4] = new SqlParameter("Status", (object)model.Status ?? DBNull.Value);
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
                TarefaId = Convert.ToInt32(registro["TarefaId"]),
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

            // Colunas que só existem a partir da versão nova da procedure (aluno + RA).
            // O Contains evita erro caso alguma outra consulta não as traga.
            if (registro.Table.Columns.Contains("NomeAluno") && registro["NomeAluno"] != DBNull.Value)
                item.NomeAluno = registro["NomeAluno"].ToString();

            if (registro.Table.Columns.Contains("RA") && registro["RA"] != DBNull.Value)
                item.RA = registro["RA"].ToString();

            if (registro.Table.Columns.Contains("ComentarioEntrega") && registro["ComentarioEntrega"] != DBNull.Value)
                item.ComentarioEntrega = registro["ComentarioEntrega"].ToString();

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

        public void RegistrarEntregaAluno(int atribuicaoId, string comentarioEntrega = null)
        {
            SqlParameter[] parametros = new SqlParameter[]
            {
                new SqlParameter("Id", atribuicaoId),
                new SqlParameter("DataConclusao", DateTime.Now),
                new SqlParameter("Status", "Entregue"),
                new SqlParameter("ObservacaoProfessor", "Aguardando correção"),
                new SqlParameter("ComentarioEntrega", (object)comentarioEntrega ?? DBNull.Value)
            };

            HelperDAO.ExecutaProc("spEntrega_AtribuicaoTarefa", parametros);
        }
    }
}