-- ClubDB setup script (run in SSMS, Visual Studio SQL Server Object Explorer, or sqlcmd)
-- Connect to: (LocalDB)\MSSQLLocalDB

IF DB_ID('ClubDB') IS NULL
    CREATE DATABASE ClubDB;
GO

USE ClubDB;
GO

IF OBJECT_ID('dbo.ClubMembers', 'U') IS NULL
CREATE TABLE dbo.ClubMembers (
    ID         INT          NOT NULL PRIMARY KEY,
    StudentId  BIGINT       NOT NULL,
    FirstName  VARCHAR(50)  NULL,
    MiddleName VARCHAR(50)  NULL,
    LastName   VARCHAR(50)  NULL,
    Age        INT          NULL,
    Gender     VARCHAR(50)  NULL,
    Program    VARCHAR(50)  NULL
);
GO

-- Optional sample rows (same as Figure 4 in the lab sheet)
INSERT INTO dbo.ClubMembers (ID, StudentId, FirstName, MiddleName, LastName, Age, Gender, Program) VALUES
(1, 10002907615, 'Jose',     'Santos',     'Cruz',     24, 'Male',   'BS in Computer Science'),
(2, 12008109242, 'Princess', 'Santos',     'Reyes',    22, 'Female', 'BS in Information Technology'),
(3, 10000986341, 'Paul',     'Millagracia','Reyes',    24, 'Male',   'BS in Business Administration'),
(4, 10086546341, 'Jester',   'Pandio',     'Bautista', 21, 'Male',   'BS in Hospitality Management');
GO
