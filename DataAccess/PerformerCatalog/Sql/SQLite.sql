PRAGMA foreign_keys=ON;

BEGIN TRANSACTION;

-- У одного композитора может быть несколько произведений.
CREATE TABLE Composers
(
    ComposerId int PRIMARY KEY,
    FullName nvarchar(120) NOT NULL CHECK (LENGTH(TRIM(FullName)) > 0)
);

CREATE TABLE Pieces
(
    PieceId int PRIMARY KEY,
    ComposerId int NULL REFERENCES Composers(ComposerId),
    Title nvarchar(150) NOT NULL CHECK (LENGTH(TRIM(Title)) > 0),
    SheetMusicPrice decimal(10, 2) NULL CHECK (SheetMusicPrice >= 0)
);

-- У одной песни может быть несколько исполнителей.
CREATE TABLE Performers
(
    PerformerId int PRIMARY KEY,
    StageName nvarchar(120) NOT NULL CHECK (LENGTH(TRIM(StageName)) > 0)
);

CREATE TABLE PiecePerformers
(
    PieceId int NOT NULL REFERENCES Pieces(PieceId),
    PerformerId int NOT NULL REFERENCES Performers(PerformerId),
    PRIMARY KEY (PieceId, PerformerId)
);

-- Один вид партии хранится в справочнике один раз.
CREATE TABLE Parts
(
    PartId int PRIMARY KEY,
    PartName nvarchar(60) NOT NULL CHECK (LENGTH(TRIM(PartName)) > 0)
);

CREATE UNIQUE INDEX UX_Parts_PartName ON Parts(PartName);

-- Вокал и аккомпанемент одного романса можно выучить в разное время.
CREATE TABLE PieceParts
(
    PieceId int NOT NULL REFERENCES Pieces(PieceId),
    PartId int NOT NULL REFERENCES Parts(PartId),
    IsLearned bit NOT NULL DEFAULT 0,
    PRIMARY KEY (PieceId, PartId)
);

-- Записываем занятие только для партии, которая есть у произведения.
CREATE TABLE PracticeSessions
(
    SessionId uniqueidentifier PRIMARY KEY ,
    PieceId int NOT NULL,
    PartId int NOT NULL,
    StartedAt datetime2(0) NOT NULL,
    DurationMinutes int NOT NULL CHECK (DurationMinutes > 0),
    Notes nvarchar(300) NULL,
    FOREIGN KEY (PieceId, PartId) REFERENCES PieceParts(PieceId, PartId)
);

INSERT INTO Composers (ComposerId, FullName) VALUES
    (1, 'Сергей Рахманинов'),
    (2, 'Фридерик Шопен'),
    (3, 'Михаил Глинка');

INSERT INTO Pieces (PieceId, ComposerId, Title, SheetMusicPrice) VALUES
    (1, 1, 'Сирень', 150.50),
    (2, 1, 'Прелюдия до-диез минор', 0.00),
    (3, 2, 'Ноктюрн ми-бемоль мажор, op. 9 № 2', 220.00),
    (4, 3, 'Жаворонок', 120.00),
    (5, NULL, 'Мёртвая вода', NULL),
    (6, NULL, 'Лето без тебя', NULL),
    (7, NULL, 'Ветром, снегом, зноем', NULL);

INSERT INTO Performers (PerformerId, StageName) VALUES
    (1, 'Хаски'), (2, 'Юлия Савичева'), (3, 'Джизус');

INSERT INTO PiecePerformers (PieceId, PerformerId) VALUES
    (5, 1), (6, 2), (6, 3), (7, 1);

INSERT INTO Parts (PartId, PartName) VALUES
    (1, 'Фортепиано'),
    (2, 'Вокал');

INSERT INTO PieceParts (PieceId, PartId, IsLearned) VALUES
    (1, 1, 0), (1, 2, 1), (2, 1, 1), (3, 1, 0), (4, 1, 0), (4, 2, 0),
    (5, 2, 0), (6, 2, 0), (7, 1, 0);

INSERT INTO PracticeSessions (SessionId, PieceId, PartId, StartedAt, DurationMinutes, Notes) VALUES
    ('00000000-0000-0000-0000-000000000001', 1, 2, '2026-10-01T10:00:00', 20, 'Дыхание и фразировка'),
    ('00000000-0000-0000-0000-000000000002', 1, 1, '2026-10-01T11:00:00', 35, 'Аккомпанемент'),
    ('00000000-0000-0000-0000-000000000003', 3, 1, '2026-10-02T15:00:00', 40, 'Левая рука отдельно'),
    ('00000000-0000-0000-0000-000000000004', 3, 1, '2026-10-03T15:00:00', 25, 'Педализация'),
    ('00000000-0000-0000-0000-000000000005', 4, 2, '2026-10-04T13:00:00', 15, 'Дикция'),
    ('00000000-0000-0000-0000-000000000006', 6, 2, '2026-10-05T14:00:00', 30, 'Постановка номера');

COMMIT TRANSACTION;

