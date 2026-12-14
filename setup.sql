CREATE DATABASE FloresCampusDB;
GO

USE FloresCampusDB;
GO

CREATE TABLE Students
(
    StudentId INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Course NVARCHAR(20) NOT NULL,
    YearLevel INT NOT NULL,

    CONSTRAINT CK_Students_YearLevel
        CHECK (YearLevel BETWEEN 1 AND 4)
);
GO

INSERT INTO Students (FullName, Course, YearLevel)
VALUES
    ('Alexa Cruz', 'BSIT', 1),
    ('Hachi Flo', 'BSIT', 3),
    ('Sam Reyes', 'BSCS', 4);
GO

SELECT * FROM Students;

GO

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