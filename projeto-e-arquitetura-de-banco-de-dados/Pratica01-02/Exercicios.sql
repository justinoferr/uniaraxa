-- Exercício 1
IF DB_ID('renato_049260') IS NULL
    CREATE DATABASE renato_049260;
GO

USE renato_049260;
GO

-- Exercício 7
DROP TABLE IF EXISTS dbo.TrabalhaProjeto;
DROP TABLE IF EXISTS dbo.Dependente;
DROP TABLE IF EXISTS dbo.Projeto;
DROP TABLE IF EXISTS dbo.Funcionario;
DROP TABLE IF EXISTS dbo.Departamento;
GO

-- Exercício 2
CREATE TABLE dbo.Departamento (
    DepartamentoID  int           IDENTITY(1,1) NOT NULL,
    Nome            varchar(100)  NOT NULL,
    CONSTRAINT PK_Departamento PRIMARY KEY (DepartamentoID)
);

-- Exercício 3
CREATE TABLE dbo.Funcionario (
    FuncionarioID   int           IDENTITY(1,1) NOT NULL,
    CPF             char(11)      NOT NULL,
    Nome            varchar(100)  NOT NULL,
    DataNascimento  date          NULL,
    Sexo            char(1)       NULL,
    CONSTRAINT PK_Funcionario PRIMARY KEY (FuncionarioID),
    CONSTRAINT UQ_Funcionario_CPF UNIQUE (CPF)
);

-- Exercício 4
CREATE TABLE dbo.Projeto (
    ProjetoID       int           IDENTITY(1,1) NOT NULL,
    DepartamentoID  int           NULL,
    Nome            varchar(100)  NOT NULL,
    CONSTRAINT PK_Projeto PRIMARY KEY (ProjetoID),
    CONSTRAINT FK_Projeto_Departamento
        FOREIGN KEY (DepartamentoID) REFERENCES dbo.Departamento (DepartamentoID)
);

-- Exercício 5
CREATE TABLE dbo.Dependente (
    DependenteID    int           IDENTITY(1,1) NOT NULL,
    FuncionarioID   int           NOT NULL,
    CPF             char(11)      NOT NULL,
    Nome            varchar(100)  NOT NULL,
    DataNascimento  date          NULL,
    Sexo            char(1)       NULL,
    CONSTRAINT PK_Dependente PRIMARY KEY (DependenteID),
    CONSTRAINT UQ_Dependente_CPF UNIQUE (CPF),
    CONSTRAINT FK_Dependente_Funcionario
        FOREIGN KEY (FuncionarioID) REFERENCES dbo.Funcionario (FuncionarioID)
);

-- Exercício 6
CREATE TABLE dbo.TrabalhaProjeto (
    ProjetoID      int            NOT NULL,
    FuncionarioID  int            NOT NULL,
    QtdeHoras      numeric(12,2)  NULL,
    CONSTRAINT PK_TrabalhaProjeto PRIMARY KEY (ProjetoID, FuncionarioID),
    CONSTRAINT FK_TrabalhaProjeto_Projeto
        FOREIGN KEY (ProjetoID) REFERENCES dbo.Projeto (ProjetoID),
    CONSTRAINT FK_TrabalhaProjeto_Funcionario
        FOREIGN KEY (FuncionarioID) REFERENCES dbo.Funcionario (FuncionarioID)
);

GO

-- Exercício 7
EXEC sp_help 'dbo.Departamento';
EXEC sp_help 'dbo.Funcionario';
EXEC sp_help 'dbo.Projeto';
EXEC sp_help 'dbo.Dependente';
EXEC sp_help 'dbo.TrabalhaProjeto';

SELECT name AS NomeFK,
       OBJECT_NAME(parent_object_id)     AS TabelaFilha,
       OBJECT_NAME(referenced_object_id) AS TabelaPai
FROM sys.foreign_keys;
GO

-- Exercício 8
INSERT INTO dbo.Departamento (Nome)
VALUES ('Financeiro'),
       ('Recursos Humanos'),
       ('Tecnologia da Informação'),
       ('Comercial'),
       ('Jurídico');

SELECT * FROM dbo.Departamento;

-- Exercício 9
INSERT INTO dbo.Funcionario (CPF, Nome, DataNascimento, Sexo)
VALUES ('01234567890', 'Ana Paula Souza',     '1988-03-12', 'F'),
       ('23456789012', 'Carlos Eduardo Lima', '1976-11-05', 'M'),
       ('34567890123', 'Mariana Ferreira',    '1992-07-20', 'F'),
       ('45678901234', 'Bruno Martins',       '2001-02-14', 'M');

INSERT INTO dbo.Funcionario (CPF, Nome, Sexo)
VALUES ('56789012345', 'Juliana Rocha', 'F');

INSERT INTO dbo.Funcionario (CPF, Nome, DataNascimento, Sexo)
VALUES ('67890123456', 'Ricardo Alves', NULL, 'M');

SELECT * FROM dbo.Funcionario;

-- Exercício 10
INSERT INTO dbo.Projeto (DepartamentoID, Nome)
VALUES (1,    'Sistema de Folha de Pagamento'),
       (3,    'Portal do Colaborador'),
       (3,    'Migração para a Nuvem'),
       (4,    'Campanha de Vendas 2026'),
       (NULL, 'Revisão de Contratos');

SELECT * FROM dbo.Projeto;

-- Exercício 11
INSERT INTO dbo.Dependente (FuncionarioID, CPF, Nome, DataNascimento, Sexo)
VALUES (1, '11122233344', 'Lucas Souza',   '2015-05-10', 'M'),
       (1, '22233344455', 'Beatriz Souza', '2019-09-03', 'F'),
       (2, '33344455566', 'Pedro Lima',    '2008-01-22', 'M'),
       (2, '44455566677', 'Laura Lima',    NULL,         'F'),
       (3, '55566677788', 'Gabriel Ferreira', '2021-12-01', 'M');

SELECT * FROM dbo.Dependente;

-- Exercício 12
INSERT INTO dbo.TrabalhaProjeto (ProjetoID, FuncionarioID, QtdeHoras)
VALUES (1, 1, 45.50),
       (2, 1, 72.25),
       (1, 2, 30.00),
       (3, 2, NULL),
       (3, 3, 88.00),
       (2, 3, 20.75),
       (4, 4, 60.00),
       (2, 6, 15.50);

SELECT * FROM dbo.TrabalhaProjeto;
GO

-- Exercício 13
INSERT INTO dbo.Dependente (FuncionarioID, CPF, Nome, DataNascimento, Sexo)
VALUES (99, '99988877766', 'Teste Sem Pai', '2020-01-01', 'M');

GO

-- Exercício 14
INSERT INTO dbo.Funcionario (CPF, Nome, DataNascimento, Sexo)
VALUES ('01234567890', 'Fernando Costa', '1990-04-18', 'M');

GO

-- Exercício 15
INSERT INTO dbo.TrabalhaProjeto (ProjetoID, FuncionarioID, QtdeHoras)
VALUES (1, 1, 10.00);

GO

-- Exercício 16
INSERT INTO dbo.Funcionario (CPF, Nome, DataNascimento, Sexo)
VALUES ('123.456.789-01', 'Fernando Costa', '1990-04-18', 'M');

GO

INSERT INTO dbo.Funcionario (CPF, DataNascimento, Sexo)
VALUES ('78901234567', '1990-04-18', 'M');

GO

-- Exercício 17
SELECT * FROM dbo.Funcionario WHERE FuncionarioID = 4;

UPDATE dbo.Funcionario
SET Nome = 'Bruno Martins Oliveira'
WHERE FuncionarioID = 4;

SELECT * FROM dbo.Funcionario WHERE FuncionarioID = 4;

-- Exercício 18
UPDATE dbo.Funcionario
SET DataNascimento = '1998-09-30'
WHERE FuncionarioID = 5;

SELECT * FROM dbo.Funcionario WHERE FuncionarioID IN (5, 6);

-- Exercício 19
SELECT * FROM dbo.TrabalhaProjeto WHERE ProjetoID = 2;

UPDATE dbo.TrabalhaProjeto
SET QtdeHoras = QtdeHoras * 1.10
WHERE ProjetoID = 2;

SELECT * FROM dbo.TrabalhaProjeto WHERE ProjetoID = 2;

-- Exercício 20
INSERT INTO dbo.Projeto (DepartamentoID, Nome)
VALUES (NULL, 'Aplicativo de Ponto Eletrônico');

SELECT * FROM dbo.Projeto;

UPDATE dbo.Projeto
SET DepartamentoID = 1
WHERE ProjetoID = 6;

SELECT * FROM dbo.Projeto;

-- Exercício 21
INSERT INTO dbo.Departamento (Nome)
VALUES ('Temporário');

SELECT * FROM dbo.Departamento;

DELETE FROM dbo.Departamento
WHERE DepartamentoID = 6;

SELECT * FROM dbo.Departamento;
GO

-- Exercício 22
DELETE FROM dbo.Funcionario
WHERE FuncionarioID = 1;

GO

BEGIN TRANSACTION;

DELETE FROM dbo.Dependente
WHERE FuncionarioID = 1;

DELETE FROM dbo.TrabalhaProjeto
WHERE FuncionarioID = 1;

DELETE FROM dbo.Funcionario
WHERE FuncionarioID = 1;

SELECT * FROM dbo.Funcionario WHERE FuncionarioID = 1;
SELECT * FROM dbo.Dependente WHERE FuncionarioID = 1;
SELECT * FROM dbo.TrabalhaProjeto WHERE FuncionarioID = 1;

ROLLBACK;

SELECT * FROM dbo.Funcionario WHERE FuncionarioID = 1;
GO

-- Exercício 23
BEGIN TRANSACTION;

DELETE FROM dbo.Dependente;

SELECT * FROM dbo.Dependente;

ROLLBACK;

SELECT * FROM dbo.Dependente;

GO

-- Exercício 24
SELECT * FROM dbo.Departamento;
SELECT * FROM dbo.Funcionario;
SELECT * FROM dbo.Projeto;
SELECT * FROM dbo.Dependente;
SELECT * FROM dbo.TrabalhaProjeto;

-- Exercício 25
SELECT Nome, CPF
FROM dbo.Funcionario
ORDER BY Nome;

-- Exercício 26
SELECT Nome
FROM dbo.Projeto
ORDER BY Nome DESC;

-- Exercício 27
SELECT *
FROM dbo.TrabalhaProjeto
ORDER BY QtdeHoras DESC;

-- Exercício 28
SELECT Nome, DataNascimento, FuncionarioID
FROM dbo.Dependente
ORDER BY FuncionarioID, Nome;

-- Exercício 29
SELECT *
FROM dbo.Funcionario
WHERE Sexo = 'F'
  AND DataNascimento < '1995-01-01';

-- Exercício 30
SELECT *
FROM dbo.Funcionario
WHERE DataNascimento BETWEEN '1980-01-01' AND '1995-12-31'
ORDER BY DataNascimento;

-- Exercício 31
SELECT *
FROM dbo.Funcionario
WHERE Nome LIKE 'A%'
   OR Nome LIKE '%ar%';

-- Exercício 32
SELECT *
FROM dbo.Funcionario
WHERE DataNascimento IS NULL;

SELECT *
FROM dbo.Dependente
WHERE DataNascimento IS NULL;

-- Exercício 33
SELECT Nome AS Dependente,
       DATEDIFF(YEAR, DataNascimento, GETDATE()) AS Idade
FROM dbo.Dependente
ORDER BY Idade;

-- Exercício 34
SELECT *
FROM dbo.Projeto
WHERE DepartamentoID IS NULL;

-- Exercício 35
SELECT *
FROM dbo.TrabalhaProjeto
WHERE QtdeHoras BETWEEN 50 AND 150
   OR QtdeHoras IS NULL;

-- Exercício 36
SELECT TOP 3 *
FROM dbo.TrabalhaProjeto
ORDER BY QtdeHoras DESC;

-- Exercício 37
SELECT DISTINCT FuncionarioID
FROM dbo.TrabalhaProjeto;

-- Exercício 38
SELECT Sexo, COUNT(*) AS Quantidade
FROM dbo.Funcionario
GROUP BY Sexo;

-- Exercício 39
SELECT FuncionarioID, COUNT(*) AS QtdeDependentes
FROM dbo.Dependente
GROUP BY FuncionarioID
ORDER BY QtdeDependentes DESC;

-- Exercício 40
SELECT ProjetoID,
       COUNT(*)       AS QtdeFuncionarios,
       SUM(QtdeHoras) AS TotalHoras,
       AVG(QtdeHoras) AS MediaHoras,
       MAX(QtdeHoras) AS MaiorHoras,
       MIN(QtdeHoras) AS MenorHoras
FROM dbo.TrabalhaProjeto
GROUP BY ProjetoID;

-- Exercício 41
SELECT FuncionarioID,
       COUNT(*)       AS QtdeProjetos,
       SUM(QtdeHoras) AS TotalHoras
FROM dbo.TrabalhaProjeto
GROUP BY FuncionarioID
HAVING COUNT(*) > 1
   AND SUM(QtdeHoras) > 100;

-- Exercício 42
SELECT D.Nome AS Dependente, F.Nome AS Funcionario
FROM dbo.Dependente AS D
JOIN dbo.Funcionario AS F ON F.FuncionarioID = D.FuncionarioID;

-- Exercício 43
SELECT P.Nome AS Projeto, D.Nome AS Departamento
FROM dbo.Projeto AS P
LEFT JOIN dbo.Departamento AS D ON D.DepartamentoID = P.DepartamentoID;

-- Exercício 44
SELECT D.Nome AS Departamento
FROM dbo.Departamento AS D
LEFT JOIN dbo.Projeto AS P ON P.DepartamentoID = D.DepartamentoID
WHERE P.ProjetoID IS NULL;

-- Exercício 45
SELECT F.Nome AS Funcionario, P.Nome AS Projeto, TP.QtdeHoras
FROM dbo.TrabalhaProjeto AS TP
JOIN dbo.Funcionario AS F ON F.FuncionarioID = TP.FuncionarioID
JOIN dbo.Projeto     AS P ON P.ProjetoID     = TP.ProjetoID;

-- Exercício 46
SELECT F.Nome
FROM dbo.Funcionario AS F
LEFT JOIN dbo.TrabalhaProjeto AS TP ON TP.FuncionarioID = F.FuncionarioID
WHERE TP.ProjetoID IS NULL;

-- Exercício 47
SELECT F.Nome AS Funcionario, COUNT(D.DependenteID) AS QtdeDependentes
FROM dbo.Funcionario AS F
LEFT JOIN dbo.Dependente AS D ON D.FuncionarioID = F.FuncionarioID
GROUP BY F.FuncionarioID, F.Nome
ORDER BY F.Nome;

-- Exercício 48
SELECT P.Nome AS Projeto, COUNT(TP.FuncionarioID) AS QtdeFuncionarios
FROM dbo.Projeto AS P
LEFT JOIN dbo.TrabalhaProjeto AS TP ON TP.ProjetoID = P.ProjetoID
GROUP BY P.ProjetoID, P.Nome
ORDER BY P.Nome;

-- Exercício 49
SELECT D.Nome AS Departamento,
       ISNULL(SUM(TP.QtdeHoras), 0) AS TotalHoras
FROM dbo.Departamento AS D
LEFT JOIN dbo.Projeto         AS P  ON P.DepartamentoID = D.DepartamentoID
LEFT JOIN dbo.TrabalhaProjeto AS TP ON TP.ProjetoID     = P.ProjetoID
GROUP BY D.DepartamentoID, D.Nome
ORDER BY D.Nome;

-- Exercício 50
SELECT F.Nome, COUNT(*) AS QtdeProjetos
FROM dbo.Funcionario AS F
JOIN dbo.TrabalhaProjeto AS TP ON TP.FuncionarioID = F.FuncionarioID
GROUP BY F.FuncionarioID, F.Nome
HAVING COUNT(*) > 1;
