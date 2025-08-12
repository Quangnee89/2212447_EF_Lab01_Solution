-- Create database + tables + seed for Q4
IF DB_ID('EF_Lab_Q4') IS NULL
    CREATE DATABASE EF_Lab_Q4;
GO
USE EF_Lab_Q4;
GO

IF OBJECT_ID('dbo.Post','U') IS NOT NULL DROP TABLE dbo.Post;
IF OBJECT_ID('dbo.Blog','U') IS NOT NULL DROP TABLE dbo.Blog;
GO

CREATE TABLE dbo.Blog
(
    BlogId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL
);
GO

CREATE TABLE dbo.Post
(
    PostId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Title NVARCHAR(200) NOT NULL,
    Content NVARCHAR(MAX) NOT NULL,
    BlogId INT NOT NULL CONSTRAINT FK_Post_Blog FOREIGN KEY REFERENCES dbo.Blog(BlogId)
);
GO

INSERT INTO dbo.Blog(Name) VALUES (N'Văn hóa'), (N'Xã hội'), (N'Tự nhiên'), (N'Kinh tế');
INSERT INTO dbo.Post(Title, Content, BlogId) VALUES
(N'Bóng đá Việt Nam thay huấn luyện viên', N'Ông Nguyễn Hữu Thắng trở thành tân huấn luyện viên tuyển Việt Nam', 1),
(N'Tiêm phòng vắc xin bệnh dại', N'Tiêm phòng ngày 25/02/2012', 2),
(N'Tin tự nhiên', N'Tin tự nhiên', 2),
(N'ABC', N'DEF', 4);
GO
