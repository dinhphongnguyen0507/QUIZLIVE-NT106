# QuizLive — NT106

**QuizLive** là ứng dụng thi trắc nghiệm trực tuyến theo thời gian thực (lấy cảm hứng từ Kahoot!), được xây dựng cho đồ án môn **Lập trình mạng căn bản (NT106)** theo mô hình **Client–Server** sử dụng **C# WinForms (.NET 10)**, **TCP Socket** và **SQL Server**.

---

## Tính năng nổi bật

### Dành cho Host (Quản trị phòng chơi)
- **Xác thực tài khoản:** Đăng ký / đăng nhập Host với mật khẩu băm (Hash + Salt).
- **Quản lý bộ câu hỏi:** Tạo, xem, chỉnh sửa và xóa câu hỏi trong từng bộ đề.
- **Import câu hỏi từ CSV:** Nạp nhanh bộ câu hỏi từ file `.csv` (kèm file mẫu `sample_questions.csv`).
- **Tạo & điều khiển phòng chơi:**
  - Sinh mã **PIN 6 chữ số** ngẫu nhiên, hỗ trợ sao chép nhanh.
  - Chọn thời gian mỗi câu (`10s / 15s / 20s / 30s`) và tùy chọn **xáo trộn thứ tự câu hỏi**.
  - **Khóa phòng / Mở khóa phòng** (chặn người chơi mới tham gia).
  - **Kick người chơi** ra khỏi sảnh chờ (nút `Kick` hoặc chuột phải).
  - Bật / tắt **Hộp quà bí ẩn** (chỉ cho phép bật khi bộ đề có **>= 10 câu hỏi**).
- **Theo dõi trận đấu realtime:** Hiển thị tiến độ câu hỏi, đồng hồ đếm ngược, số lượng người đã trả lời/đã chọn quà và bảng điểm cập nhật trực tiếp theo từng câu.
- **Bảng xếp hạng & Lịch sử trận đấu:** Giao diện bục vinh danh Top 3 (Podium) sau khi kết thúc trận và lưu trữ, xem lại bảng xếp hạng các trận đã chơi từ SQL Server.

### Dành cho Player (Người chơi)
- **Tham gia linh hoạt:** Nhập **IP Server**, **mã PIN 6 số** và tên hiển thị để vào phòng chờ.
- **Thi đấu thời gian thực:**
  - Hiển thị câu hỏi tự căn chỉnh cỡ chữ rõ nét theo độ dài và kích thước cửa sổ / DPI.
  - Thanh thời gian đếm ngược trực quan, đổi màu cảnh báo khi sắp hết giờ.
  - Phản hồi màu đáp án đúng / sai rõ ràng ngay sau khi trả lời (tô đậm đáp án đúng, làm mờ các đáp án còn lại).
- **Vòng Hộp quà bí ẩn (Mystery Box) đồng bộ:**
  - Khi Host bật chế độ này, giữa các câu hỏi (khoảng 2 lần cho bộ đề 10 câu) Server đồng loạt chuyển màn hình chơi sang **4 hộp quà bí ẩn** trong **10 giây**.
  - Gồm 4 chức năng bị che và xáo trộn ngẫu nhiên:
    - **50:50:** Tự động loại bỏ 2 đáp án sai ở câu hỏi tiếp theo.
    - **x2 Điểm:** Nhân đôi điểm nếu trả lời đúng câu hỏi tiếp theo.
    - **+ Điểm ngẫu nhiên:** Cộng thẳng từ `+100` đến `+500` điểm.
    - **- Điểm ngẫu nhiên:** Trừ từ `-100` đến `-300` điểm (điểm tối thiểu là `0`, không bị âm).
  - Người chơi có thể mở 1 hộp hoặc bấm **Bỏ qua**; các chức năng có thể xuất hiện và sử dụng lại ở các vòng sau.
- **Kết quả cá nhân:** Hiển thị điểm số, thứ hạng cá nhân và bảng xếp hạng chung cuối trận.

### Hiệu ứng âm thanh đồng bộ
- Tích hợp sẵn âm thanh (vào phòng, bắt đầu trận, đếm ngược 3 giây cuối, trả lời đúng/sai, mở hộp quà, bị kick, hết giờ, chiến thắng) kèm nút **Bật / Tắt âm thanh** trên cả Host và Player.

---

## Kiến trúc & Công nghệ

| Thành phần | Công nghệ / Giao thức |
| :--- | :--- |
| **Giao diện (Desktop)** | C# Windows Forms (`.NET 10.0-windows`) |
| **Giao tiếp mạng** | `TcpListener` / `TcpClient`, truyền thông điệp **JSON theo dòng (UTF-8)** qua cổng TCP **`5000`** |
| **Cơ sở dữ liệu** | Microsoft SQL Server (`Microsoft.Data.SqlClient`) |
| **Triển khai Online** | Windows Server VM (Azure for Students) + SQL Server Express |

### Các gói tin giao thức chính (`QUIZLIVE.shared/Messages/MessageTypes.cs`)
- **Xác thực & Bộ đề:** `REGISTER_*`, `LOGIN_*`, `CREATE_QUIZ_SET_*`, `GET_MY_QUIZ_SETS_*`, `GET_QUIZ_DETAILS_*`, `ADD_QUESTIONS_*`
- **Phòng chờ & Quản lý:** `CREATE_ROOM_*`, `JOIN_ROOM_*`, `LEAVE_ROOM_*`, `ROOM_PLAYERS_UPDATED`, `TOGGLE_LOCK_ROOM_*`, `KICK_PLAYER_*`, `KICKED_FROM_ROOM`
- **Trận đấu & Hộp quà bí ẩn:** `START_GAME_*`, `GAME_STARTED`, `QUESTION_DATA`, `SUBMIT_ANSWER_*`, `MYSTERY_BOX_ROUND`, `USE_POWERUP_*`, `LEADERBOARD_UPDATED`, `GAME_FINISHED`, `GAME_RESULTS`
- **Lịch sử:** `GET_MATCH_HISTORY_*`, `GET_MATCH_RESULTS_*`

---

## Cấu trúc thư mục

```text
QUIZLIVE-NT106/
├── QUIZLIVE.server/            # Ứng dụng Server (TCP port 5000, xử lý nghiệp vụ & SQL Server)
│   ├── Database/               # DatabaseConnection.cs (chuỗi kết nối SQL)
│   ├── Forms/                  # Frmserver (giao diện điều khiển & log Server)
│   ├── Repositories/           # Truy vấn Hosts, QuizSets, Question, GameRooms, GameResults
│   └── Services/               # AuthService, PasswordHasher, RoomManager
├── QUIZLIVE.client/            # Ứng dụng Client (Host & Player)
│   ├── Forms/                  # Đăng nhập, Dashboard Host, Tạo/Import câu hỏi, Phòng chờ, Chơi game, BXH, Lịch sử
│   └── Services/               # ClientNetworkService, SoundEffectService
├── QUIZLIVE.shared/            # Thư viện dùng chung giữa Server và Client
│   ├── Auth/                   # DTO đăng ký / đăng nhập
│   ├── BoCauHoi/               # Model bộ câu hỏi
│   └── Messages/               # NetworkMessage, MessageTypes, ProtocolJson & các DTO gói tin
├── database-QUIZLIVE.sql       # Script SQL 1: tạo database QuizLiveDB_New & bảng gốc
├── database-GameRooms.sql      # Script SQL 2: tạo bảng GameRooms
├── database-GameResults.sql    # Script SQL 3: tạo bảng GameResults
├── sample_questions.csv        # File CSV câu hỏi mẫu (10 câu)
└── QUIZLIVETEST1.slnx          # Solution file
```

---

## Hướng dẫn cài đặt và chạy

### 1. Yêu cầu môi trường
- **.NET 10.0 SDK** (hoặc .NET 10.0 Windows Desktop Runtime nếu chỉ chạy file `.exe`).
- **SQL Server** (SQL Server Express hoặc Developer) và **SSMS**.
- **Visual Studio 2022 / 2026** (khuyên dùng) hoặc `dotnet CLI`.

### 2. Khởi tạo cơ sở dữ liệu
Mở **SQL Server Management Studio (SSMS)** và chạy lần lượt **3 file SQL** theo đúng thứ tự:
1. `database-QUIZLIVE.sql`
2. `database-GameRooms.sql`
3. `database-GameResults.sql`

### 3. Cấu hình chuỗi kết nối SQL
Mở `QUIZLIVE.server/Database/DatabaseConnection.cs` và sửa giá trị `Server=...` cho khớp với SQL Server trên máy chạy Server (giữ nguyên `Database=QuizLiveDB_New`), ví dụ:
```csharp
private static readonly string connectionString = @"Server=localhost\SQLEXPRESS;
      Database=QuizLiveDB_New;
      Integrated Security=True;
      Encrypt=True;
      TrustServerCertificate=True;";
```

### 4. Build và chạy trên máy cục bộ
```powershell
# Build toàn bộ solution
dotnet build QUIZLIVETEST1.slnx

# Chạy Server
dotnet run --project QUIZLIVE.server/QUIZLIVE.server.csproj

# Chạy Client (có thể mở nhiều cửa sổ để đóng vai Host và các Player)
dotnet run --project QUIZLIVE.client/QUIZLIVE.client.csproj
```
1. Trên cửa sổ `QUIZLIVE.server`, bấm **Test Database** để xác nhận kết nối SQL thành công, sau đó bấm **Khởi động server** (chờ dòng `Server dang lang nghe tren port 5000`).
2. Trên cửa sổ `QUIZLIVE.client`, giữ nguyên IP `127.0.0.1` (nếu chạy cùng máy), chọn vai trò **Host** hoặc **Player** để bắt đầu.

---

## Kết nối nhiều máy

### Trong mạng LAN / Wi-Fi chung
1. Trên máy chạy **Server**, mở **PowerShell (Run as Administrator)** và cho phép cổng TCP `5000`:
   ```powershell
   New-NetFirewallRule -DisplayName "QuizLive Server TCP 5000" -Direction Inbound -Protocol TCP -LocalPort 5000 -Profile Any -Action Allow
   ```
2. Xem địa chỉ IPv4 của máy Server bằng lệnh `ipconfig` (hoặc nhìn mục **Địa chỉ mạng LAN** trên phòng chờ Host).
3. Trên các máy **Client** (cùng mạng Wi-Fi/LAN), nhập đúng IPv4 đó thay cho `127.0.0.1` rồi kết nối.

### Qua Internet (Azure Windows VM)
1. Tạo **Windows Server 2022 VM** trên **Azure for Students** và thêm **Inbound port rule** cho `TCP 5000` (Source port `*`, Destination port `5000`, Action `Allow`).
2. Kết nối RDP vào VM, mở Windows Firewall cổng `5000` bằng lệnh PowerShell ở trên.
3. Cài **.NET 10.0 Windows Desktop Runtime (x64)** và **SQL Server Express (`localhost\SQLEXPRESS`)**, sau đó chạy 3 file `.sql`.
4. Build bản `Release` của `QUIZLIVE.server` (với `Server=localhost\SQLEXPRESS;`), chép thư mục `bin\Release\net10.0-windows\` lên VM và chạy `QUIZLIVE.server.exe`.
5. Đóng cửa sổ RDP bằng dấu **X (Disconnect)** để Server tiếp tục chạy ngầm. Các máy Client ở bất kỳ đâu nhập **Public IP** của VM để tham gia.

> Lưu ý: Nhớ bấm **Stop** máy ảo trên Azure Portal khi không sử dụng để tiết kiệm credit.

---

## Định dạng file CSV Import câu hỏi

File CSV sử dụng bảng mã **UTF-8** với 7 cột (có thể tham khảo trực tiếp file `sample_questions.csv`):

```csv
CauHoi,OptionA,OptionB,OptionC,OptionD,DapAn,TimeLimit
TCP là giao thức thuộc tầng nào trong mô hình OSI?,Tầng Vật lý,Tầng Mạng,Tầng Giao vận,Tầng Ứng dụng,C,10
"Giao thức nào đảm bảo truyền dữ liệu tin cậy, đúng thứ tự?",UDP,ICMP,TCP,ARP,C,10
```
- Nếu nội dung câu hỏi hoặc đáp án có chứa **dấu phẩy (`,`)** hoặc **dấu ngoặc kép (`"`)**, cần đặt toàn bộ ô đó trong cặp dấu ngoặc kép `"..."` (dấu ngoặc kép bên trong nhân đôi thành `""`).

---

## Nhóm thực hiện — Lớp NT106

| STT | Họ và tên | MSSV |
| :-: | :--- | :---: |
| 1 | Nguyễn Đình Phong | 25521382 |
| 2 | Nguyễn Minh Quang | 25521527 |
| 3 | Giường Phát Đức | 25520326 |
| 4 | Nguyễn Hồ Thanh Phú | 25521404 |
| 5 | Hồ Anh Khoa | 25520855 |
