using Microsoft.AspNetCore.Mvc;
using SistemaAcademicoN2.DAO;
using SistemaAcademicoN2.Models;

namespace SistemaAcademicoN2.Controllers
{
    // Edição dos campos voláteis de uma atribuição (data de conclusão, nota e comentário).
    // Herda do CrudController, então Edit(id) e Save(model, operacao) já existem prontos;
    // aqui só personalizamos o que é específico da atribuição.
    // Apenas professores acessam (regra herdada do PadraoController).
    public class AtribuicaoController : CrudController<AtribuicaoItemViewModel>
    {
        public AtribuicaoController()
        {
            DAO = new AtribuicaoDAO();
            GeraProximoId = false;        // não há inclusão por aqui, só edição
            NomeViewIndex = "Index";      // usado nos redirects herdados (tratado no Save abaixo)
            NomeViewForm = "Form";        // Views/Atribuicao/Form.cshtml
        }

        protected override void ValidaDados(AtribuicaoItemViewModel model, string operacao)
        {
            base.ValidaDados(model, operacao);   // limpa o ModelState e valida o Id

            // Os dados fixos (pontuação máxima, data de atribuição...) vêm do banco,
            // nunca do formulário, para não depender do que foi postado.
            AtribuicaoItemViewModel original = DAO.Consulta(model.Id);
            if (original == null)
                return;                          // o base já registrou "Este registro não existe!"

            if (model.NotaObtida.HasValue && (model.NotaObtida < 0 || model.NotaObtida > original.PontuacaoMaxima))
                ModelState.AddModelError("NotaObtida", "A nota deve estar entre 0 e " + original.PontuacaoMaxima + "!");

            if (model.DataConclusao.HasValue && model.DataConclusao.Value.Date < original.DataAtribuicao.Date)
                ModelState.AddModelError("DataConclusao", "A data de conclusão não pode ser anterior à data de atribuição!");

            if (!string.IsNullOrEmpty(model.ComentarioEntrega) && model.ComentarioEntrega.Length > 500)
                ModelState.AddModelError("ComentarioEntrega", "O comentário pode ter no máximo 500 caracteres!");

            // Regra do Status: é calculado aqui, o usuário não escolhe.
            //   com nota            -> Avaliada
            //   só data de conclusão -> Entregue
            //   nenhum dos dois     -> Pendente
            if (model.NotaObtida.HasValue)
                model.Status = "Avaliada";
            else if (model.DataConclusao.HasValue)
                model.Status = "Entregue";
            else
                model.Status = "Pendente";
        }

        // Chamado no Edit e quando o Save volta para o formulário por erro de validação.
        // Os campos somente-leitura do Form não são confiáveis no POST, então são recarregados do banco.
        protected override void PreencheDadosParaView(string Operacao, AtribuicaoItemViewModel model)
        {
            base.PreencheDadosParaView(Operacao, model);

            AtribuicaoItemViewModel original = DAO.Consulta(model.Id);
            if (original != null)
            {
                model.AlunoId = original.AlunoId;
                model.NomeAluno = original.NomeAluno;
                model.RA = original.RA;
                model.TarefaId = original.TarefaId;
                model.TituloTarefa = original.TituloTarefa;
                model.DescricaoTarefa = original.DescricaoTarefa;
                model.DataAtribuicao = original.DataAtribuicao;
                model.DataEntrega = original.DataEntrega;
                model.PontuacaoMaxima = original.PontuacaoMaxima;
                model.NomeProfessor = original.NomeProfessor;
            }
        }

        // O Save herdado, em caso de sucesso, redireciona para a "Index" deste controller,
        // que não existe para atribuições. Então, se deu certo, voltamos à consulta avançada.
        public override IActionResult Save(AtribuicaoItemViewModel model, string Operacao)
        {
            IActionResult resultado = base.Save(model, Operacao);

            if (resultado is RedirectToActionResult)
                return RedirectToAction("ExibeConsultaAvancada", "Tarefa");

            return resultado;
        }
    }
}