-- ============================================================================
-- SCRIPT DE CRIAÇÃO DO BANCO DE DADOS - SISTEMA ACADÊMICO (N2 - LP1)
-- Banco de Dados: SQL Server
-- ============================================================================

CREATE DATABASE SistemaAcademicoDB;
GO

USE SistemaAcademicoDB;
GO

-- ============================================================================
-- 1. TABELA DE PROFESSORES
-- ============================================================================
CREATE TABLE PROFESSORES (
    Id INT IDENTITY(1,1) NOT NULL,
    Nome VARCHAR(150) NOT NULL,
    Email VARCHAR(150) NOT NULL,
    Senha VARCHAR(255) NOT NULL,
    Titulacao VARCHAR(50) NOT NULL,        -- Ex: Especialista, Mestre, Doutor
    Departamento VARCHAR(100) NOT NULL,    -- Ex: Computação, Engenharia, Ciências Exatas
    Foto VARBINARY(MAX) NULL,              -- Armazenamento da imagem de perfil

    CONSTRAINT PK_Professores PRIMARY KEY (Id),
    CONSTRAINT UQ_Professores_Email UNIQUE (Email)
);
GO

-- ============================================================================
-- 2. TABELA DE CURSOS
-- Relacionamento: 1 Professor (Coordenador/Responsável) para N Cursos
-- ============================================================================
CREATE TABLE CURSOS (
    Id INT IDENTITY(1,1) NOT NULL,
    ProfessorId INT NOT NULL,
    Nome VARCHAR(150) NOT NULL,
    Periodo VARCHAR(50) NOT NULL,          -- Ex: Matutino, Noturno, Integral
    CargaHoraria INT NOT NULL,

    CONSTRAINT PK_Cursos PRIMARY KEY (Id),
    CONSTRAINT FK_Cursos_Professores FOREIGN KEY (ProfessorId)
        REFERENCES PROFESSORES(Id)
);
GO

-- ============================================================================
-- 3. TABELA DE ALUNOS
-- Relacionamento: 1 Curso para N Alunos
-- ============================================================================
CREATE TABLE ALUNOS (
    Id INT IDENTITY(1,1) NOT NULL,
    CursoId INT NOT NULL,
    RA VARCHAR(20) NOT NULL,
    Nome VARCHAR(150) NOT NULL,
    Email VARCHAR(150) NOT NULL,
    Senha VARCHAR(255) NOT NULL,
    Foto VARBINARY(MAX) NULL,              -- Armazenamento da imagem de perfil

    CONSTRAINT PK_Alunos PRIMARY KEY (Id),
    CONSTRAINT UQ_Alunos_RA UNIQUE (RA),
    CONSTRAINT UQ_Alunos_Email UNIQUE (Email),
    CONSTRAINT FK_Alunos_Cursos FOREIGN KEY (CursoId)
        REFERENCES CURSOS(Id)
);
GO

-- ============================================================================
-- 4. TABELA DE TAREFAS
-- Relacionamentos: 1 Professor cria N Tarefas | 1 Curso possui N Tarefas
-- ============================================================================
CREATE TABLE TAREFAS (
    Id INT IDENTITY(1,1) NOT NULL,
    ProfessorId INT NOT NULL,
    CursoId INT NOT NULL,
    Titulo VARCHAR(150) NOT NULL,
    Descricao VARCHAR(MAX) NOT NULL,
    DataEntrega DATETIME NOT NULL,
    PontuacaoMaxima DECIMAL(5,2) NOT NULL,

    CONSTRAINT PK_Tarefas PRIMARY KEY (Id),
    CONSTRAINT FK_Tarefas_Professores FOREIGN KEY (ProfessorId)
        REFERENCES PROFESSORES(Id),
    CONSTRAINT FK_Tarefas_Cursos FOREIGN KEY (CursoId)
        REFERENCES CURSOS(Id)
);
GO

-- ============================================================================
-- 5. TABELA DE ATRIBUIÇÃO DE TAREFAS (MESTRE-DETALHE)
-- Relacionamento N:N resolvido entre TAREFAS e ALUNOS
-- ============================================================================
CREATE TABLE ATRIBUICAO_TAREFA (
    Id INT IDENTITY(1,1) NOT NULL,
    TarefaId INT NOT NULL,
    AlunoId INT NOT NULL,
    DataAtribuicao DATETIME NOT NULL DEFAULT GETDATE(),
    DataConclusao DATETIME NULL,
    Status VARCHAR(30) NOT NULL DEFAULT 'Pendente', -- Ex: Pendente, Entregue, Corrigida
    NotaObtida DECIMAL(5,2) NULL,
    ObservacaoProfessor VARCHAR(500) NULL,

    CONSTRAINT PK_AtribuicaoTarefa PRIMARY KEY (Id),
    CONSTRAINT UQ_Atribuicao_Tarefa_Aluno UNIQUE (TarefaId, AlunoId),
    CONSTRAINT FK_Atribuicao_Tarefas FOREIGN KEY (TarefaId)
        REFERENCES TAREFAS(Id),
    CONSTRAINT FK_Atribuicao_Alunos FOREIGN KEY (AlunoId)
        REFERENCES ALUNOS(Id)
);
GO

-- ============================================================================
-- DADOS INICIAIS (SEED) PARA TESTES E PRIMEIRO ACESSO
-- ============================================================================
INSERT INTO PROFESSORES (Nome, Email, Senha, Titulacao, Departamento)
VALUES 
('Eduardo R. Marcelino', 'eduardo@cefsa.edu.br', '123456', 'Mestre', 'Engenharia de Computação'),
('Ana Paula Silva', 'ana.silva@cefsa.edu.br', '123456', 'Doutora', 'Sistemas de Informação');
GO

INSERT INTO CURSOS (ProfessorId, Nome, Periodo, CargaHoraria)
VALUES 
(1, 'Engenharia de Computação', 'Noturno', 4000),
(2, 'Análise e Desenvolvimento de Sistemas', 'Noturno', 2400);
GO

INSERT INTO ALUNOS (CursoId, RA, Nome, Email, Senha)
VALUES 
(1, '082220001', 'Lucas Oliveira de Melo', 'lucas.melo@aluno.cefsa.edu.br', '123456'),
(1, '082220002', 'Mariana Costa', 'mariana.costa@aluno.cefsa.edu.br', '123456'),
(2, '082220003', 'Carlos Henrique Souza', 'carlos.souza@aluno.cefsa.edu.br', '123456');
GO

INSERT INTO TAREFAS (ProfessorId, CursoId, Titulo, Descricao, DataEntrega, PontuacaoMaxima)
VALUES 
(1, 1, 'Trabalho N2 - Sistema Web MVC', 'Desenvolvimento de aplicação completa em ASP.NET Core MVC com SQL Server.', '2026-11-30 23:59:00', 10.00);
GO

INSERT INTO ATRIBUICAO_TAREFA (TarefaId, AlunoId, Status, NotaObtida, ObservacaoProfessor)
VALUES 
(1, 1, 'Entregue', NULL, 'Aguardando correção'),
(1, 2, 'Pendente', NULL, NULL);
GO


-- ============================================================================
-- STORED PROCEDURES PADRÕES
-- ============================================================================
USE SistemaAcademicoDB;
GO

CREATE OR ALTER PROCEDURE spDelete
(
    @id INT ,
    @tabela VARCHAR(50)
)
AS BEGIN
    DECLARE @sql VARCHAR(50);
    SET @sql = 'DELETE ' + @tabela + ' WHERE Id = ' + CAST(@id AS VARCHAR(50))
    EXEC(@sql)
END
GO

CREATE OR ALTER PROCEDURE spConsulta
(
    @id INT ,
    @tabela VARCHAR(50)
)
AS BEGIN
    DECLARE @sql VARCHAR(50);
    SET @sql = 'SELECT * FROM ' + @tabela + ' WHERE Id = ' + cast(@id as varchar(max))
    EXEC (@sql)
END
GO

CREATE OR ALTER PROCEDURE spListagem
(
    @tabela VARCHAR(50),
    @ordem VARCHAR(50))
AS BEGIN
    EXEC('SELECT * FROM ' + @tabela + ' ORDER BY ' + @ordem)
END
GO

CREATE OR ALTER PROCEDURE spProximoId
    (@tabela VARCHAR(50))
AS BEGIN
    EXEC('SELECT ISNULL(MAX(Id) +1, 1) AS MAIOR FROM '+@tabela)
END

-- ============================================================================
-- STORED PROCEDURES ALUNOS
-- ============================================================================
CREATE OR ALTER PROCEDURE spListagemAlunos
    @tabela VARCHAR(50),
    @ordem VARCHAR(50)
AS BEGIN
    SELECT Alunos.*, Cursos.Nome AS NomeCurso
    FROM Alunos
    LEFT JOIN Cursos ON Alunos.CursoId = Cursos.Id
    ORDER BY 1
END
GO

CREATE OR ALTER PROCEDURE spInsert_Alunos
(
    @nome VARCHAR(150),
    @ra VARCHAR(10),
    @email VARCHAR(150),
    @senha VARCHAR(255),
    @foto VARBINARY(MAX),
    @cursoId INT
)
AS BEGIN
    INSERT INTO Alunos
        (Nome, RA, Email, Senha, Foto, CursoId)
    VALUES
        (@nome, @ra, @email, @senha, @foto, @cursoId)
END
GO

CREATE OR ALTER PROCEDURE spUpdate_Alunos
(
    @id INT,
    @nome VARCHAR(150),
    @ra VARCHAR(10),
    @email VARCHAR(150),
    @senha VARCHAR(255),
    @foto VARBINARY(MAX),
    @cursoId INT
)
AS BEGIN
    UPDATE Alunos SET
        Nome = @nome,
        RA = @ra,
        Email = @email,
        Senha = @senha,
        Foto = @foto,
        CursoId = @cursoId
    WHERE Id = @id
END
GO

-- ============================================================================
-- STORED PROCEDURES CURSOS
-- ============================================================================
CREATE OR ALTER PROCEDURE spListagemCursos
    @tabela VARCHAR(50),
    @ordem VARCHAR(50)
AS BEGIN
    SELECT Cursos.*, Professores.Nome AS NomeProfessor
    FROM Cursos
    LEFT JOIN Professores ON Cursos.ProfessorId = Professores.Id
    ORDER BY 1
END
GO

CREATE OR ALTER PROCEDURE spInsert_Cursos
(
    @nome VARCHAR(100),
    @periodo VARCHAR(30),
    @cargaHoraria INT,
    @professorId INT
)
AS BEGIN
    INSERT INTO Cursos
        (Nome, Periodo, CargaHoraria, ProfessorId)
    VALUES
        (@nome, @periodo, @cargaHoraria, @professorId)
END
GO

CREATE OR ALTER PROCEDURE spUpdate_Cursos
(
    @id INT,
    @nome VARCHAR(100),
    @periodo VARCHAR(30),
    @cargaHoraria INT,
    @professorId INT
)
AS BEGIN
    UPDATE Cursos SET
        Nome = @nome,
        Periodo = @periodo,
        CargaHoraria = @cargaHoraria,
        ProfessorId = @professorId
    WHERE Id = @id
END
GO

-- ============================================================================
-- STORED PROCEDURES PROFESSORES
-- ============================================================================
CREATE OR ALTER PROCEDURE spInsert_Professores
(
    @nome VARCHAR(150),
    @email VARCHAR(150),
    @senha VARCHAR(255),
    @titulacao VARCHAR(50),
    @departamento VARCHAR(100),
    @foto VARBINARY(MAX)
)
AS BEGIN
    INSERT INTO Professores
        (Nome, Email, Senha, Titulacao, Departamento, Foto)
    VALUES
        (@nome, @email, @senha, @titulacao, @departamento, @foto)
END
GO

CREATE OR ALTER PROCEDURE spUpdate_Professores
(
    @id INT,
    @nome VARCHAR(150),
    @email VARCHAR(150),
    @senha VARCHAR(255),
    @titulacao VARCHAR(50),
    @departamento VARCHAR(100),
    @foto VARBINARY(MAX)
)
AS BEGIN
    UPDATE Professores SET
        Nome = @nome,
        Email = @email,
        Senha = @senha,
        Titulacao = @titulacao,
        Departamento = @departamento,
        Foto = @foto
    WHERE Id = @id
END
GO

-- ============================================================================
-- STORED PROCEDURES TAREFAS
-- ============================================================================
CREATE OR ALTER PROCEDURE spListagemTarefas
    @tabela VARCHAR(50),
    @ordem VARCHAR(50)
AS BEGIN
    SELECT Tarefas.*, Professores.Nome AS NomeProfessor, Cursos.Nome AS NomeCurso
    FROM Tarefas
    LEFT JOIN Professores ON Tarefas.ProfessorId = Professores.Id
    LEFT JOIN Cursos ON Tarefas.CursoId = Cursos.Id
    ORDER BY 1
END
GO

CREATE OR ALTER PROCEDURE spInsert_Tarefas
(
    @titulo VARCHAR(100),
    @descricao TEXT,
    @dataEntrega DATETIME,
    @pontuacaoMaxima INT,
    @professorId INT,
    @cursoId INT
)
AS BEGIN
    INSERT INTO Tarefas
        (Titulo, Descricao, DataEntrega, PontuacaoMaxima, ProfessorId, CursoId)
    VALUES
        (@titulo, @descricao, @dataEntrega, @pontuacaoMaxima, @professorId, @cursoId)
END
GO

CREATE OR ALTER PROCEDURE spUpdate_Tarefas
(
    @id INT,
    @titulo VARCHAR(100),
    @descricao TEXT,
    @dataEntrega DATETIME,
    @pontuacaoMaxima INT,
    @professorId INT,
    @cursoId INT
)
AS BEGIN
    UPDATE Tarefas SET
        Titulo = @titulo,
        Descricao = @descricao,
        DataEntrega = @dataEntrega,
        PontuacaoMaxima = @pontuacaoMaxima,
        ProfessorId = @professorId,
        CursoId = @cursoId
    WHERE Id = @id
END
GO

CREATE PROCEDURE [dbo].[spConsultaAvancadaTarefas]
(
    @id INT,
    @titulo VARCHAR(MAX),
    @descricao VARCHAR(MAX),
    @dataEntrega DATETIME,
    @pontuacaoMaxima DECIMAL(10, 2), -- Ajuste para FLOAT ou INT se for o tipo na sua tabela TAREFAS
    @cursoID INT,
    @professorID INT
)
AS
BEGIN
    DECLARE @idIni INT
    DECLARE @idFim INT

    DECLARE @cursoIni INT
    DECLARE @cursoFim INT

    DECLARE @profIni INT
    DECLARE @profFim INT

    -- Se @id for 0 (não preenchido), busca todos os IDs; caso contrário, filtra pelo ID exato
    SET @idIni = CASE @id WHEN 0 THEN 0 ELSE @id END
    SET @idFim = CASE @id WHEN 0 THEN 999999999 ELSE @id END

    -- Se @cursoID for 0 ("TODOS"), busca todos os cursos; caso contrário, filtra pelo curso escolhido
    SET @cursoIni = CASE @cursoID WHEN 0 THEN 0 ELSE @cursoID END
    SET @cursoFim = CASE @cursoID WHEN 0 THEN 999999999 ELSE @cursoID END

    -- Se @professorID for 0 ("TODOS"), busca todos os professores; caso contrário, filtra pelo professor escolhido
    SET @profIni = CASE @professorID WHEN 0 THEN 0 ELSE @professorID END
    SET @profFim = CASE @professorID WHEN 0 THEN 999999999 ELSE @professorID END

    SELECT 
        t.*,
        p.Nome AS 'NomeProfessor' -- Verifique se o campo na tabela Professores se chama Nome
    FROM TAREFAS t
    INNER JOIN Professores p ON t.ProfessorID = p.Id -- Verifique o nome exato da tabela e colunas de Professores
    WHERE 
        t.Id BETWEEN @idIni AND @idFim
        AND t.Titulo LIKE '%' + ISNULL(@titulo, '') + '%'
        AND ISNULL(t.Descricao, '') LIKE '%' + ISNULL(@descricao, '') + '%'
        AND t.DataEntrega >= @dataEntrega
        AND (@pontuacaoMaxima IS NULL OR @pontuacaoMaxima = 0 OR t.PontuacaoMaxima = @pontuacaoMaxima)
        AND t.CursoID BETWEEN @cursoIni AND @cursoFim
        AND t.ProfessorID BETWEEN @profIni AND @profFim;
END
GO

-- ============================================================================
-- STORED PROCEDURES LOGIN
-- ============================================================================
CREATE OR ALTER PROCEDURE spLogin
    @email VARCHAR(150),
    @senha VARCHAR(255)
AS BEGIN
    SELECT Alunos.Id, Alunos.Email, Alunos.Senha, Alunos.Nome, Alunos.Foto, 'Aluno' AS 'TipoUsuario'
    FROM Alunos
    WHERE Email = @email AND Senha = @senha
    UNION ALL
    SELECT Professores.Id, Professores.Email, Professores.Senha, Professores.Nome, Professores.Foto, 'Professor' AS 'TipoUsuario'
    FROM Professores
    WHERE Email = @email AND Senha = @senha
END
GO

SELECT Alunos.Id, Alunos.Email, Alunos.Senha, Alunos.Nome, Alunos.Foto, 'Aluno' AS 'TipoPerfil'
FROM Alunos
UNION ALL
SELECT Professores.Id, Professores.Email, Professores.Senha, Professores.Nome, Professores.Foto, 'Professor' AS 'TipoPerfil'
FROM Professores
