using System.Collections.Generic;

namespace QUIZLIVE.shared.Messages
{
    public class RoomPlayersUpdatedMessage
    {
        public int RoomId { get; set; }

        public List<string> Players { get; set; } = new();
    }
}
