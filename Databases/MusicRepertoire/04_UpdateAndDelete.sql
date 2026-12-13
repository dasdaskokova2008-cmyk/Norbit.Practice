-- Выполните весь файл целиком, чтобы после демонстрации вернуть исходные данные.
SET XACT_ABORT ON;
BEGIN TRANSACTION;

-- Отмечаем выученный аккомпанемент к романсу «Сирень».
UPDATE dbo.PieceParts
SET IsLearned = 1
OUTPUT inserted.PieceId, inserted.PartId, deleted.IsLearned AS WasLearned, inserted.IsLearned AS IsLearned
WHERE PieceId = 1 AND PartId = 1;

-- Удаляем одну ошибочную запись из дневника.
DELETE FROM dbo.PracticeSessions
OUTPUT deleted.SessionId, deleted.StartedAt, deleted.DurationMinutes
WHERE SessionId = '00000000-0000-0000-0000-000000000005';

ROLLBACK TRANSACTION;
