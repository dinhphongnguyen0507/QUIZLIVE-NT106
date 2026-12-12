USE QuizLiveDB_New;
GO

-- Bang quan ly phong choi do Host tao tu mot bo cau hoi
CREATE TABLE dbo.GameRooms
(
    RoomId    INT IDENTITY(1,1) PRIMARY KEY,

    QuizSetId INT NOT NULL,

    Pin       CHAR(6) NOT NULL,

    Status    VARCHAR(20) NOT NULL
        DEFAULT 'Waiting',

    CreatedAt DATETIME2 NOT NULL
        DEFAULT SYSDATETIME(),

    -- PIN khong duoc trung giua cac phong
    CONSTRAINT UQ_GameRooms_Pin
        UNIQUE (Pin),

    CONSTRAINT FK_GameRooms_QuizSets
        FOREIGN KEY (QuizSetId)
        REFERENCES dbo.QuizSets(QuizSetId)
        ON DELETE CASCADE
);
GO
USE QuizLiveDB_New;
GO

SELECT COLUMN_NAME
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'QuizSets';

USE QuizLiveDB_New;
GO

SELECT OBJECT_ID('dbo.GameRooms', 'U') AS GameRoomsTable;