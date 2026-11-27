# Sistema Acadêmico

Plataforma web desenvolvida em **ASP.NET Core MVC** para o gerenciamento de atividades acadêmicas, integrando professores e alunos no fluxo completo de cadastro, atribuição em lote, entrega e avaliação de tarefas, além da exposição de **APIs REST** documentadas com **Swagger**.

---

## Funcionalidades

### Portal do Professor
* **Gestão de Cadastros:** CRUD completo de Cursos, Alunos e Tarefas com exclusão em cascata via transações no SQL Server.
* **Atribuição de Tarefas (Mestre-Detalhe):** Atribuição individual ou em lote (para toda a turma) com seleção dinâmica de tarefas e alunos por curso.
* **Consulta Avançada (AJAX):** Filtragem assíncrona de atribuições por curso, tarefa e status utilizando Partial Views.
* **Avaliação:** Lançamento de notas e observações para as entregas realizadas pelos alunos.

### Portal do Aluno
* **Painel de Atividades:** Visualização das tarefas atribuídas ao curso organizadas por status (`Pendente`, `Entregue` e `Avaliada`).
* **Entrega de Tarefas:** Confirmação de entrega com registro automático de data e hora.
* **Acompanhamento:** Consulta de notas obtidas e feedback dos professores.

---

## Tecnologias e Arquitetura

* **Back-end:** C# / ASP.NET Core MVC
* **Banco de Dados:** Microsoft SQL Server com **Stored Procedures**, integridade referencial e controle transacional (`BEGIN TRANSACTION` / `COMMIT` / `ROLLBACK`)
* **Front-end:** Razor Views, HTML5, CSS3, Bootstrap 5, JavaScript / jQuery (AJAX) e SweetAlert2
* **Documentação de API:** Swagger / OpenAPI (`Swashbuckle.AspNetCore 6.6.2`)
* **Padrões e Segurança:**
  * Arquitetura em camadas com classes genéricas (`PadraoDAO<T>` e `PadraoController`)
  * Controle de acesso e autenticação baseada em Sessão (`Session`)
  * Proteção contra CSRF (`AntiForgeryToken`)
  * Validações via Data Annotations e Expressões Regulares (`Regex`) — ex.: RA numérico com 4+ dígitos, nome com 3+ caracteres e preservação de senha na edição

---

## Endpoints da API REST

A documentação interativa completa está disponível em `/swagger` ao executar a aplicação.

### Atribuições (`/api/atribuicoes`)
| Método | Rota | Descrição |
| :--- | :--- | :--- |
| `GET` | `/api/atribuicoes` | Lista todas as atribuições com dados cruzados de aluno, tarefa, curso, status e notas. |
| `GET` | `/api/atribuicoes/{id}` | Consulta os detalhes de uma atribuição específica pelo ID. |
| `GET` | `/api/atribuicoes/aluno/{alunoId}` | Lista todas as tarefas atribuídas a um aluno específico. |
| `GET` | `/api/atribuicoes/status/{status}` | Filtra atribuições por status (`Pendente`, `Entregue` ou `Avaliada`). |

### Alunos (`/api/alunos`)
| Método | Rota | Descrição |
| :--- | :--- | :--- |
| `GET` | `/api/alunos` | Lista todos os alunos cadastrados (ocultando dados sensíveis como senha). |
| `GET` | `/api/alunos/{id}` | Consulta os dados cadastrais de um aluno pelo ID. |
| `GET` | `/api/alunos/curso/{cursoId}` | Lista todos os alunos matriculados em um determinado curso. |

---

## Como Executar o Projeto

### Pré-requisitos
* [.NET SDK 8.0](https://dotnet.microsoft.com/download) (ou versão configurada no `.csproj`)
* SQL Server / SQL Server Express e SSMS (SQL Server Management Studio)
* Visual Studio 2022+ ou VS Code

### Passo a passo
1. **Clone o repositório:**
   ```bash
   git clone [https://github.com/seu-usuario/SistemaAcademicoN2.git](https://github.com/seu-usuario/SistemaAcademicoN2.git)
   cd SistemaAcademicoN2
   ```

2. **Configure o Banco de Dados:**
   * Execute os scripts de criação das tabelas e das Stored Procedures no SQL Server.
   * Atualize a string de conexão (`ConnectionString`) na classe `ConexaoBD.cs` (ou `appsettings.json`) com os dados da sua instância local do SQL Server.

3. **Restaure os pacotes e execute a aplicação:**
   ```bash
   dotnet restore
   dotnet run
   ```
   *(Ou abra o arquivo `.sln` no Visual Studio e pressione `F5`.)*

4. **Acesse no navegador:**
   * **Aplicação Web:** `https://localhost:<porta>/`
   * **Documentação Swagger:** `https://localhost:<porta>/swagger`

---

## Autor

**Lucas Oliveira de Melo** 
**Anderson Leonardo M. Hilário** 
Engenharia de Computação — Faculdade Engenheiro Salvador Arena (FESA)  
Projeto Acadêmico N2 — 2026
