--Script SQL para criar uma tabela de funcionarios
CREATE TABLE FUNCIONARIOS(
ID	      UNIQUEIDENTIFIER       PRIMARY KEY,
NOME         VARCHAR(150)         NOT NULL,
CPF           CHAR(11)            NOT NULL,
MATRICULA     VARCHAR(10)         NOT NULL,
DATAADMISSAO   DATE               NOT NULL,
SALARIO        DECIMAL(10,2)      NOT NULL,
DATACADASTRO    DATETIME          DEFAULT CURRENT_TIMESTAMP);

--Script SQL para inserir um funcionario na tabela

INSERT INTO FUNCIONARIOS(ID, NOME, CPF, MATRICULA, DATAADMISSAO, SALARIO)
VALUES(
NEWID(), --Gerando um ID aletório para o funcionario
'Sergio Mendes',
'12345678900',
'2025-001',
'2025-12-01',
2500.0
);

--Script SQL para consulta de dados dos funcionarios
SELECT * FROM FUNCIONARIOS;