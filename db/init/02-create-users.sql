-- Server-level logins (master)
USE master;
GO

IF SUSER_ID(N'$(AdminUser)') IS NULL
    CREATE LOGIN [$(AdminUser)] WITH PASSWORD = N'$(AdminPassword)', CHECK_POLICY = ON;
IF SUSER_ID(N'$(AppUser)') IS NULL
    CREATE LOGIN [$(AppUser)] WITH PASSWORD = N'$(AppPassword)', CHECK_POLICY = ON;
GO

-- Admin has NO server-level roles: it cannot create/drop databases.
-- (Also revokes dbcreator if an earlier run granted it.)
IF IS_SRVROLEMEMBER(N'dbcreator', N'$(AdminUser)') = 1
    ALTER SERVER ROLE [dbcreator] DROP MEMBER [$(AdminUser)];
GO

-- Land both logins in the app database by default.
ALTER LOGIN [$(AdminUser)] WITH DEFAULT_DATABASE = [$(DbName)];
ALTER LOGIN [$(AppUser)] WITH DEFAULT_DATABASE = [$(DbName)];
GO

-- Database-level users
USE [$(DbName)];
GO

-- db_owner = full DDL + data access (read/write/delete) inside this one database only.
IF USER_ID(N'$(AdminUser)') IS NULL
    CREATE USER [$(AdminUser)] FOR LOGIN [$(AdminUser)];
ALTER ROLE [db_owner] ADD MEMBER [$(AdminUser)];
GO

-- App: data operations only (SELECT/INSERT/UPDATE/DELETE + EXEC), no DDL.
IF USER_ID(N'$(AppUser)') IS NULL
    CREATE USER [$(AppUser)] FOR LOGIN [$(AppUser)];
ALTER ROLE [db_datareader] ADD MEMBER [$(AppUser)];
ALTER ROLE [db_datawriter] ADD MEMBER [$(AppUser)];
GRANT EXECUTE TO [$(AppUser)];
GO
PRINT 'Users configured';
GO
