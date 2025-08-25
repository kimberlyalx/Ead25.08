


CREATE TABLE Filmes (
    IdFilme INT PRIMARY KEY IDENTITY(1,1),
    Titulo NVARCHAR(100) NOT NULL,
    Genero NVARCHAR(50),
    Ano INT
);


CREATE TABLE Sessoes (
    IdSessao INT PRIMARY KEY IDENTITY(1,1),
    IdFilme INT FOREIGN KEY REFERENCES Filmes(IdFilme) ON DELETE CASCADE,
    Data DATE NOT NULL,
    Hora TIME NOT NULL
);

