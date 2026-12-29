IF OBJECT_ID('Movimentacoes', 'U') IS NOT NULL DROP TABLE Movimentacoes;
IF OBJECT_ID('Produtos', 'U')      IS NOT NULL DROP TABLE Produtos;
IF OBJECT_ID('Clientes', 'U')      IS NOT NULL DROP TABLE Clientes;
IF OBJECT_ID('Fornecedores', 'U')  IS NOT NULL DROP TABLE Fornecedores;
IF OBJECT_ID('Unidades', 'U')      IS NOT NULL DROP TABLE Unidades;
IF OBJECT_ID('Categorias', 'U')    IS NOT NULL DROP TABLE Categorias;

CREATE TABLE Categorias (
    Id    INT IDENTITY(1,1) PRIMARY KEY,
    Nome  NVARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE Unidades (
    Id     INT IDENTITY(1,1) PRIMARY KEY,
    Sigla  NVARCHAR(10) NOT NULL UNIQUE,
    Nome   NVARCHAR(30) NOT NULL
);

CREATE TABLE Fornecedores (
    Id         INT IDENTITY(1,1) PRIMARY KEY,
    Nome       NVARCHAR(100) NOT NULL,
    Documento  NVARCHAR(18)  NULL,   -- CNPJ ou CPF
    Telefone   NVARCHAR(20)  NULL,
    Ativo      BIT NOT NULL DEFAULT 1
);

CREATE TABLE Clientes (
    Id         INT IDENTITY(1,1) PRIMARY KEY,
    Nome       NVARCHAR(100) NOT NULL,
    Documento  NVARCHAR(18)  NULL,   -- CPF ou CNPJ
    Telefone   NVARCHAR(20)  NULL,
    Ativo      BIT NOT NULL DEFAULT 1
);

CREATE TABLE Produtos (
    Id             INT IDENTITY(1,1) PRIMARY KEY,
    Codigo         NVARCHAR(20)   NOT NULL UNIQUE,
    Descricao      NVARCHAR(150)  NOT NULL,
    CategoriaId    INT            NOT NULL REFERENCES Categorias(Id),
    UnidadeId      INT            NOT NULL REFERENCES Unidades(Id),
    FornecedorId   INT            NULL     REFERENCES Fornecedores(Id),
    PrecoUnitario  DECIMAL(10,2)  NOT NULL DEFAULT 0,
    EstoqueMinimo  INT            NOT NULL DEFAULT 0,
    SaldoAtual     INT            NOT NULL DEFAULT 0,
    Observacoes    NVARCHAR(500)  NULL,
    Ativo          BIT            NOT NULL DEFAULT 1,
    DataCadastro   DATETIME2      NOT NULL DEFAULT SYSDATETIME(),
    CONSTRAINT CK_Produtos_Saldo CHECK (SaldoAtual >= 0)
);

CREATE TABLE Movimentacoes (
    Id                INT IDENTITY(1,1) PRIMARY KEY,
    ProdutoId         INT           NOT NULL REFERENCES Produtos(Id),
    Tipo              CHAR(1)       NOT NULL,           -- 'E' = entrada, 'S' = saída
    Quantidade        INT           NOT NULL,
    DataMovimentacao  DATE          NOT NULL,
    NumeroNotaFiscal  NVARCHAR(20)  NULL,
    FornecedorId      INT           NULL REFERENCES Fornecedores(Id),
    ClienteId         INT           NULL REFERENCES Clientes(Id),
    Observacao        NVARCHAR(500) NULL,
    DataRegistro      DATETIME2     NOT NULL DEFAULT SYSDATETIME(),
    CONSTRAINT CK_Mov_Tipo       CHECK (Tipo IN ('E', 'S')),
    CONSTRAINT CK_Mov_Quantidade CHECK (Quantidade > 0),
    CONSTRAINT CK_Mov_Origem CHECK (
        (Tipo = 'E' AND ClienteId IS NULL) OR
        (Tipo = 'S' AND FornecedorId IS NULL)
    )
);