USE FloresCampusDB;
GO

IF OBJECT_ID('dbo.Users', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users
    (
        UserId INT IDENTITY(1,1) PRIMARY KEY,
        Username NVARCHAR(50) NOT NULL UNIQUE,
        Salt VARBINARY(16) NOT NULL,
        Hash VARBINARY(32) NOT NULL
    );
END;
GO

SELECT * FROM dbo.Users; 