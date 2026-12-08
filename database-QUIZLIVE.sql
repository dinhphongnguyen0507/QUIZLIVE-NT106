CREATE DATABASE QuizLiveDB_New;
GO

USE QuizLiveDB_New;
GO

SELECT DB_NAME() AS CurrentDatabase;

USE QuizLiveDB_New;
GO

CREATE TABLE dbo.Hosts
(
    HostId INT IDENTITY(1,1) PRIMARY KEY,

    Username VARCHAR(50) NOT NULL UNIQUE,

    PasswordHash VARCHAR(64) NOT NULL,

    PasswordSalt VARCHAR(64) NOT NULL,

    FullName NVARCHAR(100) NOT NULL,

    CreatedAt DATETIME2 NOT NULL
        DEFAULT SYSDATETIME()
);
GO
CREATE TABLE dbo.QuizSets
(
    QuizSetId INT IDENTITY(1,1) PRIMARY KEY,

    HostId INT NOT NULL,

    Title NVARCHAR(100) NOT NULL,

    Description NVARCHAR(500) NULL,

    CreatedAt DATETIME2 NOT NULL
        DEFAULT SYSDATETIME(),

    CONSTRAINT FK_QuizSets_Hosts
        FOREIGN KEY (HostId)
        REFERENCES dbo.Hosts(HostId)
);
GO

CREATE TABLE dbo.Question
(
    QuestionId INT IDENTITY(1,1) PRIMARY KEY,
    QuizSetId  INT NOT NULL,
    TenCauHoi  NVARCHAR(500) NOT NULL,
    optionA    NVARCHAR(200) NOT NULL,
    optionB    NVARCHAR(200) NOT NULL,
    optionC    NVARCHAR(200) NOT NULL,
    optionD    NVARCHAR(200) NOT NULL,
    DapAn      NVARCHAR(200) NOT NULL,

    CONSTRAINT FK_Question_QuizSets 
        FOREIGN KEY (QuizSetId) REFERENCES dbo.QuizSets(QuizSetId)
        ON DELETE CASCADE
);
GO