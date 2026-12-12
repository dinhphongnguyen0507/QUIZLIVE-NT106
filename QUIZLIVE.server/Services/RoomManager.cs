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
        }

        private sealed class RoomSession
        {
            public int RoomId { get; init; }
            public ClientConnection? HostConnection { get; set; }
            public List<PlayerSession> Players { get; } = new();
            public List<QuestionMessage> Questions { get; set; } = new();
            public int CurrentQuestionIndex { get; set; } = -1;
        }

        private readonly object _lock = new();
        private readonly Dictionary<int, RoomSession> _rooms = new();
        private readonly Dictionary<ClientConnection, int> _playerRoomMap = new();
        private readonly Dictionary<ClientConnection, int> _hostRoomMap = new();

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
                // Neu player nay truoc do o phong khac thi xoa khoi phong cu truoc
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
            List<QuestionMessage> questions)
        {
            lock (_lock)
            {
                RoomSession room = GetOrCreateRoom(roomId);
                room.Questions = new List<QuestionMessage>(questions);
                room.CurrentQuestionIndex = room.Questions.Count > 0 ? 0 : -1;

                return room.CurrentQuestionIndex >= 0
                    ? room.Questions[room.CurrentQuestionIndex]
                    : null;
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

                int nextIndex = room.CurrentQuestionIndex + 1;
                if (nextIndex >= 0 && nextIndex < room.Questions.Count)
                {
                    room.CurrentQuestionIndex = nextIndex;
                    return room.Questions[nextIndex];
                }

                return null;
            }
        }

    }
    public sealed record GameStartedNotification(int RoomId,List<ClientConnection> PlayerConnections);
    public sealed record QuestionBroadcastNotification(
        int RoomId,
        QuestionMessage Question,
        List<ClientConnection> PlayerConnections
    );

}
