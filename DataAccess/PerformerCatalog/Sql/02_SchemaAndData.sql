-- Выберите пустую учебную базу в списке над окном запроса.
IF DB_NAME() NOT IN (N'MusicRepertoire', N'MusicRepertoire_FromScript')
    THROW 50001, N'Выберите MusicRepertoire или MusicRepertoire_FromScript.', 1;

IF EXISTS (SELECT 1 FROM sys.tables WHERE is_ms_shipped = 0)
    THROW 50002, N'Для загрузки примеров нужна пустая база.', 1;

SET XACT_ABORT ON;
BEGIN TRANSACTION;

-- У одного композитора может быть несколько произведений.
CREATE TABLE dbo.Composers
(
    ComposerId int PRIMARY KEY,
    FullName nvarchar(120) NOT NULL CHECK (LEN(TRIM(FullName)) > 0)
);

CREATE TABLE dbo.Pieces
(
    PieceId int PRIMARY KEY,
    ComposerId int NULL REFERENCES dbo.Composers(ComposerId),
    Title nvarchar(150) NOT NULL CHECK (LEN(TRIM(Title)) > 0),
    SheetMusicPrice decimal(10, 2) NULL CHECK (SheetMusicPrice >= 0)
);

-- У одной песни может быть несколько исполнителей.
CREATE TABLE dbo.Performers
(
    PerformerId int PRIMARY KEY,
    StageName nvarchar(120) NOT NULL CHECK (LEN(TRIM(StageName)) > 0)
);

CREATE TABLE dbo.PiecePerformers
(
    PieceId int NOT NULL REFERENCES dbo.Pieces(PieceId),
    PerformerId int NOT NULL REFERENCES dbo.Performers(PerformerId),
    PRIMARY KEY (PieceId, PerformerId)
);

-- Один вид партии хранится в справочнике один раз.
CREATE TABLE dbo.Parts
(
    PartId int PRIMARY KEY,
    PartName nvarchar(60) NOT NULL CHECK (LEN(TRIM(PartName)) > 0)
);

CREATE UNIQUE INDEX UX_Parts_PartName ON dbo.Parts(PartName);

-- Вокал и аккомпанемент одного романса можно выучить в разное время.
CREATE TABLE dbo.PieceParts
(
    PieceId int NOT NULL REFERENCES dbo.Pieces(PieceId),
    PartId int NOT NULL REFERENCES dbo.Parts(PartId),
    IsLearned bit NOT NULL DEFAULT 0,
    PRIMARY KEY (PieceId, PartId)
);

-- Записываем занятие только для партии, которая есть у произведения.
CREATE TABLE dbo.PracticeSessions
(
    SessionId uniqueidentifier PRIMARY KEY DEFAULT NEWID(),
    PieceId int NOT NULL,
    PartId int NOT NULL,
    StartedAt datetime2(0) NOT NULL,
    DurationMinutes int NOT NULL CHECK (DurationMinutes > 0),
    Notes nvarchar(300) NULL,
    FOREIGN KEY (PieceId, PartId) REFERENCES dbo.PieceParts(PieceId, PartId)
);

INSERT INTO dbo.Composers (ComposerId, FullName) VALUES
    (1, N'Сергей Рахманинов'),
    (2, N'Фридерик Шопен'),
    (3, N'Михаил Глинка');

INSERT INTO dbo.Pieces (PieceId, ComposerId, Title, SheetMusicPrice) VALUES
    (1, 1, N'Сирень', 150.50),
    (2, 1, N'Прелюдия до-диез минор', 0.00),
    (3, 2, N'Ноктюрн ми-бемоль мажор, op. 9 № 2', 220.00),
    (4, 3, N'Жаворонок', 120.00),
    (5, NULL, N'Мёртвая вода', NULL),
    (6, NULL, N'Лето без тебя', NULL),
    (7, NULL, N'Ветром, снегом, зноем', NULL);

INSERT INTO dbo.Performers (PerformerId, StageName) VALUES
    (1, N'Хаски'), (2, N'Юлия Савичева'), (3, N'Джизус');

INSERT INTO dbo.PiecePerformers (PieceId, PerformerId) VALUES
    (5, 1), (6, 2), (6, 3), (7, 1);

INSERT INTO dbo.Parts (PartId, PartName) VALUES
    (1, N'Фортепиано'),
    (2, N'Вокал');

INSERT INTO dbo.PieceParts (PieceId, PartId, IsLearned) VALUES
    (1, 1, 0), (1, 2, 1), (2, 1, 1), (3, 1, 0), (4, 1, 0), (4, 2, 0),
    (5, 2, 0), (6, 2, 0), (7, 1, 0);

INSERT INTO dbo.PracticeSessions (SessionId, PieceId, PartId, StartedAt, DurationMinutes, Notes) VALUES
    ('00000000-0000-0000-0000-000000000001', 1, 2, '2026-10-01T10:00:00', 20, N'Дыхание и фразировка'),
    ('00000000-0000-0000-0000-000000000002', 1, 1, '2026-10-01T11:00:00', 35, N'Аккомпанемент'),
    ('00000000-0000-0000-0000-000000000003', 3, 1, '2026-10-02T15:00:00', 40, N'Левая рука отдельно'),
    ('00000000-0000-0000-0000-000000000004', 3, 1, '2026-10-03T15:00:00', 25, N'Педализация'),
    ('00000000-0000-0000-0000-000000000005', 4, 2, '2026-10-04T13:00:00', 15, N'Дикция'),
    ('00000000-0000-0000-0000-000000000006', 6, 2, '2026-10-05T14:00:00', 30, N'Постановка номера');

COMMIT TRANSACTION;
