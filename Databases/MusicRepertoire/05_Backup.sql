USE master;
GO

-- Относительное имя использует каталог резервных копий экземпляра SQL Server.
DECLARE @backupFile nvarchar(260) =
    N'MusicRepertoire_' + CONVERT(nvarchar(36), NEWID()) + N'.bak';

BACKUP DATABASE [MusicRepertoire]
TO DISK = @backupFile
WITH COPY_ONLY, CHECKSUM;

RESTORE VERIFYONLY FROM DISK = @backupFile WITH CHECKSUM;
RESTORE FILELISTONLY FROM DISK = @backupFile;

SELECT @backupFile AS BackupFileName,
       SERVERPROPERTY('InstanceDefaultBackupPath') AS DefaultBackupFolder;
