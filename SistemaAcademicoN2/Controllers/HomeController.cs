using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemaAcademicoN2.DAO;
using SistemaAcademicoN2.Models;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Diagnostics;

namespace SistemaAcademicoN2.Controllers
{
    public class HomeController : PadraoController
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Sobre()
        {
            return View();
        }

        public IActionResult Professor()
        {
            try
            {
                PreparaTelaProfessor();
                var model = new AtribuicaoMestreViewModel();
                model.DataAtribuicao = DateTime.Now;
                return View(model);
            }
            catch (Exception erro)
            {
                return View("Error", new ErrorViewModel(erro.ToString()));
            }
        }

        // Dados que a view Professor.cshtml precisa (também usado quando o SalvarAtribuicao volta para ela)
        private void PreparaTelaProfessor()
        {
            // Combos + URL do AJAX da consulta avançada embutida na view.
            // Obs.: o formulário de atribuição (hoje comentado na view) usava PreparaListaCursosParaCombo(),
            // que escreve em ViewBag.Cursos; se reativá-lo, ele precisará de outro nome de ViewBag.
            PreparaCombosConsultaAvancada("/Tarefa/ObtemDadosConsultaAvancada");

            // Gráfico (partial Shared/_GraficoEntregas.cshtml): entregue x não entregue
            int professorId = int.Parse(HttpContext.Session.GetString("Id") ?? "0");
            var resumo = new AtribuicaoDAO().ResumoEntregasPorProfessor(professorId);
            ViewBag.QtdEntregue = resumo.Entregues;
            ViewBag.QtdNaoEntregue = resumo.NaoEntregues;
            ViewBag.TituloGrafico = "Status de Entrega das Atividades";
            ViewBag.UnidadeGrafico = "atribuições";
        }

        public IActionResult Aluno()
        {
            try
            {
                int IdAluno = int.Parse(HttpContext.Session.GetString("Id"));
                ViewBag.Curso = new CursoDAO().Consulta(new AlunoDAO().Consulta(IdAluno).CursoID).Nome;

                AtribuicaoDAO DAO = new AtribuicaoDAO();
                List<AtribuicaoItemViewModel> lista = DAO.Listagem(IdAluno);

                // Gráfico (partial Shared/_GraficoEntregas.cshtml): mesma regra do professor,
                // "Pendente" = não entregue; qualquer outro status = entregue
                int naoEntregues = lista.Count(a => a.Status == "Pendente");
                ViewBag.QtdEntregue = lista.Count - naoEntregues;
                ViewBag.QtdNaoEntregue = naoEntregues;
                ViewBag.TituloGrafico = "Status de Entrega das Tarefas";
                ViewBag.UnidadeGrafico = "tarefas";

                return View("Aluno", lista);
            }
            catch (Exception erro)
            {
                return View("Error", new ErrorViewModel(erro.ToString()));
            }
        }


        public IActionResult SalvarAtribuicao(AtribuicaoMestreViewModel model)
        {
            try
            {
                ValidaDados(model);
                if (ModelState.IsValid == false)
                {
                    return View("Professor", model);
                }
                else
                {
                    AtribuicaoDAO dao = new AtribuicaoDAO();
                    dao.InserirEmLote(model);
                    TempData["Sucesso"] = $"Tarefa atribuída com sucesso para {model.Itens.Count} aluno(s)!";
                    return RedirectToAction("Professor");
                }
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                // Erro 2627/2601: Violação da constraint UNIQUE (TarefaId, AlunoId)
                TempData["Erro"] = "Um ou mais alunos selecionados já possuem esta tarefa atribuída.";
                return RedirectToAction("Professor");
            }
            catch (Exception erro)
            {
                return View("Error", new ErrorViewModel(erro.ToString()));
            }
        }

        public IActionResult ConcluirTarefa(int id, string comentarioEntrega)
        {
            try
            {
                // 1. Recupera o ID do aluno logado na Session (ajuste a chave se usar outro nome)
                int? alunoLogadoId = int.Parse(HttpContext.Session.GetString("Id"));

                if (alunoLogadoId == null)
                {
                    return RedirectToAction("Login", "Home");
                }

                AtribuicaoDAO dao = new AtribuicaoDAO();

                /*
                var atribuicao = dao.Consulta(id);

                // 2. Validação de segurança: garante que a tarefa existe e pertence ao aluno logado
                if (atribuicao == null || atribuicao.AlunoId != alunoLogadoId.Value)
                {
                    TempData["Erro"] = "Tarefa não encontrada ou acesso não permitido.";
                    return RedirectToAction("Aluno");
                }

                // 3. Evita reenvio caso já tenha sido entregue ou avaliada
                if (atribuicao.Status != "Pendente")
                {
                    TempData["Erro"] = "Esta tarefa já foi entregue anteriormente.";
                    return RedirectToAction("Aluno");
                }
                */

                // 4. Registra a entrega no banco
                dao.RegistrarEntregaAluno(id, string.IsNullOrWhiteSpace(comentarioEntrega) ? null : comentarioEntrega.Trim());

                TempData["Sucesso"] = "Tarefa entregue com sucesso!";
                return RedirectToAction("Aluno");
            }
            catch (Exception ex)
            {
                TempData["Erro"] = "Erro ao registrar entrega: " + ex.Message;
                return RedirectToAction("Aluno");
            }
        }

        // ====================================================================
        // CONSULTA DE ENTREGAS DO ALUNO (notas)
        // Reaproveita a view Tarefa/ConsultaAvancada.cshtml e o AJAX do site.js.
        // O id do aluno vem SEMPRE da sessão, nunca da requisição.
        // ====================================================================
        private bool EhAluno()
        {
            return HttpContext.Session.GetString("TipoUsuario") == "Aluno";
        }

        public IActionResult ConsultaNotas()
        {
            try
            {
                if (!EhAluno())
                    return RedirectToAction("Professor");

                PreparaCombosConsultaAvancada("/Home/ObtemDadosConsultaNotas");
                return View("~/Views/Tarefa/ConsultaAvancada.cshtml");
            }
            catch (Exception erro)
            {
                return View("Error", new ErrorViewModel(erro.Message));
            }
        }

        public IActionResult ObtemDadosConsultaNotas(int id, string titulo, string descricao, DateTime dataEntrega,
                                                     decimal? pontuacaoMaxima, int cursoID, int professorID)
        {
            try
            {
                if (!EhAluno())
                    return Json(new { erro = true, msg = "Acesso não permitido." });

                int alunoId = int.Parse(HttpContext.Session.GetString("Id"));

                if (string.IsNullOrEmpty(titulo))
                    titulo = "";

                if (string.IsNullOrEmpty(descricao))
                    descricao = "";

                if (dataEntrega.Date == DateTime.MinValue)
                    dataEntrega = SqlDateTime.MinValue.Value;

                var lista = new AtribuicaoDAO()
                    .ConsultaAvancadaAtribuicoes(id, titulo, descricao, dataEntrega, pontuacaoMaxima, cursoID, professorID, alunoId)
                    .Where(a => a.NotaObtida.HasValue)      // só entregas que já têm nota
                    .ToList();

                return PartialView("pvGridNotas", lista);
            }
            catch (Exception erro)
            {
                return Json(new { erro = true, msg = erro.Message });
            }
        }

        // Detalhe (somente leitura) de uma entrega: reaproveita o Atribuicao/Form.cshtml
        public IActionResult DetalheNota(int id)
        {
            try
            {
                if (!EhAluno())
                    return RedirectToAction("Professor");

                int alunoId = int.Parse(HttpContext.Session.GetString("Id"));
                AtribuicaoItemViewModel model = new AtribuicaoDAO().Consulta(id);

                // Segurança: a atribuição precisa existir e pertencer ao aluno logado
                if (model == null || model.AlunoId != alunoId)
                {
                    TempData["Erro"] = "Entrega não encontrada ou acesso não permitido.";
                    return RedirectToAction("Aluno");
                }

                ViewBag.Operacao = "A";
                ViewBag.SomenteLeitura = true;
                return View("~/Views/Atribuicao/Form.cshtml", model);
            }
            catch (Exception erro)
            {
                return View("Error", new ErrorViewModel(erro.Message));
            }
        }

        private void ValidaDados(AtribuicaoMestreViewModel model)
        {
            ModelState.Clear();

            if (model.TarefaId <= 0)
            {
                ModelState.AddModelError("TarefaId", "Selecione uma tarefa válida.");
            }

            if (model.Itens == null || model.Itens.Count == 0)
            {
                ModelState.AddModelError("Itens", "Adicione pelo menos um aluno antes de salvar.");
            }
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        private void PreparaListaCursosParaCombo()
        {
            CursoDAO cursoDao = new CursoDAO();
            int Id = int.Parse(HttpContext.Session.GetString("Id") ?? "0");
            var cursos = cursoDao.ListagemPorFk("ProfessorId", Id);
            List<SelectListItem> listaCurso = new List<SelectListItem>();

            listaCurso.Add(new SelectListItem("Selecione um curso...", "0"));

            foreach (var curso in cursos)
            {
                SelectListItem item = new SelectListItem(curso.Nome, curso.Id.ToString());
                listaCurso.Add(item);
            }
            ViewBag.Cursos = listaCurso;
        }

        public IActionResult BuscaTarefasAjax(int cursoID)
        {
            TarefaDAO tarefaDao = new TarefaDAO();
            var tarefas = tarefaDao.ListagemPorFk("CursoId", cursoID);

            List<SelectListItem> listaTarefa = new List<SelectListItem>();

            listaTarefa.Add(new SelectListItem("Selecione uma tarefa...", "0"));

            foreach (var tarefa in tarefas)
            {
                SelectListItem item = new SelectListItem(tarefa.Titulo, tarefa.Id.ToString());
                listaTarefa.Add(item);
            }

            return Json(listaTarefa);
        }

        public IActionResult BuscaAlunosAjax(int cursoID)
        {
            AlunoDAO alunoDao = new AlunoDAO();
            var alunos = alunoDao.ListagemPorFk("CursoId", cursoID);

            var listaAluno = new List<object>
            {
                new { value = "0", text = "Selecione um aluno...", ra = "-" }
            };

            foreach (var aluno in alunos)
            {
                listaAluno.Add(new
                {
                    value = aluno.Id.ToString(),
                    text = aluno.Nome,
                    ra = aluno.RA
                });
            }

            return Json(listaAluno);
        }
    }
}