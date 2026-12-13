USE master;
GO

-- Создаём учебную базу один раз.
IF DB_ID(N'MusicRepertoire') IS NULL
    EXEC(N'CREATE DATABASE [MusicRepertoire]');
GO
