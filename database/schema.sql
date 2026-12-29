-- Estrutura do banco usado pelo sistema (Microsoft Access, arquivo banco.mdb).
-- O banco original não foi publicado porque continha dados pessoais.
-- Crie um banco.mdb vazio no Access e execute estas instruções (uma por vez, no modo SQL).

CREATE TABLE Marca (
    id        INTEGER PRIMARY KEY,
    Descricao TEXT(50)
);

CREATE TABLE Veiculos (
    Placa      TEXT(8) PRIMARY KEY,
    Modelo     TEXT(50),
    Ano        INTEGER,
    Fabricação INTEGER,
    id_marca   INTEGER REFERENCES Marca(id),
    Motor      TEXT(20)
);

CREATE TABLE Dados (
    CPF               TEXT(14) PRIMARY KEY,
    Nome              TEXT(100),
    Endereço          TEXT(150),
    Telefone          TEXT(20),
    RG                TEXT(20),
    Email             TEXT(100),
    TempodeEmprestimo INTEGER
);

CREATE TABLE Locacao (
    numero        INTEGER PRIMARY KEY,
    data          DATETIME,
    dataDevolucao DATETIME,
    id_cliente    TEXT(14) REFERENCES Dados(CPF)
);

CREATE TABLE item_locacao (
    numero INTEGER REFERENCES Locacao(numero),
    placa  TEXT(8) REFERENCES Veiculos(Placa)
);

CREATE TABLE Usuarios (
    Usuarioid INTEGER PRIMARY KEY,
    Login     TEXT(50),
    Senha     TEXT(50)
);

-- Dados fictícios para teste
INSERT INTO Marca (id, Descricao) VALUES (1, 'Fiat');
INSERT INTO Marca (id, Descricao) VALUES (2, 'Volkswagen');
INSERT INTO Marca (id, Descricao) VALUES (3, 'Chevrolet');
INSERT INTO Veiculos (Placa, Modelo, Ano, Fabricação, id_marca, Motor) VALUES ('ABC1234', 'Uno', 2012, 2011, 1, '1.0');
INSERT INTO Veiculos (Placa, Modelo, Ano, Fabricação, id_marca, Motor) VALUES ('DEF5678', 'Gol', 2012, 2012, 2, '1.6');
INSERT INTO Usuarios (Usuarioid, Login, Senha) VALUES (1, 'ADMIN', 'admin');
