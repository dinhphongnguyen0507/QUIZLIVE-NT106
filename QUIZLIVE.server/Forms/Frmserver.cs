
using QUIZLIVE.server.Database;
using QUIZLIVE.server.Services;
using QUIZLIVE.shared.Auth;
using QUIZLIVE.shared.Messages;
using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using QUIZLIVE.server.Repositories;
using QUIZLIVE.shared.BoCauHoi;

namespace QUIZLIVE.server
{
    public partial class Frmserver : Form
    {
        private TcpListener? server;
        private bool isClosing = false;

        private readonly AuthService authService = new AuthService();
        private readonly QuizSetRepository quizSetRepository = new QuizSetRepository();
        private readonly GameRoomRepository gameRoomRepository = new GameRoomRepository();
        private readonly GameResultRepository gameResultRepository = new GameResultRepository();
        private readonly RoomManager roomManager = new RoomManager();
        private const int DefaultQuestionTimeSeconds = 10;

        public Frmserver()
        {
            InitializeComponent();
        }
        
        private async void btnStartServer_Click(object sender, EventArgs e)
        {
            try
            {
                server = new TcpListener(IPAddress.Any, 5000);
                server.Start();

                WriteLog("Server dang lang nghe tren port 5000");

                while (!isClosing)
                {
                    TcpClient client = await server.AcceptTcpClientAsync();

                    WriteLog(
                        "Co Client ket noi: " +
                        client.Client.RemoteEndPoint
                    );

                    _ = HandleClientAsync(client);
                }
            }
            catch (SocketException) when (isClosing)
            {
            }
            catch (ObjectDisposedException) when (isClosing)
            {
            }
            catch (Exception ex)
            {
                WriteLog("Loi Server: " + ex.Message);
            }
            finally
            {
                server?.Stop();
                server = null;
                WriteLog("Server da dung.");
            }
        }

        private async Task HandleClientAsync(TcpClient client)
        {
            string address = client.Client.RemoteEndPoint?.ToString() ?? "Unknown";
            int? hostIdDangNhap = null;

            try
            {
                using (client)
                using (NetworkStream stream = client.GetStream())
                using (StreamReader reader = new StreamReader(
                    stream, Encoding.UTF8, false, 1024, true))
                using (StreamWriter writer = new StreamWriter(
                    stream, new UTF8Encoding(false), 1024, true))
                {
                    writer.AutoFlush = true;
                    ClientConnection clientConn = new ClientConnection(writer);

                    try
                    {
                        while (!isClosing)
                        {
                            string? line = await reader.ReadLineAsync();

                            if (line == null)
                                break;

                            try
                            {
                                NetworkMessage? request =
                                    ProtocolJson.Deserialize<NetworkMessage>(line);

                                if (request == null)
                                    continue;

                                WriteLog("Nhan yeu cau: " + request.Type);

                                NetworkMessage response = ProcessRequest(
                                    request,
                                    ref hostIdDangNhap,
                                    clientConn,
                                    out List<RoomUpdateNotification> notifications,
                                    out List<GameStartedNotification> gameStartedNotifications,
                                    out List<QuestionBroadcastNotification> questionNotifications,
                                    out List<LeaderboardUpdateNotification> leaderboardNotifications,
                                    out List<KickedPlayerNotification> kickedNotifications);

                                await clientConn.SendMessageAsync(response);

                                if (kickedNotifications.Count > 0)
                                    await SendKickedNotificationsAsync(kickedNotifications);
                                if (notifications.Count > 0)
                                    await SendRoomUpdateNotificationsAsync(notifications);
                                if (gameStartedNotifications.Count > 0)
                                    await SendGameStartedNotificationsAsync(gameStartedNotifications);
                                if (questionNotifications.Count > 0)
                                {
                                    await SendQuestionNotificationsAsync(questionNotifications);
                                    foreach (QuestionBroadcastNotification item in questionNotifications)
                                    {
                                        _ = RunQuestionSequenceAsync(item.RoomId);
                                    }
                                }
                                if (leaderboardNotifications.Count > 0)
                                    await SendLeaderboardNotificationsAsync(leaderboardNotifications);
                            }
                            catch (Exception ex)
                            {
                                WriteLog("Loi xu ly du lieu: " + ex.Message);
                            }
                        }
                    }
                    finally
                    {
                        RoomUpdateNotification? disconnectNotification =
                            roomManager.HandleDisconnect(clientConn);

                        if (disconnectNotification != null)
                        {
                            await SendRoomUpdateNotificationsAsync(
                                new[] { disconnectNotification });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (!isClosing)
                    WriteLog("Loi Client: " + ex.Message);
            }
            finally
            {
                WriteLog("Client ngat ket noi: " + address);
            }
        }

        private NetworkMessage ProcessRequest(
              NetworkMessage request,
              ref int? hostIdDangNhap,
              ClientConnection clientConn,
              out List<RoomUpdateNotification> notifications,
              out List<GameStartedNotification> gameStartedNotifications,
              out List<QuestionBroadcastNotification> questionNotifications,
              out List<LeaderboardUpdateNotification> leaderboardNotifications,
              out List<KickedPlayerNotification> kickedNotifications)
        {
            notifications = new List<RoomUpdateNotification>();
            gameStartedNotifications = new List<GameStartedNotification>();
            questionNotifications = new List<QuestionBroadcastNotification>();
            leaderboardNotifications = new List<LeaderboardUpdateNotification>();
            kickedNotifications = new List<KickedPlayerNotification>();
            object result;
            string responseType = "ERROR";

            try
            {
                switch (request.Type)
                {
                    case MessageTypes.SubmitAnswerRequest:
                        {
                            responseType = MessageTypes.SubmitAnswerResponse;

                            SubmitAnswerRequest? data =
                                ProtocolJson.ReadData<SubmitAnswerRequest>(request.Data);

                            if (data == null ||
                                data.RoomId <= 0 ||
                                data.QuestionId <= 0 ||
                                string.IsNullOrWhiteSpace(data.SelectedOption))
                            {
                                result = new SubmitAnswerResponse
                                {
                                    Success = false,
                                    Message = "Du lieu dap an khong hop le."
                                };

                                break;
                            }
                            AnswerEvaluation ketQua = roomManager.SubmitPlayerAnswer(
                                data.RoomId,
                                data.QuestionId,
                                data.SelectedOption,
                                clientConn);

                            result = new SubmitAnswerResponse
                            {
                                Success = ketQua.Success,
                                IsCorrect = ketQua.IsCorrect,
                                PointsAwarded = ketQua.PointsAwarded,
                                TotalScore = ketQua.TotalScore,
                                CorrectOption = ketQua.CorrectOption,
                                Message = ketQua.Message,
                                DoublePointsApplied = ketQua.DoublePointsApplied
                            };

                            if (ketQua.Success)
                            {
                                LeaderboardUpdateNotification? lbUpdate =
                                    roomManager.GetHostLeaderboardUpdate(data.RoomId);
                                if (lbUpdate != null)
                                    leaderboardNotifications.Add(lbUpdate);

                                WriteLog(
                                    $"Player tra loi cau {data.QuestionId}: " +
                                    $"{data.SelectedOption}, Diem +{ketQua.PointsAwarded}, " +
                                    $"Tong = {ketQua.TotalScore}");
                            }

                            break;
                        }
                    case MessageTypes.UsePowerUpRequest:
                        {
                            responseType = MessageTypes.UsePowerUpResponse;

                            UsePowerUpRequest? data =
                                ProtocolJson.ReadData<UsePowerUpRequest>(request.Data);

                            if (data == null ||
                                data.RoomId <= 0 ||
                                string.IsNullOrWhiteSpace(data.PowerUpType))
                            {
                                result = new UsePowerUpResponse
                                {
                                    Success = false,
                                    Message = "Dữ liệu hộp quà không hợp lệ."
                                };
                                break;
                            }

                            PowerUpEvaluation eval = roomManager.UsePlayerPowerUp(
                                data.RoomId,
                                data.RoundNumber,
                                data.PowerUpType,
                                clientConn);

                            result = new UsePowerUpResponse
                            {
                                Success = eval.Success,
                                PowerUpType = eval.PowerUpType,
                                Message = eval.Message,
                                EliminatedOptions = eval.EliminatedOptions,
                                ScoreDelta = eval.ScoreDelta,
                                TotalScore = eval.TotalScore
                            };

                            if (eval.Success)
                            {
                                LeaderboardUpdateNotification? lbUpdate =
                                    roomManager.GetHostLeaderboardUpdate(data.RoomId);
                                if (lbUpdate != null)
                                    leaderboardNotifications.Add(lbUpdate);

                                WriteLog(
                                    $"Player mo hop qua vong #{data.RoundNumber}: {eval.PowerUpType} " +
                                    $"(RoomId = {data.RoomId}), Delta = {eval.ScoreDelta}, Tong = {eval.TotalScore}");
                            }

                            break;
                        }
                    case MessageTypes.StartGameRequest:
                        {
                            responseType = MessageTypes.StartGameResponse;

                            StartGameRequest? data =
                                ProtocolJson.ReadData<StartGameRequest>(request.Data);
                            if (!hostIdDangNhap.HasValue)
                            {
                                result = new StartGameResponse
                                {
                                    Success = false,
                                    Message = "Ban chua dang nhap Host."
                                };

                                break;
                            }
                            if (data == null || data.RoomId <= 0)
                            {
                                result = new StartGameResponse
                                {
                                    Success = false,
                                    Message = "Ma phong khong hop le."
                                };

                                break;
                            }
                            if (!roomManager.TryGetPlayersForHostRoom(
                                data.RoomId,
                                clientConn,
                                out List<ClientConnection> players))
                            {
                                result = new StartGameResponse
                                {
                                    Success = false,
                                    Message = "Ban khong co quyen quan ly phong nay."
                                };

                                break;
                            }
                            if (players.Count == 0)
                            {
                                result = new StartGameResponse
                                {
                                    Success = false,
                                    Message = "Chua co nguoi choi tham gia."
                                };

                                break;
                            }
                            int? quizSetId = gameRoomRepository.GetQuizSetIdByRoomId(data.RoomId);
                            if (!quizSetId.HasValue)
                            {
                                result = new StartGameResponse
                                {
                                    Success = false,
                                    Message = "Khong tim thay bo cau hoi cua phong nay."
                                };

                                break;
                            }
                            Dictionary<int, string> dapAnDung = quizSetRepository.GetCorrectOptionsForQuizSet(quizSetId.Value);
                            int questionTimeLimit = (data.TimeLimitSeconds >= 5 && data.TimeLimitSeconds <= 120)
                                ? data.TimeLimitSeconds
                                : DefaultQuestionTimeSeconds;

                            List<QuestionMessage> danhSachCauHoi =
                                quizSetRepository.GetQuestionsForRoom(
                                    quizSetId.Value,
                                    data.RoomId,
                                    questionTimeLimit);
                            if (danhSachCauHoi.Count == 0)
                            {
                                result = new StartGameResponse
                                {
                                    Success = false,
                                    Message = "Bo cau hoi chua co cau hoi nao."
                                };

                                break;
                            }
                            if (data.EnableMysteryBox && danhSachCauHoi.Count < 10)
                            {
                                result = new StartGameResponse
                                {
                                    Success = false,
                                    Message = "Bộ câu hỏi phải có từ 10 câu trở lên để bật chức năng Hộp quà bí ẩn."
                                };

                                break;
                            }
                            if (data.ShuffleQuestions && danhSachCauHoi.Count > 1)
                            {
                                for (int i = danhSachCauHoi.Count - 1; i > 0; i--)
                                {
                                    int j = Random.Shared.Next(i + 1);
                                    (danhSachCauHoi[i], danhSachCauHoi[j]) = (danhSachCauHoi[j], danhSachCauHoi[i]);
                                }

                                for (int i = 0; i < danhSachCauHoi.Count; i++)
                                {
                                    danhSachCauHoi[i].QuestionIndex = i + 1;
                                    danhSachCauHoi[i].TotalQuestions = danhSachCauHoi.Count;
                                }
                            }
                            bool daBatDau = gameRoomRepository.StartRoom(data.RoomId);

                            if (!daBatDau)
                            {
                                result = new StartGameResponse
                                {
                                    Success = false,
                                    Message = "Phong khong ton tai hoac da bat dau."
                                };

                                break;
                            }
                            QuestionMessage? firstQuestion =
                                roomManager.InitializeRoomQuestions(
                                    data.RoomId,
                                    danhSachCauHoi,
                                    dapAnDung,
                                    data.EnableMysteryBox);

                            gameStartedNotifications.Add(
                                new GameStartedNotification(data.RoomId, players, data.EnableMysteryBox)
                            );
                            if (firstQuestion != null)
                            {
                                questionNotifications.Add(
                                    new QuestionBroadcastNotification(
                                        data.RoomId,
                                        firstQuestion,
                                        players)
                                );
                            }

                            LeaderboardUpdateNotification? initialLeaderboard =
                                roomManager.GetHostLeaderboardUpdate(data.RoomId);
                            if (initialLeaderboard != null)
                                leaderboardNotifications.Add(initialLeaderboard);

                            result = new StartGameResponse
                            {
                                Success = true,
                                Message = "Bat dau tro choi thanh cong.",
                                RoomId = data.RoomId
                            };

                            WriteLog(
                                $"Phong RoomId = {data.RoomId} (QuizSetId = {quizSetId.Value}) " +
                                $"da bat dau voi {danhSachCauHoi.Count} cau hoi. " +
                                $"Da phat QuestionId = {firstQuestion?.QuestionId}.");

                            break;
                        }

                    case MessageTypes.JoinRoomRequest:
                        {
                            responseType = MessageTypes.JoinRoomResponse;

                            JoinRoomRequest? data =
                                ProtocolJson.ReadData<JoinRoomRequest>(request.Data);
                            if (data == null ||
                                string.IsNullOrWhiteSpace(data.PlayerName) ||
                                data.PlayerName.Trim().Length > 30 ||
                                string.IsNullOrWhiteSpace(data.Pin) ||
                                data.Pin.Length != 6)
                            {
                                result = new JoinRoomResponse
                                {
                                    Success = false,
                                    Message = "Thong tin tham gia phong khong hop le."
                                };

                                break;
                            }
                            bool pinHopLe = true;

                            foreach (char kyTu in data.Pin)
                            {
                                if (kyTu < '0' || kyTu > '9')
                                {
                                    pinHopLe = false;
                                    break;
                                }
                            }
                            if (!pinHopLe)
                            {
                                result = new JoinRoomResponse
                                {
                                    Success = false,
                                    Message = "PIN chi duoc chua 6 chu so."
                                };
                                break;
                            }
                            int? roomId = gameRoomRepository.GetWaitingRoomIdByPin(data.Pin);
                            if (!roomId.HasValue)
                            {
                                result = new JoinRoomResponse
                                {
                                    Success = false,
                                    Message = "Phong khong ton tai hoac khong con cho nguoi choi."
                                };
                                break;
                            }
                            if (roomManager.IsRoomLocked(roomId.Value))
                            {
                                result = new JoinRoomResponse
                                {
                                    Success = false,
                                    Message = "Phòng đã bị Host khóa, không thể tham gia lúc này."
                                };
                                break;
                            }
                            notifications.AddRange(
                                roomManager.AddPlayerToRoom(
                                    roomId.Value,
                                    data.PlayerName,
                                    clientConn));

                            result = new JoinRoomResponse
                            {
                                Success = true,
                                Message = "Tham gia phong thanh cong.",
                                RoomId = roomId.Value,
                                Players = roomManager.GetPlayersSnapshot(roomId.Value)
                            };

                            WriteLog(
                                $"Player {data.PlayerName} da tham gia RoomId = {roomId.Value}"
                            );
                            break;
                        }
                    case MessageTypes.ToggleLockRoomRequest:
                        {
                            responseType = MessageTypes.ToggleLockRoomResponse;

                            if (!hostIdDangNhap.HasValue)
                            {
                                result = new ToggleLockRoomResponse
                                {
                                    Success = false,
                                    Message = "Bạn chưa đăng nhập Host."
                                };
                                break;
                            }

                            ToggleLockRoomRequest? data =
                                ProtocolJson.ReadData<ToggleLockRoomRequest>(request.Data);

                            if (data == null || data.RoomId <= 0)
                            {
                                result = new ToggleLockRoomResponse
                                {
                                    Success = false,
                                    Message = "Mã phòng không hợp lệ."
                                };
                                break;
                            }

                            if (!roomManager.TrySetRoomLocked(
                                data.RoomId,
                                clientConn,
                                data.IsLocked,
                                out string lockError))
                            {
                                result = new ToggleLockRoomResponse
                                {
                                    Success = false,
                                    IsLocked = roomManager.IsRoomLocked(data.RoomId),
                                    Message = lockError
                                };
                                break;
                            }

                            result = new ToggleLockRoomResponse
                            {
                                Success = true,
                                IsLocked = data.IsLocked,
                                Message = data.IsLocked ? "Đã khóa phòng." : "Đã mở khóa phòng."
                            };

                            WriteLog($"HostId = {hostIdDangNhap.Value} da {(data.IsLocked ? "khoa" : "mo khoa")} RoomId = {data.RoomId}.");
                            break;
                        }
                    case MessageTypes.KickPlayerRequest:
                        {
                            responseType = MessageTypes.KickPlayerResponse;

                            if (!hostIdDangNhap.HasValue)
                            {
                                result = new KickPlayerResponse
                                {
                                    Success = false,
                                    Message = "Bạn chưa đăng nhập Host."
                                };
                                break;
                            }

                            KickPlayerRequest? data =
                                ProtocolJson.ReadData<KickPlayerRequest>(request.Data);

                            if (data == null || data.RoomId <= 0 || string.IsNullOrWhiteSpace(data.PlayerName))
                            {
                                result = new KickPlayerResponse
                                {
                                    Success = false,
                                    Message = "Thông tin kick người chơi không hợp lệ."
                                };
                                break;
                            }

                            if (!roomManager.TryKickPlayer(
                                data.RoomId,
                                clientConn,
                                data.PlayerName,
                                out KickedPlayerNotification? kickedNotif,
                                out RoomUpdateNotification? updateNotif,
                                out string kickError))
                            {
                                result = new KickPlayerResponse
                                {
                                    Success = false,
                                    Message = kickError
                                };
                                break;
                            }

                            if (kickedNotif != null)
                                kickedNotifications.Add(kickedNotif);
                            if (updateNotif != null)
                                notifications.Add(updateNotif);

                            result = new KickPlayerResponse
                            {
                                Success = true,
                                Message = $"Đã mời {data.PlayerName.Trim()} ra khỏi phòng."
                            };

                            WriteLog($"HostId = {hostIdDangNhap.Value} da kick Player {data.PlayerName.Trim()} khoi RoomId = {data.RoomId}.");
                            break;
                        }
                    case MessageTypes.LeaveRoomRequest:
                        {
                            responseType = MessageTypes.LeaveRoomResponse;

                            RoomUpdateNotification? leftNotification =
                                roomManager.RemovePlayer(clientConn);

                            if (leftNotification != null)
                            {
                                notifications.Add(leftNotification);
                                WriteLog(
                                    $"Player da roi RoomId = {leftNotification.RoomId}"
                                );
                            }

                            result = new LeaveRoomResponse
                            {
                                Success = true,
                                Message = "Da roi phong."
                            };

                            break;
                        }
                    case MessageTypes.GetMyQuizSetsRequest:
                        {

                            if (!hostIdDangNhap.HasValue)
                            {
                                responseType = MessageTypes.Error;

                                result = new AuthResponse
                                {
                                    Success = false,
                                    Message = "Ban chua dang nhap Host."
                                };

                                break;
                            }
                            List<QuizSetSummary> danhSach =
                                quizSetRepository.GetQuizSetsByHost(
                                    hostIdDangNhap.Value
                                );
                            responseType = MessageTypes.GetMyQuizSetsResponse;

                            result = danhSach;

                            WriteLog(
                                $"HostId = {hostIdDangNhap.Value} " +
                                $"da tai {danhSach.Count} bo cau hoi."
                            );

                            break;
                        }
                    case MessageTypes.GetMatchHistoryRequest:
                        {
                            responseType = MessageTypes.GetMatchHistoryResponse;

                            if (!hostIdDangNhap.HasValue)
                            {
                                result = new GetMatchHistoryResponse
                                {
                                    Success = false,
                                    Message = "Bạn chưa đăng nhập Host."
                                };
                                break;
                            }

                            List<MatchHistoryItem> matches =
                                gameResultRepository.GetMatchHistoryByHost(hostIdDangNhap.Value);

                            result = new GetMatchHistoryResponse
                            {
                                Success = true,
                                Message = "Tải lịch sử trận đấu thành công.",
                                Matches = matches
                            };

                            WriteLog($"HostId = {hostIdDangNhap.Value} da tai {matches.Count} tran dau trong lich su.");
                            break;
                        }
                    case MessageTypes.GetMatchResultsRequest:
                        {
                            responseType = MessageTypes.GetMatchResultsResponse;

                            if (!hostIdDangNhap.HasValue)
                            {
                                result = new GetMatchResultsResponse
                                {
                                    Success = false,
                                    Message = "Bạn chưa đăng nhập Host."
                                };
                                break;
                            }

                            GetMatchResultsRequest? data =
                                ProtocolJson.ReadData<GetMatchResultsRequest>(request.Data);

                            if (data == null || data.RoomId <= 0)
                            {
                                result = new GetMatchResultsResponse
                                {
                                    Success = false,
                                    Message = "Mã phòng không hợp lệ."
                                };
                                break;
                            }

                            var match = gameResultRepository.GetMatchResultsForHost(
                                data.RoomId,
                                hostIdDangNhap.Value);

                            if (!match.HasValue)
                            {
                                result = new GetMatchResultsResponse
                                {
                                    Success = false,
                                    Message = "Không tìm thấy trận đấu hoặc bạn không có quyền xem."
                                };
                                break;
                            }

                            result = new GetMatchResultsResponse
                            {
                                Success = true,
                                Message = "Tải bảng xếp hạng thành công.",
                                RoomId = data.RoomId,
                                QuizTitle = match.Value.QuizTitle,
                                Pin = match.Value.Pin,
                                Results = match.Value.Results
                            };

                            WriteLog($"HostId = {hostIdDangNhap.Value} da xem lich su RoomId = {data.RoomId}.");
                            break;
                        }
                    case MessageTypes.GetMyDetailQuestionRequest:
                        {
                            responseType = MessageTypes.GetMyDetailQuestionResponse;

                            if (!hostIdDangNhap.HasValue)
                            {
                                result = new GetMyDetailQuestionResponse
                                {
                                    Success = false,
                                    Message = "Bạn chưa đăng nhập Host."
                                };
                                break;
                            }

                            GetMyDetailQuestionRequest? data = ProtocolJson.ReadData<GetMyDetailQuestionRequest>(request.Data);
                            if (data == null || data.GetQuizID <= 0)
                            {
                                result = new GetMyDetailQuestionResponse
                                {
                                    Message = "Lỗi mã bộ câu hỏi!",
                                    Success = false
                                };
                                break;
                            }
                            List<ChiTietCauHoi> listCauHoi = quizSetRepository.LayChiTietCauHoi(data.GetQuizID);
                            result = new GetMyDetailQuestionResponse()
                            {
                                Message = "Lấy chi tiết câu hỏi thành công ! ",
                                Success = true, 
                                Questions = listCauHoi
                            };
                            WriteLog($"HostId = {hostIdDangNhap} da tai {listCauHoi.Count} cau hoi cho QuizSetId = {data.GetQuizID}");
                            break;
                        }
                    case MessageTypes.CreateQuizSetRequest:
                        {
                            responseType = MessageTypes.CreateQuizSetResponse;


                            CreateQuizSetRequest? data =
                                ProtocolJson.ReadData<CreateQuizSetRequest>(
                                    request.Data
                                );


                            if (!hostIdDangNhap.HasValue)
                            {
                                result = new CreateQuizSetResponse
                                {
                                    Success = false,
                                    Message = "Ban chua dang nhap Host."
                                };

                                break;
                            }


                            if (data == null ||
                                string.IsNullOrWhiteSpace(data.Title))
                            {
                                result = new CreateQuizSetResponse
                                {
                                    Success = false,
                                    Message = "Ten bo cau hoi khong duoc de trong."
                                };

                                break;
                            }

                            string tenBoCauHoi = data.Title.Trim();

                            string? moTa = string.IsNullOrWhiteSpace(data.Description)
                                ? null
                                : data.Description.Trim();

                            if (tenBoCauHoi.Length > 100 ||
                                (moTa != null && moTa.Length > 500))
                            {
                                result = new CreateQuizSetResponse
                                {
                                    Success = false,
                                    Message = "Thong tin vuot qua do dai cho phep."
                                };

                                break;
                            }


                            int quizSetId = quizSetRepository.CreateQuizSet(
                                hostIdDangNhap.Value,
                                tenBoCauHoi,
                                moTa
                            );

                            quizSetRepository.AddChiTietCauHoi(quizSetId, data.CauHoi);


                            result = new CreateQuizSetResponse
                            {
                                Success = true,
                                Message = "Tao bo cau hoi thanh cong.",
                                QuizSetId = quizSetId
                            };

                            WriteLog(
                                $"Tao bo cau hoi thanh cong. " +
                                $"HostId = {hostIdDangNhap}, QuizSetId = {quizSetId}"
                            );

                            break;
                        }

                    case MessageTypes.AddQuestionsRequest:
                        {
                            responseType = MessageTypes.AddQuestionsResponse;

                            AddQuestionsRequest? data = ProtocolJson.ReadData<AddQuestionsRequest>(request.Data);

                            if (data == null || data.QuizSetId <= 0 || data.Questions == null )
                            {
                                result = new AddQuestionsResponse
                                {
                                    Success = false,
                                    Message = "Danh sach cau hoi hoac QuizSetId khong hop le."
                                };
                                break;
                            }
                            quizSetRepository.AddChiTietCauHoi(data.QuizSetId, data.Questions);

                            result = new AddQuestionsResponse
                            {
                                Success = true,
                                Message = "Luu chi tiet cau hoi thanh cong."
                            };

                            WriteLog($"Da luu {data.Questions.Count} cau hoi vao QuizSetId = {data.QuizSetId}");
                            break;
                        }
                

                    case MessageTypes.CreateRoomRequest:
                        {
                            responseType = MessageTypes.CreateRoomResponse;

                            CreateRoomRequest? data =
                                ProtocolJson.ReadData<CreateRoomRequest>(
                                    request.Data
                                );

                            // 1. Host phai dang nhap truoc khi tao phong
                            if (!hostIdDangNhap.HasValue)
                            {
                                result = new CreateRoomResponse
                                {
                                    Success = false,
                                    Message = "Ban chua dang nhap Host."
                                };

                                break;
                            }

                            if (data == null || data.QuizSetId <= 0)
                            {
                                result = new CreateRoomResponse
                                {
                                    Success = false,
                                    Message = "Ma bo cau hoi khong hop le."
                                };

                                break;
                            }

                            // 2. Bo cau hoi phai thuoc quyen so huu cua Host nay
                            if (!gameRoomRepository.QuizSetBelongsToHost(
                                    data.QuizSetId,
                                    hostIdDangNhap.Value))
                            {
                                result = new CreateRoomResponse
                                {
                                    Success = false,
                                    Message = "Bo cau hoi khong ton tai hoac khong thuoc quyen so huu cua ban."
                                };

                                WriteLog(
                                    $"Tu choi tao phong. HostId = {hostIdDangNhap}, " +
                                    $"QuizSetId = {data.QuizSetId} khong thuoc Host nay."
                                );

                                break;
                            }
                            int? roomId = null;
                            string pin = "";

                            for (int lanThu = 1; lanThu <= 10 && !roomId.HasValue; lanThu++)
                            {
                                pin = TaoMaPin();

                                if (gameRoomRepository.PinExists(pin))
                                    continue;

                                try
                                {
                                    roomId = gameRoomRepository.CreateRoom(
                                        data.QuizSetId,
                                        pin
                                    );
                                }
                                catch (Microsoft.Data.SqlClient.SqlException sqlEx)
                                    when (sqlEx.Number == 2627 || sqlEx.Number == 2601)
                                {
                                }
                            }

                            if (!roomId.HasValue)
                            {
                                result = new CreateRoomResponse
                                {
                                    Success = false,
                                    Message = "Khong the tao ma PIN, vui long thu lai."
                                };

                                break;
                            }

                            roomManager.RegisterHostRoom(roomId.Value, clientConn);

                            int questionCount = quizSetRepository.GetQuestionCount(data.QuizSetId);

                            // 4. Tra ket qua ve Client
                            result = new CreateRoomResponse
                            {
                                Success = true,
                                Message = "Tao phong thanh cong.",
                                RoomId = roomId.Value,
                                Pin = pin,
                                QuestionCount = questionCount
                            };

                            WriteLog(
                                $"Tao phong thanh cong. HostId = {hostIdDangNhap}, " +
                                $"QuizSetId = {data.QuizSetId}, RoomId = {roomId}, PIN = {pin}"
                            );

                            break;
                        }

                    case "REGISTER_REQUEST":
                        {
                            RegisterRequest? data =
                                ProtocolJson.ReadData<RegisterRequest>(
                                    request.Data
                                );

                            responseType = "REGISTER_RESPONSE";

                            result = data == null
                                ? new AuthResponse
                                {
                                    Success = false,
                                    Message = "Du lieu dang ky khong hop le."
                                }
                                : authService.Register(data);

                            break;
                        }

                    case "LOGIN_REQUEST":
                        {
                            LoginRequest? data =
                                ProtocolJson.ReadData<LoginRequest>(
                                    request.Data
                                );


                            hostIdDangNhap = null;


                            responseType = "LOGIN_RESPONSE";


                            AuthResponse authResult = data == null
                                ? new AuthResponse
                                {
                                    Success = false,
                                    Message = "Du lieu dang nhap khong hop le."
                                }
                                : authService.Login(data);


                            result = authResult;


                            if (authResult.Success && authResult.HostId.HasValue)
                            {
                                hostIdDangNhap = authResult.HostId.Value;

                                WriteLog(
                                    $"Host dang nhap thanh cong. HostId = {hostIdDangNhap}"
                                );
                            }

                            break;
                        }

                    default:
                        {
                            responseType = "ERROR";

                            result = new AuthResponse
                            {
                                Success = false,
                                Message = "Yeu cau khong hop le."
                            };

                            break;
                        }
                }
            }
            catch (Exception ex)
            {

                
                WriteLog("Loi nghiep vu: " + ex.ToString());

                if (request.Type == MessageTypes.CreateQuizSetRequest)
                {
                    responseType = MessageTypes.CreateQuizSetResponse;

                    result = new CreateQuizSetResponse
                    {
                        Success = false,
                        Message = "Server khong the tao bo cau hoi."
                    };
                }
                else if (request.Type == MessageTypes.StartGameRequest)
                {
                    responseType = MessageTypes.StartGameResponse;

                    result = new StartGameResponse
                    {
                        Success = false,
                        Message = "Server khong the bat dau tro choi."
                    };
                }
                else if (request.Type == MessageTypes.SubmitAnswerRequest)
                {
                    responseType = MessageTypes.SubmitAnswerResponse;

                    result = new SubmitAnswerResponse
                    {
                        Success = false,
                        Message = "Server khong the xu ly dap an."
                    };
                }
                else if (request.Type == MessageTypes.GetMyQuizSetsRequest)
                {
                    responseType = MessageTypes.Error;

                    result = new AuthResponse
                    {
                        Success = false,
                        Message = "Server khong the lay danh sach bo cau hoi."
                    };
                }

                else if (request.Type == MessageTypes.AddQuestionsRequest)
                {
                    result = new AddQuestionsResponse
                    {
                        Success = false,
                        Message = "Server khong the tao bo chi tiet cau hoi ! "
                    };
                }
                else if (request.Type == MessageTypes.CreateRoomRequest)
                {
                    responseType = MessageTypes.CreateRoomResponse;

                    result = new CreateRoomResponse
                    {
                        Success = false,
                        Message = "Server khong the tao phong."
                    };
                }
                else if (request.Type == MessageTypes.JoinRoomRequest)
                {
                    responseType = MessageTypes.JoinRoomResponse;

                    result = new JoinRoomResponse
                    {
                        Success = false,
                        Message = "Server khong the xu ly yeu cau tham gia phong."
                    };
                }
                else if (request.Type == MessageTypes.ToggleLockRoomRequest)
                {
                    responseType = MessageTypes.ToggleLockRoomResponse;

                    result = new ToggleLockRoomResponse
                    {
                        Success = false,
                        Message = "Server khong the thay doi trang thai khoa phong."
                    };
                }
                else if (request.Type == MessageTypes.KickPlayerRequest)
                {
                    responseType = MessageTypes.KickPlayerResponse;

                    result = new KickPlayerResponse
                    {
                        Success = false,
                        Message = "Server khong the kick nguoi choi."
                    };
                }
                else
                {
                    responseType = request.Type switch
                    {
                        MessageTypes.RegisterRequest =>
                            MessageTypes.RegisterResponse,

                        MessageTypes.LoginRequest =>
                            MessageTypes.LoginResponse,

                        _ => MessageTypes.Error
                    };

                    result = new AuthResponse
                    {
                        Success = false,
                        Message = "Server khong the xu ly yeu cau."
                    };
                }
            }

            return new NetworkMessage
            {
                Type = responseType,
                RequestId = request.RequestId,
                Data = ProtocolJson.ToElement(result)
            };
        }
        private async Task SendGameStartedNotificationsAsync(IEnumerable<GameStartedNotification> notifications)
        {
            foreach (GameStartedNotification item in notifications)
            {
                NetworkMessage message = new NetworkMessage
                {
                    Type = MessageTypes.GameStarted,

                    Data = ProtocolJson.ToElement(
                        new GameStartedMessage
                        {
                            RoomId = item.RoomId,
                            EnableMysteryBox = item.EnableMysteryBox
                        })
                };

                foreach (ClientConnection player in item.PlayerConnections)
                {
                    try
                    {
                        await player.SendMessageAsync(message);
                    }
                    catch (Exception ex)
                    {
                        WriteLog(
                            $"Khong gui duoc thong bao bat dau: {ex.Message}");
                    }
                }
            }
        }

        private async Task SendQuestionNotificationsAsync(
            IEnumerable<QuestionBroadcastNotification> notifications)
        {
            foreach (QuestionBroadcastNotification item in notifications)
            {
                foreach (ClientConnection player in item.PlayerConnections)
                {
                    try
                    {
                        QuestionMessage personalized =
                            roomManager.BuildQuestionForPlayer(item.RoomId, item.Question, player);

                        NetworkMessage message = new NetworkMessage
                        {
                            Type = MessageTypes.QuestionData,
                            Data = ProtocolJson.ToElement(personalized)
                        };

                        await player.SendMessageAsync(message);
                    }
                    catch (Exception ex)
                    {
                        WriteLog(
                            $"Khong gui duoc cau hoi RoomId = {item.RoomId}: {ex.Message}");
                    }
                }
            }
        }

        private async Task SendMysteryBoxRoundNotificationAsync(
            MysteryBoxRoundNotification item)
        {
            NetworkMessage message = new NetworkMessage
            {
                Type = MessageTypes.MysteryBoxRound,
                Data = ProtocolJson.ToElement(item.Message)
            };

            foreach (ClientConnection player in item.PlayerConnections)
            {
                try
                {
                    await player.SendMessageAsync(message);
                }
                catch (Exception ex)
                {
                    WriteLog($"Khong gui duoc vong hop qua RoomId = {item.RoomId}: {ex.Message}");
                }
            }
        }

        private async Task SendRoomUpdateNotificationsAsync(
            IEnumerable<RoomUpdateNotification> notifications)
        {
            foreach (RoomUpdateNotification item in notifications)
            {
                try
                {
                    NetworkMessage pushMessage = new NetworkMessage
                    {
                        Type = MessageTypes.RoomPlayersUpdated,
                        Data = ProtocolJson.ToElement(new RoomPlayersUpdatedMessage
                        {
                            RoomId = item.RoomId,
                            Players = item.Players
                        })
                    };

                    foreach (ClientConnection target in item.TargetConnections)
                    {
                        try
                        {
                            await target.SendMessageAsync(pushMessage);
                        }
                        catch (Exception ex)
                        {
                            WriteLog($"Khong gui duoc cap nhat phong {item.RoomId}: {ex.Message}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    WriteLog($"Khong gui duoc cap nhat phong {item.RoomId} cho Host: {ex.Message}");
                }
            }
        }

        // Sinh ma PIN ngau nhien gom 6 chu so (100000 - 999999)
        private static string TaoMaPin()
        {
            int so = System.Security.Cryptography.RandomNumberGenerator.GetInt32(100000, 1000000);

            return so.ToString();
        }

        private void WriteLog(string message)
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => WriteLog(message)));
                return;
            }

            txtlog.AppendText(
                "[" + DateTime.Now.ToString("HH:mm:ss") + "] " +
                message + Environment.NewLine
            );
        }
        private async Task RunQuestionSequenceAsync(int roomId)
        {
            try
            {
                while (!isClosing)
                {
                    QuestionMessage? currentQuestion =roomManager.GetCurrentQuestion(roomId);

                    if (currentQuestion == null)
                        break;
                    await Task.Delay(
                        currentQuestion.TimeLimitSeconds * 1000);

                    if (isClosing)
                        break;

                    if (roomManager.TryStartMysteryBoxRoundAfterCurrentQuestion(
                            roomId,
                            10,
                            out MysteryBoxRoundNotification? mysteryNotif) &&
                        mysteryNotif != null)
                    {
                        await SendMysteryBoxRoundNotificationAsync(mysteryNotif);

                        LeaderboardUpdateNotification? mysteryLb =
                            roomManager.GetHostLeaderboardUpdate(roomId);
                        if (mysteryLb != null)
                            await SendLeaderboardNotificationsAsync(new[] { mysteryLb });

                        WriteLog(
                            $"RoomId = {roomId}: Bat dau vong Hop qua bi an #{mysteryNotif.Message.RoundNumber} " +
                            $"({mysteryNotif.Message.DurationSeconds}s) truoc cau {mysteryNotif.Message.NextQuestionIndex}.");

                        await Task.Delay(mysteryNotif.Message.DurationSeconds * 1000);

                        if (isClosing)
                            break;
                    }

                    QuestionMessage? nextQuestion = roomManager.MoveToNextQuestion(roomId);
                    if (nextQuestion == null)
                    {
                        gameRoomRepository.FinishRoom(roomId);

                        if (roomManager.TryFinalizeRoomResults(
                                roomId,
                                out List<PlayerResult> results,
                                out List<ClientConnection> targetConnections))
                        {
                            try
                            {
                                bool daLuu = gameResultRepository.SaveGameResults(roomId, results);
                                if (daLuu)
                                    WriteLog($"Da luu {results.Count} ket qua RoomId = {roomId} vao SQL Server.");
                            }
                            catch (Exception sqlEx)
                            {
                                WriteLog($"Loi luu ket qua RoomId = {roomId}: {sqlEx.Message}");
                            }

                            List<ClientConnection> players = roomManager.GetPlayerConnections(roomId);
                            await SendGameFinishedNotificationAsync(roomId, players);
                            await SendGameResultsNotificationAsync(roomId, results, targetConnections);

                            WriteLog(
                                $"RoomId = {roomId} da hoan thanh tat ca cau hoi va gui bang xep hang ({results.Count} nguoi choi).");
                        }
                        return;
                    }
                    List<ClientConnection> playerConnections =
                        roomManager.GetPlayerConnections(roomId);
                    var notification = new QuestionBroadcastNotification(
                        roomId,
                        nextQuestion,
                        playerConnections);

                    await SendQuestionNotificationsAsync(
                        new[] { notification });

                    LeaderboardUpdateNotification? lbUpdate =
                        roomManager.GetHostLeaderboardUpdate(roomId);
                    if (lbUpdate != null)
                        await SendLeaderboardNotificationsAsync(new[] { lbUpdate });

                    WriteLog(
                        $"RoomId = {roomId}: Da phat cau " +
                        $"{nextQuestion.QuestionIndex}/{nextQuestion.TotalQuestions}");
                }
            }
            catch (Exception ex)
            {
                WriteLog(
                    $"Loi chuyen cau hoi RoomId = {roomId}: {ex.Message}");
            }
        }
        private async Task SendGameFinishedNotificationAsync(int roomId,IEnumerable<ClientConnection> players)
        {
            NetworkMessage message = new NetworkMessage
            {
                Type = MessageTypes.GameFinished,

                Data = ProtocolJson.ToElement(
                    new GameFinishedMessage
                    {
                        RoomId = roomId
                    })
            };

            foreach (ClientConnection player in players)
            {
                try
                {
                    await player.SendMessageAsync(message);
                }
                catch (Exception ex)
                {
                    WriteLog(
                        $"Khong gui duoc thong bao ket thuc: {ex.Message}");
                }
            }
        }

        private async Task SendGameResultsNotificationAsync(
            int roomId,
            List<PlayerResult> results,
            IEnumerable<ClientConnection> targets)
        {
            NetworkMessage message = new NetworkMessage
            {
                Type = MessageTypes.GameResults,
                Data = ProtocolJson.ToElement(
                    new GameResultsMessage
                    {
                        RoomId = roomId,
                        Results = results
                    })
            };

            foreach (ClientConnection target in targets)
            {
                try
                {
                    await target.SendMessageAsync(message);
                }
                catch (Exception ex)
                {
                    WriteLog(
                        $"Khong gui duoc bang xep hang RoomId = {roomId}: {ex.Message}");
                }
            }
        }

        private async Task SendKickedNotificationsAsync(
            IEnumerable<KickedPlayerNotification> notifications)
        {
            foreach (KickedPlayerNotification item in notifications)
            {
                NetworkMessage message = new NetworkMessage
                {
                    Type = MessageTypes.KickedFromRoom,
                    Data = ProtocolJson.ToElement(
                        new KickedFromRoomMessage
                        {
                            RoomId = item.RoomId,
                            Reason = item.Reason
                        })
                };

                try
                {
                    await item.TargetConnection.SendMessageAsync(message);
                }
                catch (Exception ex)
                {
                    WriteLog($"Khong gui duoc thong bao kick RoomId = {item.RoomId}: {ex.Message}");
                }
            }
        }

        private async Task SendLeaderboardNotificationsAsync(
            IEnumerable<LeaderboardUpdateNotification> notifications)
        {
            foreach (LeaderboardUpdateNotification item in notifications)
            {
                NetworkMessage message = new NetworkMessage
                {
                    Type = MessageTypes.LeaderboardUpdated,
                    Data = ProtocolJson.ToElement(
                        new GameResultsMessage
                        {
                            RoomId = item.RoomId,
                            Results = item.Results,
                            QuestionIndex = item.QuestionIndex,
                            TotalQuestions = item.TotalQuestions,
                            CurrentQuestionText = item.CurrentQuestionText,
                            TimeLimitSeconds = item.TimeLimitSeconds,
                            RemainingSeconds = item.RemainingSeconds,
                            AnsweredCount = item.AnsweredCount,
                            TotalPlayers = item.TotalPlayers,
                            IsMysteryBoxRound = item.IsMysteryBoxRound,
                            MysteryRoundNumber = item.MysteryRoundNumber
                        })
                };

                try
                {
                    await item.HostConnection.SendMessageAsync(message);
                }
                catch (Exception ex)
                {
                    WriteLog(
                        $"Khong gui duoc cap nhat bang diem RoomId = {item.RoomId}: {ex.Message}");
                }
            }
        }
        private void btnTestDatabase_Click(object sender, EventArgs e)
        {
            try
            {
                using var connection =
                    DatabaseConnection.GetConnection();

                connection.Open();

                MessageBox.Show(
                    "Ket noi SQL Server thanh cong!\n" +
                    "Server: " + connection.DataSource + "\n" +
                    "Database: " + connection.Database,
                    "Thong bao",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ket noi that bai!\n" + ex.Message,
                    "Loi SQL",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            isClosing = true;
            server?.Stop();

            base.OnFormClosing(e);
        }

        private void Frmserver_Load(object sender, EventArgs e)
        {

        }
    }
}
