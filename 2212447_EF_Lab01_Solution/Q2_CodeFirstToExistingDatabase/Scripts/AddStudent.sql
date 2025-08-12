USE EF_Lab_Q2;
GO
IF OBJECT_ID('dbo.Student', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Student
    (
        StudentId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        StudentName NVARCHAR(50) NOT NULL,
        StudentAddress NVARCHAR(50) NULL
    );
END
GO
