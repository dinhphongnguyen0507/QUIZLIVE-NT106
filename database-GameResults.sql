USE QuizLiveDB_New;
GO

IF OBJECT_ID('dbo.GameResults', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.GameResults
    (
        ResultId    INT IDENTITY(1,1) PRIMARY KEY,

        RoomId      INT NOT NULL,

        PlayerName  NVARCHAR(100) NOT NULL,

        TotalScore  INT NOT NULL,

        Rank        INT NOT NULL,

        CompletedAt DATETIME2 NOT NULL
            DEFAULT SYSDATETIME(),

        CONSTRAINT FK_GameResults_GameRooms
            FOREIGN KEY (RoomId)
            REFERENCES dbo.GameRooms(RoomId)
            ON DELETE CASCADE
    );
END
GO
