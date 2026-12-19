using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using QUIZLIVE.shared.Messages;

namespace QUIZLIVE.server.Services
{
    public sealed class ClientConnection
    {
        private readonly StreamWriter _writer;
        private readonly SemaphoreSlim _sendLock = new(1, 1);

        public ClientConnection(StreamWriter writer)
        {
            _writer = writer;
        }

        public async Task SendMessageAsync(NetworkMessage message)
        {
            string json = ProtocolJson.Serialize(message);

            await _sendLock.WaitAsync();
            try
            {
                await _writer.WriteLineAsync(json);
            }
            finally
            {
                _sendLock.Release();
            }
        }
    }

    public sealed record RoomUpdateNotification(
        int RoomId,
        List<ClientConnection> TargetConnections,
        List<string> Players
    );

    public class RoomManager
    {
        private sealed class PlayerSession
        {
            public required ClientConnection Connection { get; init; }
            public required string PlayerName { get; set; }
            public int TotalScore { get; set; }
            public HashSet<int> AnsweredQuestionIds { get; } = new();
            public HashSet<int> UsedPowerUpQuestionIds { get; } = new();
            public int? DoublePointsQuestionId { get; set; }
        }

        private sealed class RoomSession
        {
            public int RoomId { get; init; }
            public ClientConnection? HostConnection { get; set; }
            public List<PlayerSession> Players { get; } = new();
            public List<QuestionMessage> Questions { get; set; } = new();
            public Dictionary<int, string> CorrectOptions { get; set; } = new();

            public int CurrentQuestionIndex { get; set; } = -1;
            public DateTime CurrentQuestionStartedUtc { get; set; }
            public bool EnableMysteryBox { get; set; }
            public bool IsLocked { get; set; }
            public bool IsFinished { get; set; }
            public bool ResultsFinalized { get; set; }
        }

        private readonly object _lock = new();
        private readonly Dictionary<int, RoomSession> _rooms = new();
        private readonly Dictionary<ClientConnection, int> _playerRoomMap = new();
        private readonly Dictionary<ClientConnection, int> _hostRoomMap = new();

        public bool IsRoomLocked(int roomId)
        {
            lock (_lock)
            {
                return _rooms.TryGetValue(roomId, out var room) && room.IsLocked;
            }
        }

        public bool TrySetRoomLocked(
            int roomId,
            ClientConnection hostConnection,
            bool isLocked,
            out string errorMessage)
        {
            errorMessage = "";

            lock (_lock)
            {
                if (!_hostRoomMap.TryGetValue(hostConnection, out int roomDangQuanLy) ||
                    roomDangQuanLy != roomId ||
                    !_rooms.TryGetValue(roomId, out var room) ||
                    !ReferenceEquals(room.HostConnection, hostConnection))
                {
                    errorMessage = "Bạn không có quyền quản lý phòng này.";
                    return false;
                }

                if (room.CurrentQuestionIndex >= 0 || room.IsFinished)
                {
                    errorMessage = "Trận đấu đã bắt đầu, không thể thay đổi trạng thái khóa phòng.";
                    return false;
                }

                room.IsLocked = isLocked;
                return true;
            }
        }

        public bool TryKickPlayer(
            int roomId,
            ClientConnection hostConnection,
            string playerName,
            out KickedPlayerNotification? kickedNotification,
            out RoomUpdateNotification? roomUpdate,
            out string errorMessage)
        {
            kickedNotification = null;
            roomUpdate = null;
            errorMessage = "";

            string cleanName = playerName.Trim();
            if (string.IsNullOrWhiteSpace(cleanName))
            {
                errorMessage = "Tên người chơi không hợp lệ.";
                return false;
            }

            lock (_lock)
            {
                if (!_hostRoomMap.TryGetValue(hostConnection, out int roomDangQuanLy) ||
                    roomDangQuanLy != roomId ||
                    !_rooms.TryGetValue(roomId, out var room) ||
                    !ReferenceEquals(room.HostConnection, hostConnection))
                {
                    errorMessage = "Bạn không có quyền quản lý phòng này.";
                    return false;
                }

                if (room.CurrentQuestionIndex >= 0 || room.IsFinished)
                {
                    errorMessage = "Chỉ có thể mời người chơi ra khỏi phòng khi đang ở sảnh chờ.";
                    return false;
                }

                PlayerSession? player = room.Players.FirstOrDefault(
                    p => string.Equals(p.PlayerName, cleanName, StringComparison.OrdinalIgnoreCase));

                if (player == null)
                {
                    errorMessage = "Không tìm thấy người chơi trong phòng.";
                    return false;
                }

                room.Players.Remove(player);
                _playerRoomMap.Remove(player.Connection);

                kickedNotification = new KickedPlayerNotification(
                    roomId,
                    player.Connection,
                    "Bạn đã bị Host mời khỏi phòng.");

                var targets = BuildTargetConnections(room);
                if (targets.Count > 0)
                {
                    roomUpdate = new RoomUpdateNotification(
                        roomId,
                        targets,
                        room.Players.Select(p => p.PlayerName).ToList());
                }

                return true;
            }
        }

        public void RegisterHostRoom(int roomId, ClientConnection hostConnection)
        {
            lock (_lock)
            {
                if (_hostRoomMap.TryGetValue(hostConnection, out int oldRoomId) &&
                    oldRoomId != roomId &&
                    _rooms.TryGetValue(oldRoomId, out var oldRoom) &&
                    ReferenceEquals(oldRoom.HostConnection, hostConnection))
                {
                    oldRoom.HostConnection = null;
                }

                RoomSession room = GetOrCreateRoom(roomId);
                room.HostConnection = hostConnection;
                _hostRoomMap[hostConnection] = roomId;
            }
        }

        public List<RoomUpdateNotification> AddPlayerToRoom(
            int roomId,
            string playerName,
            ClientConnection playerConnection)
        {
            List<RoomUpdateNotification> notifications = new();
            string cleanName = playerName.Trim();

            lock (_lock)
            {
                if (_playerRoomMap.TryGetValue(playerConnection, out int oldRoomId) &&
                    oldRoomId != roomId)
                {
                    var leftNotification = RemovePlayerInternal(playerConnection);
                    if (leftNotification != null)
                        notifications.Add(leftNotification);
                }

                RoomSession room = GetOrCreateRoom(roomId);

                PlayerSession? existing = room.Players.FirstOrDefault(
                    p => ReferenceEquals(p.Connection, playerConnection));

                if (existing != null)
                {
                    existing.PlayerName = cleanName;
                }
                else
                {
                    room.Players.Add(new PlayerSession
                    {
                        Connection = playerConnection,
                        PlayerName = cleanName
                    });
                }

                _playerRoomMap[playerConnection] = roomId;

                var targets = BuildTargetConnections(room);
                if (targets.Count > 0)
                {
                    notifications.Add(new RoomUpdateNotification(
                        roomId,
                        targets,
                        room.Players.Select(p => p.PlayerName).ToList()
                    ));
                }
            }

            return notifications;
        }

        public RoomUpdateNotification? RemovePlayer(ClientConnection connection)
        {
            lock (_lock)
            {
                return RemovePlayerInternal(connection);
            }
        }

        public RoomUpdateNotification? HandleDisconnect(ClientConnection connection)
        {
            lock (_lock)
            {
                if (_hostRoomMap.Remove(connection, out int hostedRoomId) &&
                    _rooms.TryGetValue(hostedRoomId, out var hostedRoom) &&
                    ReferenceEquals(hostedRoom.HostConnection, connection))
                {
                    hostedRoom.HostConnection = null;
                }

                return RemovePlayerInternal(connection);
            }
        }

        private RoomUpdateNotification? RemovePlayerInternal(ClientConnection connection)
        {
            if (!_playerRoomMap.Remove(connection, out int roomId))
                return null;

            if (!_rooms.TryGetValue(roomId, out var room))
                return null;

            room.Players.RemoveAll(p => ReferenceEquals(p.Connection, connection));

            var targets = BuildTargetConnections(room);
            if (targets.Count > 0)
            {
                return new RoomUpdateNotification(
                    roomId,
                    targets,
                    room.Players.Select(p => p.PlayerName).ToList()
                );
            }

            return null;
        }

        public List<string> GetPlayersSnapshot(int roomId)
        {
            lock (_lock)
            {
                if (_rooms.TryGetValue(roomId, out var room))
                    return room.Players.Select(p => p.PlayerName).ToList();

                return new List<string>();
            }
        }

        private static List<ClientConnection> BuildTargetConnections(RoomSession room)
        {
            List<ClientConnection> targets = new();
            if (room.HostConnection != null)
                targets.Add(room.HostConnection);

            foreach (var player in room.Players)
                targets.Add(player.Connection);

            return targets;
        }

        private RoomSession GetOrCreateRoom(int roomId)
        {
            if (!_rooms.TryGetValue(roomId, out var room))
            {
                room = new RoomSession { RoomId = roomId };
                _rooms[roomId] = room;
            }

            return room;
        }
        public bool TryGetPlayersForHostRoom(
            int roomId,
            ClientConnection hostConnection,
            out List<ClientConnection> playerConnections)
        {
            playerConnections = new List<ClientConnection>();

            lock (_lock)
            {
                if (!_hostRoomMap.TryGetValue(
                        hostConnection, out int roomDangQuanLy)
                    || roomDangQuanLy != roomId)
                {
                    return false;
                }
                if (!_rooms.TryGetValue(roomId, out var room))
                    return false;

                if (!ReferenceEquals(room.HostConnection, hostConnection))
                    return false;
                playerConnections = room.Players
                    .Select(p => p.Connection)
                    .ToList();

                return true;
            }
        }

        public QuestionMessage? InitializeRoomQuestions(
    int roomId,
    List<QuestionMessage> questions,
    Dictionary<int, string> correctOptions,
    bool enableMysteryBox = false)
        {
            lock (_lock)
            {
                RoomSession room = GetOrCreateRoom(roomId);

                room.Questions = new List<QuestionMessage>(questions);
                foreach (QuestionMessage q in room.Questions)
                    q.EnableMysteryBox = enableMysteryBox;

                room.CorrectOptions = new Dictionary<int, string>(correctOptions);
                room.EnableMysteryBox = enableMysteryBox;

                room.CurrentQuestionIndex = room.Questions.Count > 0 ? 0 : -1;

                room.CurrentQuestionStartedUtc = DateTime.UtcNow;

                room.IsFinished = false;
                room.ResultsFinalized = false;
                foreach (PlayerSession player in room.Players)
                {
                    player.TotalScore = 0;
                    player.AnsweredQuestionIds.Clear();
                    player.UsedPowerUpQuestionIds.Clear();
                    player.DoublePointsQuestionId = null;
                }

                return room.CurrentQuestionIndex >= 0
                    ? room.Questions[room.CurrentQuestionIndex]
                    : null;
            }
        }

        public PowerUpEvaluation UsePlayerPowerUp(
            int roomId,
            int questionId,
            string powerUpType,
            ClientConnection playerConnection)
        {
            string cleanType = (powerUpType ?? "").Trim().ToUpperInvariant();

            lock (_lock)
            {
                if (!_playerRoomMap.TryGetValue(playerConnection, out int roomDangThamGia) ||
                    roomDangThamGia != roomId)
                {
                    return new PowerUpEvaluation(
                        false, cleanType, "Bạn không thuộc phòng này.", new List<string>(), 0, 0);
                }

                if (!_rooms.TryGetValue(roomId, out var room) || room.IsFinished)
                {
                    return new PowerUpEvaluation(
                        false, cleanType, "Phòng đã kết thúc.", new List<string>(), 0, 0);
                }

                if (!room.EnableMysteryBox)
                {
                    return new PowerUpEvaluation(
                        false, cleanType, "Host chưa bật chức năng Hộp quà bí ẩn cho phòng này.", new List<string>(), 0, 0);
                }

                if (room.CurrentQuestionIndex < 0 || room.CurrentQuestionIndex >= room.Questions.Count)
                {
                    return new PowerUpEvaluation(
                        false, cleanType, "Không tìm thấy câu hỏi hiện tại.", new List<string>(), 0, 0);
                }

                QuestionMessage currentQuestion = room.Questions[room.CurrentQuestionIndex];
                if (currentQuestion.QuestionId != questionId)
                {
                    return new PowerUpEvaluation(
                        false, cleanType, "Câu hỏi đã thay đổi.", new List<string>(), 0, 0);
                }

                PlayerSession? player = room.Players.FirstOrDefault(
                    p => ReferenceEquals(p.Connection, playerConnection));

                if (player == null)
                {
                    return new PowerUpEvaluation(
                        false, cleanType, "Không tìm thấy người chơi.", new List<string>(), 0, 0);
                }

                if (player.AnsweredQuestionIds.Contains(questionId))
                {
                    return new PowerUpEvaluation(
                        false, cleanType, "Bạn đã trả lời câu hỏi này rồi.", new List<string>(), 0, player.TotalScore);
                }

                int timeLimit = currentQuestion.TimeLimitSeconds;
                double elapsedSeconds = (DateTime.UtcNow - room.CurrentQuestionStartedUtc).TotalSeconds;
                if (timeLimit <= 0 || elapsedSeconds >= timeLimit)
                {
                    return new PowerUpEvaluation(
                        false, cleanType, "Đã hết thời gian sử dụng hộp quà.", new List<string>(), 0, player.TotalScore);
                }

                if (cleanType != PowerUpTypes.FiftyFifty &&
                    cleanType != PowerUpTypes.DoublePoints &&
                    cleanType != PowerUpTypes.RandomBonus &&
                    cleanType != PowerUpTypes.RandomPenalty)
                {
                    return new PowerUpEvaluation(
                        false, cleanType, "Loại hộp quà không hợp lệ.", new List<string>(), 0, player.TotalScore);
                }

                if (player.UsedPowerUpQuestionIds.Contains(questionId))
                {
                    return new PowerUpEvaluation(
                        false, cleanType, "Bạn đã mở hộp quà ở câu hỏi này rồi.", new List<string>(), 0, player.TotalScore);
                }

                switch (cleanType)
                {
                    case PowerUpTypes.FiftyFifty:
                        {
                            if (!room.CorrectOptions.TryGetValue(questionId, out string? correctOption))
                            {
                                return new PowerUpEvaluation(
                                    false, cleanType, "Không tìm thấy đáp án đúng.", new List<string>(), 0, player.TotalScore);
                            }

                            List<string> wrongOptions = new[] { "A", "B", "C", "D" }
                                .Where(opt => !string.Equals(opt, correctOption, StringComparison.OrdinalIgnoreCase))
                                .OrderBy(_ => Random.Shared.Next())
                                .Take(2)
                                .ToList();

                            player.UsedPowerUpQuestionIds.Add(questionId);
                            return new PowerUpEvaluation(
                                true,
                                cleanType,
                                "50:50! Đã loại bỏ 2 đáp án sai.",
                                wrongOptions,
                                0,
                                player.TotalScore);
                        }

                    case PowerUpTypes.DoublePoints:
                        {
                            player.UsedPowerUpQuestionIds.Add(questionId);
                            player.DoublePointsQuestionId = questionId;
                            return new PowerUpEvaluation(
                                true,
                                cleanType,
                                "x2 Điểm! Trả lời đúng câu này sẽ được nhân đôi điểm.",
                                new List<string>(),
                                0,
                                player.TotalScore);
                        }

                    case PowerUpTypes.RandomBonus:
                        {
                            player.UsedPowerUpQuestionIds.Add(questionId);
                            int bonus = Random.Shared.Next(2, 11) * 50;
                            player.TotalScore += bonus;
                            return new PowerUpEvaluation(
                                true,
                                cleanType,
                                $"May mắn! Cộng +{bonus:N0} điểm vào tổng điểm.",
                                new List<string>(),
                                bonus,
                                player.TotalScore);
                        }

                    case PowerUpTypes.RandomPenalty:
                        {
                            player.UsedPowerUpQuestionIds.Add(questionId);
                            int penalty = Random.Shared.Next(2, 7) * 50;
                            int newScore = Math.Max(0, player.TotalScore - penalty);
                            int actualDelta = newScore - player.TotalScore;
                            player.TotalScore = newScore;

                            string msg = actualDelta < 0
                                ? $"Xui rồi! Bị trừ {Math.Abs(actualDelta):N0} điểm."
                                : $"Ô trừ điểm (-{penalty:N0}đ), điểm hiện tại là 0 nên không bị âm.";

                            return new PowerUpEvaluation(
                                true,
                                cleanType,
                                msg,
                                new List<string>(),
                                actualDelta,
                                player.TotalScore);
                        }

                    default:
                        return new PowerUpEvaluation(
                            false, cleanType, "Loại hộp quà không hợp lệ.", new List<string>(), 0, player.TotalScore);
                }
            }
        }

        public QuestionMessage? GetCurrentQuestion(int roomId)
        {
            lock (_lock)
            {
                if (_rooms.TryGetValue(roomId, out var room) &&
                    room.CurrentQuestionIndex >= 0 &&
                    room.CurrentQuestionIndex < room.Questions.Count)
                {
                    return room.Questions[room.CurrentQuestionIndex];
                }

                return null;
            }
        }

        public QuestionMessage? MoveToNextQuestion(int roomId)
        {
            lock (_lock)
            {
                if (!_rooms.TryGetValue(roomId, out var room))
                    return null;

                if (room.IsFinished)
                    return null;
                int nextIndex = room.CurrentQuestionIndex + 1;

                if (nextIndex >= room.Questions.Count)
                    return null;

                room.CurrentQuestionIndex = nextIndex;
                room.CurrentQuestionStartedUtc = DateTime.UtcNow;

                return room.Questions[nextIndex];
            }
        }
        public AnswerEvaluation SubmitPlayerAnswer(
    int roomId,
    int questionId,
    string selectedOption,
    ClientConnection playerConnection)
        {
            lock (_lock)
            {
                // Kiểm tra Player có thuộc phòng này không
                if (!_playerRoomMap.TryGetValue(
                        playerConnection, out int roomDangThamGia)
                    || roomDangThamGia != roomId)
                {
                    return new AnswerEvaluation(
                        false, false, 0, 0, "Bạn không thuộc phòng này.");
                }

                if (!_rooms.TryGetValue(roomId, out var room) || room.IsFinished)
                {
                    return new AnswerEvaluation(
                        false, false, 0, 0, "Phòng đã kết thúc.");
                }

                if (room.CurrentQuestionIndex < 0 ||
                    room.CurrentQuestionIndex >= room.Questions.Count)
                {
                    return new AnswerEvaluation(
                        false, false, 0, 0, "Không tìm thấy câu hỏi hiện tại.");
                }

                QuestionMessage currentQuestion =
                    room.Questions[room.CurrentQuestionIndex];

                // Chỉ chấp nhận đáp án của câu hỏi đang được phát
                if (currentQuestion.QuestionId != questionId)
                {
                    return new AnswerEvaluation(
                        false, false, 0, 0, "Câu hỏi đã thay đổi.");
                }

                PlayerSession? player = room.Players.FirstOrDefault(
                    p => ReferenceEquals(p.Connection, playerConnection));

                if (player == null)
                {
                    return new AnswerEvaluation(
                        false, false, 0, 0, "Không tìm thấy người chơi.");
                }
                if (player.AnsweredQuestionIds.Contains(questionId))
                {
                    return new AnswerEvaluation(
                        false, false, 0, player.TotalScore,
                        "Bạn đã trả lời câu hỏi này rồi.");
                }

                selectedOption = selectedOption.Trim().ToUpperInvariant();

                if (selectedOption != "A" &&
                    selectedOption != "B" &&
                    selectedOption != "C" &&
                    selectedOption != "D")
                {
                    return new AnswerEvaluation(
                        false, false, 0, player.TotalScore,
                        "Đáp án không hợp lệ.");
                }

                int timeLimit = currentQuestion.TimeLimitSeconds;

                double elapsedSeconds =
                    (DateTime.UtcNow - room.CurrentQuestionStartedUtc).TotalSeconds;
                if (timeLimit <= 0 || elapsedSeconds >= timeLimit)
                {
                    return new AnswerEvaluation(
                        false, false, 0, player.TotalScore,
                        "Đã hết thời gian trả lời.");
                }

                if (!room.CorrectOptions.TryGetValue(
                        questionId, out string? correctOption))
                {
                    return new AnswerEvaluation(
                        false, false, 0, player.TotalScore,
                        "Không tìm thấy đáp án đúng.");
                }

                player.AnsweredQuestionIds.Add(questionId);

                bool isCorrect = selectedOption == correctOption;

                int points = 0;
                bool doubleApplied = false;

                if (isCorrect)
                {
                    double tiLeThoiGian =
                        Math.Clamp(elapsedSeconds / timeLimit, 0.0, 1.0);

                    points = 500 + (int)Math.Round(
                        500 * (1 - tiLeThoiGian),
                        MidpointRounding.AwayFromZero);
                }

                if (player.DoublePointsQuestionId == questionId)
                {
                    player.DoublePointsQuestionId = null;
                    if (isCorrect)
                    {
                        points *= 2;
                        doubleApplied = true;
                    }
                }

                player.TotalScore += points;

                return new AnswerEvaluation(
                    true,
                    isCorrect,
                    points,
                    player.TotalScore,
                    isCorrect ? "Chính xác!" : "Chưa chính xác.",
                    correctOption,
                    doubleApplied);
            }

        }
        public List<ClientConnection> GetPlayerConnections(int roomId)
        {
            lock (_lock)
            {
                if (!_rooms.TryGetValue(roomId, out var room))
                    return new List<ClientConnection>();

                return room.Players
                    .Select(p => p.Connection)
                    .ToList();
            }
        }   
        public void MarkRoomFinished(int roomId)
        {
            lock (_lock)
            {
                if (_rooms.TryGetValue(roomId, out var room))
                {
                    room.IsFinished = true;
                }
            }
        }

        public bool TryFinalizeRoomResults(
            int roomId,
            out List<PlayerResult> results,
            out List<ClientConnection> targetConnections)
        {
            results = new List<PlayerResult>();
            targetConnections = new List<ClientConnection>();

            lock (_lock)
            {
                if (!_rooms.TryGetValue(roomId, out var room) || room.ResultsFinalized)
                    return false;

                room.IsFinished = true;
                room.ResultsFinalized = true;

                results = BuildRankedResults(room);
                targetConnections = BuildTargetConnections(room);
                return true;
            }
        }

        public LeaderboardUpdateNotification? GetHostLeaderboardUpdate(int roomId)
        {
            lock (_lock)
            {
                if (!_rooms.TryGetValue(roomId, out var room) || room.HostConnection == null)
                    return null;

                QuestionMessage? currentQuestion =
                    room.CurrentQuestionIndex >= 0 && room.CurrentQuestionIndex < room.Questions.Count
                        ? room.Questions[room.CurrentQuestionIndex]
                        : null;

                int questionIndex = currentQuestion?.QuestionIndex ?? 0;
                int totalQuestions = currentQuestion?.TotalQuestions ?? room.Questions.Count;
                string questionText = currentQuestion?.QuestionText ?? "";
                int timeLimitSeconds = currentQuestion?.TimeLimitSeconds ?? 0;

                int remainingSeconds = 0;
                if (currentQuestion != null && !room.IsFinished && timeLimitSeconds > 0)
                {
                    double elapsed = (DateTime.UtcNow - room.CurrentQuestionStartedUtc).TotalSeconds;
                    remainingSeconds = Math.Max(0, (int)Math.Ceiling(timeLimitSeconds - elapsed));
                }

                int answeredCount = currentQuestion != null
                    ? room.Players.Count(p => p.AnsweredQuestionIds.Contains(currentQuestion.QuestionId))
                    : 0;

                return new LeaderboardUpdateNotification(
                    roomId,
                    room.HostConnection,
                    BuildRankedResults(room),
                    questionIndex,
                    totalQuestions,
                    questionText,
                    timeLimitSeconds,
                    remainingSeconds,
                    answeredCount,
                    room.Players.Count);
            }
        }

        private static List<PlayerResult> BuildRankedResults(RoomSession room)
        {
            List<PlayerResult> results = new List<PlayerResult>();

            List<PlayerSession> sortedPlayers = room.Players
                .OrderByDescending(p => p.TotalScore)
                .ThenBy(p => p.PlayerName, StringComparer.OrdinalIgnoreCase)
                .ToList();

            int currentRank = 0;
            int? previousScore = null;

            for (int i = 0; i < sortedPlayers.Count; i++)
            {
                PlayerSession p = sortedPlayers[i];
                if (!previousScore.HasValue || p.TotalScore != previousScore.Value)
                {
                    currentRank = i + 1;
                    previousScore = p.TotalScore;
                }

                results.Add(new PlayerResult
                {
                    PlayerName = p.PlayerName,
                    TotalScore = p.TotalScore,
                    Rank = currentRank
                });
            }

            return results;
        }

    }
    public sealed record AnswerEvaluation(
    bool Success,
    bool IsCorrect,
    int PointsAwarded,
    int TotalScore,
    string Message,
    string CorrectOption = "",
    bool DoublePointsApplied = false);
    public sealed record PowerUpEvaluation(
        bool Success,
        string PowerUpType,
        string Message,
        List<string> EliminatedOptions,
        int ScoreDelta,
        int TotalScore);
    public sealed record GameStartedNotification(int RoomId, List<ClientConnection> PlayerConnections, bool EnableMysteryBox = false);
    public sealed record QuestionBroadcastNotification(
        int RoomId,
        QuestionMessage Question,
        List<ClientConnection> PlayerConnections
    );
    public sealed record LeaderboardUpdateNotification(
        int RoomId,
        ClientConnection HostConnection,
        List<PlayerResult> Results,
        int QuestionIndex,
        int TotalQuestions,
        string CurrentQuestionText,
        int TimeLimitSeconds,
        int RemainingSeconds,
        int AnsweredCount,
        int TotalPlayers
    );

    public sealed record KickedPlayerNotification(
        int RoomId,
        ClientConnection TargetConnection,
        string Reason
    );

}
