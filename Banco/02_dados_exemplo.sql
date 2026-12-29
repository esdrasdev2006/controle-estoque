INSERT INTO Categorias (Nome) VALUES
    (N'Cimento'), (N'Argamassa'), (N'Rejunte'), (N'Cal'),
    (N'Agregados'), (N'Aditivos'), (N'Ferragens');

INSERT INTO Unidades (Sigla, Nome) VALUES
    (N'SC', N'Saco'), (N'PCT', N'Pacote'), (N'M³', N'Metro cúbico'),
    (N'BD', N'Balde'), (N'GL', N'Galão'), (N'BR', N'Barra');

INSERT INTO Fornecedores (Nome, Documento, Telefone) VALUES
    (N'Cimentos do Sul (exemplo)',  N'00.000.000/0001-00', N'(31) 0000-0000'),
    (N'Agregados Central (exemplo)', N'00.000.000/0002-00', N'(31) 0000-0001'),
    (N'Ferragens União (exemplo)',   N'00.000.000/0003-00', N'(31) 0000-0002');

INSERT INTO Clientes (Nome, Documento, Telefone) VALUES
    (N'Cliente Balcão',                NULL,                  NULL),
    (N'Construtora Exemplo Ltda',      N'00.000.000/0004-00', N'(31) 0000-0003'),
    (N'João da Silva (exemplo)',       N'000.000.000-00',     N'(31) 90000-0000');

INSERT INTO Produtos (Codigo, Descricao, CategoriaId, UnidadeId,
                      PrecoUnitario, EstoqueMinimo, SaldoAtual)
SELECT v.Codigo, v.Descricao, c.Id, u.Id, v.Preco, v.Minimo, v.Saldo
FROM (VALUES
    (N'CIM-001', N'Cimento CP II-E-32 50 kg',            N'Cimento',   N'SC',  38.90, 200, 420),
    (N'CIM-002', N'Cimento CP III-40 RS 50 kg',          N'Cimento',   N'SC',  42.50, 150,  85),
    (N'CIM-003', N'Cimento CP V ARI 50 kg',              N'Cimento',   N'SC',  44.90, 100, 260),
    (N'ARG-001', N'Argamassa AC-I 20 kg',                N'Argamassa', N'SC',  17.80,  80, 130),
    (N'ARG-002', N'Argamassa AC-III 20 kg',              N'Argamassa', N'SC',  29.90,  60,   0),
    (N'REJ-001', N'Rejunte cinza 1 kg',                  N'Rejunte',   N'PCT',  6.50,  50,  48),
    (N'CAL-001', N'Cal hidratada CH-III 20 kg',          N'Cal',       N'SC',  14.20, 100, 190),
    (N'AGR-001', N'Areia média',                         N'Agregados', N'M³', 120.00,  20,  32),
    (N'AGR-002', N'Brita 1',                             N'Agregados', N'M³', 135.00,  20,  14),
    (N'ADT-001', N'Aditivo impermeabilizante 18 L',      N'Aditivos',  N'BD', 189.90,  10,  22),
    (N'ADT-002', N'Aditivo plastificante 5 L',           N'Aditivos',  N'GL',  74.90,  15,  40),
    (N'FER-001', N'Vergalhão CA-50 10 mm (barra 12 m)',  N'Ferragens', N'BR',  49.90, 150, 310)
) AS v(Codigo, Descricao, Categoria, Unidade, Preco, Minimo, Saldo)
JOIN Categorias c ON c.Nome  = v.Categoria
JOIN Unidades   u ON u.Sigla = v.Unidade;