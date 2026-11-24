using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemaAcademicoN2.DAO;
using SistemaAcademicoN2.Models;
using System.Data.SqlClient;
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
            PreparaListaCursosParaCombo();
            var model = new AtribuicaoMestreViewModel();
            model.DataAtribuicao = DateTime.Now;
            return View(model);
        }

        public IActionResult Aluno()
        {
            try
            {
                int IdAluno = int.Parse(HttpContext.Session.GetString("Id"));
                ViewBag.Curso = new CursoDAO().Consulta(new AlunoDAO().Consulta(IdAluno).CursoID).Nome;

                AtribuicaoDAO DAO = new AtribuicaoDAO();
                List<AtribuicaoItemViewModel> lista = DAO.Listagem(IdAluno);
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

        public IActionResult ConcluirTarefa(int id)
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
                dao.RegistrarEntregaAluno(id);

                TempData["Sucesso"] = "Tarefa entregue com sucesso!";
                return RedirectToAction("Aluno");
            }
            catch (Exception ex)
            {
                TempData["Erro"] = "Erro ao registrar entrega: " + ex.Message;
                return RedirectToAction("Aluno");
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

