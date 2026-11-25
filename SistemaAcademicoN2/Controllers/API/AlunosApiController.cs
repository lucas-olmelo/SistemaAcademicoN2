using Microsoft.AspNetCore.Mvc;
using SistemaAcademicoN2.DAO;
using SistemaAcademicoN2.Models;

namespace SistemaAcademicoN2.Controllers.Api
{
    [ApiController]
    [Route("api/alunos")]
    public class AlunosApiController : ControllerBase
    {
        // GET: api/alunos
        /// <summary>
        /// Lista todos os alunos cadastrados no sistema (ocultando o campo de senha).
        /// </summary>
        /// <returns>Lista de alunos.</returns>
        [HttpGet]
        [ProducesResponseType(typeof(List<AlunoViewModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult GetTodos()
        {
            try
            {
                AlunoDAO dao = new AlunoDAO();
                var alunos = dao.Listagem()
                    .Select(a => new
                    {
                        a.Id,
                        a.RA,
                        a.Nome,
                        a.Email,
                        a.CursoID,
                        a.NomeCurso
                    });

                return Ok(alunos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao buscar alunos.", detalhe = ex.Message });
            }
        }

        // GET: api/alunos/5
        /// <summary>
        /// Consulta os dados cadastrais de um aluno específico pelo seu ID.
        /// </summary>
        /// <param name="id">ID do aluno.</param>
        /// <returns>Dados do aluno solicitado.</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(AlunoViewModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult GetPorId(int id)
        {
            try
            {
                AlunoDAO dao = new AlunoDAO();
                var aluno = dao.Consulta(id);

                if (aluno == null)
                    return NotFound(new { mensagem = "Aluno não encontrado." });

                return Ok(new
                {
                    aluno.Id,
                    aluno.RA,
                    aluno.Nome,
                    aluno.Email,
                    aluno.CursoID,
                    aluno.NomeCurso
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao consultar aluno.", detalhe = ex.Message });
            }
        }

        // GET: api/alunos/curso/2
        /// <summary>
        /// Lista todos os alunos matriculados em um determinado curso.
        /// </summary>
        /// <param name="cursoId">ID do curso.</param>
        /// <returns>Lista de alunos do curso informado.</returns>
        [HttpGet("curso/{cursoId}")]
        [ProducesResponseType(typeof(List<AlunoViewModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult GetPorCurso(int cursoId)
        {
            try
            {
                AlunoDAO dao = new AlunoDAO();
                var alunos = dao.ListagemPorFk("CursoId", cursoId)
                    .Select(a => new
                    {
                        a.Id,
                        a.RA,
                        a.Nome,
                        a.Email,
                        a.CursoID,
                        a.NomeCurso
                    });

                return Ok(alunos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao filtrar alunos por curso.", detalhe = ex.Message });
            }
        }
    }
}