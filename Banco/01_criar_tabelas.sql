IF OBJECT_ID('Produtos', 'U') IS NULL
BEGIN
    CREATE TABLE Produtos (
        Id            INT IDENTITY(1,1) PRIMARY KEY,
        Nome          NVARCHAR(100)  NOT NULL,
        TipoCimento   NVARCHAR(20)   NOT NULL,
        PesoKg        DECIMAL(6,2)   NOT NULL,
        PrecoVenda    DECIMAL(10,2)  NOT NULL,
        EstoqueMinimo INT            NOT NULL DEFAULT 0,
        SaldoAtual    INT            NOT NULL DEFAULT 0
    );
END-