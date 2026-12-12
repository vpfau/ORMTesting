IF DB_ID(N'$(DbName)') IS NULL
BEGIN
    CREATE DATABASE [$(DbName)];
    PRINT 'Database $(DbName) created';
END
ELSE
    PRINT 'Database $(DbName) already exists';
GO
