-- Сравните результаты в исходной базе и в каждой восстановленной копии.
SELECT DB_NAME() AS DatabaseName,
       (SELECT COUNT(*) FROM dbo.Composers) AS Composers,
       (SELECT COUNT(*) FROM dbo.Pieces) AS Pieces,
       (SELECT COUNT(*) FROM dbo.Performers) AS Performers,
       (SELECT COUNT(*) FROM dbo.PiecePerformers) AS PiecePerformers,
       (SELECT COUNT(*) FROM dbo.Parts) AS Parts,
       (SELECT COUNT(*) FROM dbo.PieceParts) AS PieceParts,
       (SELECT COUNT(*) FROM dbo.PracticeSessions) AS PracticeSessions,
       (SELECT SUM(DurationMinutes) FROM dbo.PracticeSessions) AS TotalMinutes;

SELECT name, is_unique, is_disabled
FROM sys.indexes
WHERE object_id = OBJECT_ID(N'dbo.Parts') AND name = N'UX_Parts_PartName';

SELECT COUNT(*) AS EnabledForeignKeys
FROM sys.foreign_keys
WHERE parent_object_id IN (OBJECT_ID(N'dbo.Pieces'), OBJECT_ID(N'dbo.PiecePerformers'), OBJECT_ID(N'dbo.PieceParts'),
                           OBJECT_ID(N'dbo.PracticeSessions'))
  AND is_disabled = 0 AND is_not_trusted = 0;
