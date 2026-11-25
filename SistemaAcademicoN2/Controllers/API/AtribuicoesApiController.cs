using Microsoft.AspNetCore.Mvc;
using SistemaAcademicoN2.DAO;
using SistemaAcademicoN2.Models;

namespace SistemaAcademicoN2.Controllers.Api
{
    [ApiController]
    [Route("api/atribuicoes")]
    public class AtribuicoesApiController : ControllerBase
    {
        /// <summary>
        /// Lista todas as atribuições de tarefas com os dados associados (aluno, curso, tarefa, status e notas).
        /// </summary>
        /// <returns>Lista completa de atribuições cadastradas.</returns>
        [HttpGet]
        [ProducesResponseType(typeof(List<AtribuicaoItemViewModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult GetTodas()
        {
            try
            {
                AtribuicaoDAO dao = new AtribuicaoDAO();
                var lista = dao.Listagem();
                return Ok(lista);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao listar atribuições.", detalhe = ex.Message });
            }
        }

        /// <summary>
        /// Consulta os detalhes de uma atribuição de tarefa específica pelo seu ID.
        /// </summary>
        /// <param name="id">ID da atribuição de tarefa.</param>
        /// <returns>Dados detalhados da atribuição solicitada.</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(AtribuicaoItemViewModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult GetPorId(int id)
        {
            try
            {
                AtribuicaoDAO dao = new AtribuicaoDAO();
                var atribuicao = dao.Consulta(id);

                if (atribuicao == null)
                    return NotFound(new { mensagem = "Atribuição não encontrada." });

                return Ok(atribuicao);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao consultar atribuição.", detalhe = ex.Message });
            }
        }

        /// <summary>
        /// Lista todas as tarefas atribuídas a um aluno específico.
        /// </summary>
        /// <param name="alunoId">ID do aluno.</param>
        /// <returns>Lista de tarefas e notas vinculadas ao aluno.</returns>
        [HttpGet("aluno/{alunoId}")]
        [ProducesResponseType(typeof(List<AtribuicaoItemViewModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult GetPorAluno(int alunoId)
        {
            try
            {
                AtribuicaoDAO dao = new AtribuicaoDAO();
                var lista = dao.Listagem(alunoId);
                return Ok(lista);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao buscar atribuições do aluno.", detalhe = ex.Message });
            }
        }

        /// <summary>
        /// Filtra as atribuições de tarefas por status (Pendente, Entregue ou Avaliada).
        /// </summary>
        /// <param name="status">Status desejado para filtragem.</param>
        /// <returns>Lista de atribuições que correspondem ao status informado.</returns>
        [HttpGet("status/{status}")]
        [ProducesResponseType(typeof(List<AtribuicaoItemViewModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult GetPorStatus(string status)
        {
            try
            {
                AtribuicaoDAO dao = new AtribuicaoDAO();
                var lista = dao.Listagem()
                    .Where(a => a.Status != null && a.Status.Equals(status, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                return Ok(lista);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao filtrar atribuições por status.", detalhe = ex.Message });
            }
        }
    }
}