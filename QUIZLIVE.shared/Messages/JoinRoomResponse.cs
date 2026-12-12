using System.Collections.Generic;

namespace QUIZLIVE.shared.Messages
{
    public class JoinRoomResponse
    {
        public bool Success { get; set; }

        public string Message { get; set; } = "";

        public int? RoomId { get; set; }

        public List<string> Players { get; set; } = new();
    }
}