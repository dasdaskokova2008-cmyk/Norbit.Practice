-- 1. Какие партии ещё нужно выучить? Сначала самые дешёвые ноты.
SELECT p.Title, a.PartName, p.SheetMusicPrice
FROM dbo.Pieces AS p
INNER JOIN dbo.PieceParts AS pp ON pp.PieceId = p.PieceId
INNER JOIN dbo.Parts AS a ON a.PartId = pp.PartId
WHERE pp.IsLearned = 0
ORDER BY CASE WHEN p.SheetMusicPrice IS NULL THEN 1 ELSE 0 END, p.SheetMusicPrice, p.PieceId, a.PartId;

-- 2. Сколько времени потрачено на каждое произведение, включая те, где занятий ещё нет?
SELECT p.Title, COUNT(s.SessionId) AS SessionCount,
       COALESCE(SUM(s.DurationMinutes), 0) AS TotalMinutes
FROM dbo.Pieces AS p
LEFT JOIN dbo.PracticeSessions AS s ON s.PieceId = p.PieceId
GROUP BY p.PieceId, p.Title
ORDER BY TotalMinutes DESC, p.PieceId;

-- 3. Весь репертуар. Для дуэта выводим отдельную строку на каждого исполнителя.
SELECT p.Title, c.FullName AS Composer, f.StageName AS Performer, a.PartName
FROM dbo.Composers AS c
RIGHT JOIN dbo.Pieces AS p ON p.ComposerId = c.ComposerId
LEFT JOIN dbo.PiecePerformers AS pf ON pf.PieceId = p.PieceId
LEFT JOIN dbo.Performers AS f ON f.PerformerId = pf.PerformerId
INNER JOIN dbo.PieceParts AS pp ON pp.PieceId = p.PieceId
INNER JOIN dbo.Parts AS a ON a.PartId = pp.PartId
ORDER BY p.PieceId, a.PartId, f.PerformerId;

-- 4. Дневник занятий с названием произведения и партией.
SELECT s.StartedAt, p.Title, a.PartName, s.DurationMinutes, s.Notes
FROM dbo.PracticeSessions AS s
INNER JOIN dbo.Pieces AS p ON p.PieceId = s.PieceId
INNER JOIN dbo.Parts AS a ON a.PartId = s.PartId
ORDER BY s.StartedAt, s.SessionId;

-- 5. Какие произведения уже отрабатывали и голосом, и на фортепиано?
SELECT p.PieceId AS PieceId, p.Title
FROM dbo.Pieces AS p
INNER JOIN dbo.PracticeSessions AS s ON s.PieceId = p.PieceId
INNER JOIN dbo.Parts AS a ON a.PartId = s.PartId
WHERE a.PartName = N'Вокал'
INTERSECT
SELECT p.PieceId AS PieceId, p.Title
FROM dbo.Pieces AS p
INNER JOIN dbo.PracticeSessions AS s ON s.PieceId = p.PieceId
INNER JOIN dbo.Parts AS a ON a.PartId = s.PartId
WHERE a.PartName = N'Фортепиано'
ORDER BY PieceId;
