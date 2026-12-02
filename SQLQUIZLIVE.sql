CREATE DATABASE QuizLiveDB; -- Tạo database mới
GO                          -- Thực thi xong lệnh trên mới chạy lệnh dưới
USE QuizLiveDB;             -- Chọn QuizLiveDB làm database đang làm việc
GO
CREATE TABLE Hosts (
    HostId INT IDENTITY(1,1) PRIMARY KEY,          -- Mã định danh tự tăng: 1, 2, 3...
    Username VARCHAR(50) NOT NULL UNIQUE,          -- Tên đăng nhập (không dấu, không trùng)
    PasswordHash VARCHAR(256) NOT NULL,            -- Chuỗi mật khẩu đã mã hóa SHA-256
    FullName NVARCHAR(100) NOT NULL,               -- Họ tên hiển thị (tiếng Việt có dấu)
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()  -- Tự động lấy ngày giờ hiện tại lúc tạo
);
CREATE TABLE QuizSets (
    QuizSetId INT IDENTITY(1,1) PRIMARY KEY,
    HostId INT NOT NULL,                           -- Bộ đề này của Host nào?
    Title NVARCHAR(200) NOT NULL,                  -- Tên bộ câu hỏi (VD: Kiểm tra giữa kỳ)
    Description NVARCHAR(500) NULL,                -- Mô tả ngắn (được phép để trống)
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    
    -- Nối cột HostId của bảng này với cột HostId của bảng Hosts
    CONSTRAINT FK_QuizSets_Hosts FOREIGN KEY (HostId) REFERENCES Hosts(HostId)
);

CREATE TABLE Questions (
    QuestionId INT IDENTITY(1,1) PRIMARY KEY,
    QuizSetId INT NOT NULL,                        -- Câu hỏi này nằm trong bộ đề nào?
    QuestionText NVARCHAR(500) NOT NULL,           -- Nội dung câu hỏi
    OptionA NVARCHAR(255) NOT NULL,                -- Đáp án A
    OptionB NVARCHAR(255) NOT NULL,                -- Đáp án B
    OptionC NVARCHAR(255) NOT NULL,                -- Đáp án C
    OptionD NVARCHAR(255) NOT NULL,                -- Đáp án D
    CorrectAnswer CHAR(1) NOT NULL CHECK (CorrectAnswer IN ('A', 'B', 'C', 'D')),
    TimeLimitSeconds INT NOT NULL DEFAULT 10,      -- Mặc định 10 giây theo đặc tả
    
    -- ON DELETE CASCADE: Nếu xóa bộ đề thì tự động xóa luôn các câu hỏi bên trong nó
    CONSTRAINT FK_Questions_QuizSets FOREIGN KEY (QuizSetId) REFERENCES QuizSets(QuizSetId) ON DELETE CASCADE
);

