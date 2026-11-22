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
